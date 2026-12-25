using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

public abstract class Either<L, R>
{
    public abstract T Match<T>(Func<L, T> lt, Func<R, T> rt);

    public static Either<L, R> Left(L l) => new _Left<L, R>(l);

    public static Either<L, R> Right(R r) => new _Right<L, R>(r);

    public override bool Equals([AllowNull] object obj)
    {
        if (obj is not Either<L, R> other)
        {
            return false;
        }

        return Match(
            left => other.Match(value => Equals(left, value), _ => false),
            right => other.Match(_ => false, value => Equals(right, value)));
    }

    public override int GetHashCode()
    {
        return Match(left => HashCode.Combine(0, left), right => HashCode.Combine(1, right));
    }

    public sealed class _Left<TLeft, TRight>(TLeft value) : Either<TLeft, TRight>
    {
        public override T Match<T>(Func<TLeft, T> lt, Func<TRight, T> rt) => lt(value);
    }

    public sealed class _Right<TLeft, TRight>(TRight value) : Either<TLeft, TRight>
    {
        public override T Match<T>(Func<TLeft, T> lt, Func<TRight, T> rt) => rt(value);
    }
}

public abstract class Void
{
    public abstract A Absurd<A>();
}

public class Unit
{
    private Unit()
    {
    }

    public static readonly Unit INSTANCE = new();
}

public abstract class Optional<T>
{
    public static Optional<T> From(T obj) => new Some<T>(obj);

    public static Optional<T> Empty() => new None<T>();

    public Optional<R> Map<R>(Func<T, R> f) => FlatMap(value => Optional<R>.From(f(value)));

    public abstract Optional<R> FlatMap<R>(Func<T, Optional<R>> f);
    public abstract T Get();
    public abstract T OrElseGet(Func<T> f);
    public abstract bool IsPresent();

    public sealed class Some<TValue>(TValue value) : Optional<TValue>
    {
        public override Optional<R> FlatMap<R>(Func<TValue, Optional<R>> f) => f(value);

        public override TValue Get() => value;

        public override TValue OrElseGet(Func<TValue> f) => value;

        public override bool IsPresent() => true;

        public override bool Equals([AllowNull] object obj)
        {
            return obj is Optional<TValue> other && other.IsPresent() && Equals(value, other.Get());
        }

        public override int GetHashCode() => HashCode.Combine(value);
    }

    public sealed class None<TValue> : Optional<TValue>
    {
        public override Optional<R> FlatMap<R>(Func<TValue, Optional<R>> f) => Optional<R>.Empty();

        public override TValue Get()
        {
            throw new Exception("cannot get from null");
        }

        public override TValue OrElseGet(Func<TValue> f) => f();

        public override bool IsPresent() => false;

        public override bool Equals([AllowNull] object obj)
        {
            return obj != null && obj.GetType().Name.Equals("None`1");
        }

        public override int GetHashCode() => 0;
    }
}

public class ISO<A, B>(Func<A, B> fw, Func<B, A> bw)
{
    public Func<A, B> Fw { get; } = fw;
    public Func<B, A> Bw { get; } = bw;
}

public static class Isomorphism
{
    public static Func<A, B> SubStL<A, B>(ISO<A, B> iso) => iso.Fw;

    public static Func<B, A> SubStR<A, B>(ISO<A, B> iso) => iso.Bw;

    public static ISO<bool, bool> IsoBool() => Refl<bool>();

    public static ISO<bool, bool> IsoBoolNot() => new(value => !value, value => !value);

    public static ISO<A, A> Refl<A>() => new(value => value, value => value);

    public static ISO<B, A> Symm<A, B>(ISO<A, B> iso) => new(iso.Bw, iso.Fw);

    public static ISO<ISO<A, B>, ISO<B, A>> IsoSymm<A, B>() => new(Symm, Symm);

    public static ISO<A, C> Trans<A, B, C>(ISO<A, B> ab, ISO<B, C> bc)
    {
        return new(a => bc.Fw(ab.Fw(a)), c => ab.Bw(bc.Bw(c)));
    }

    public static ISO<Tuple<A, C>, Tuple<B, D>> IsoTuple<A, B, C, D>(ISO<A, B> ab, ISO<C, D> cd)
    {
        return new(
            pair => Tuple.Create(ab.Fw(pair.Item1), cd.Fw(pair.Item2)),
            pair => Tuple.Create(ab.Bw(pair.Item1), cd.Bw(pair.Item2)));
    }

    public static ISO<Either<A, C>, Either<B, D>> IsoEither<A, B, C, D>(ISO<A, B> ab, ISO<C, D> cd)
    {
        return new(
            sum => sum.Match(a => Either<B, D>.Left(ab.Fw(a)), c => Either<B, D>.Right(cd.Fw(c))),
            sum => sum.Match(b => Either<A, C>.Left(ab.Bw(b)), d => Either<A, C>.Right(cd.Bw(d))));
    }

    public static ISO<Optional<A>, Optional<B>> IsoOptional<A, B>(ISO<A, B> iso)
    {
        return new(value => value.Map(iso.Fw), value => value.Map(iso.Bw));
    }

    public static ISO<A, B> IsoUnOptional<A, B>(ISO<Optional<A>, Optional<B>> iso)
    {
        return new(a => Unwrap(a, iso.Fw), b => Unwrap(b, iso.Bw));
    }

    private static B Unwrap<A, B>(A value, Func<Optional<A>, Optional<B>> convert)
    {
        return convert(Optional<A>.From(value)).OrElseGet(() => convert(Optional<A>.Empty()).Get());
    }

    public static ISO<List<A>, List<B>> IsoList<A, B>(ISO<A, B> iso)
    {
        return new(items => items.ConvertAll(iso.Fw.Invoke), items => items.ConvertAll(iso.Bw.Invoke));
    }

    public static ISO<Func<A, C>, Func<B, D>> IsoFunc<A, B, C, D>(ISO<A, B> ab, ISO<C, D> cd)
    {
        return new(
            f => b => cd.Fw(f(ab.Bw(b))),
            g => a => cd.Bw(g(ab.Fw(a))));
    }

    public static ISO<Tuple<A, C>, Tuple<B, D>> isoProd<A, B, C, D>(ISO<A, B> ab, ISO<C, D> cd)
    {
        return IsoTuple(ab, cd);
    }

    public static ISO<Either<A, C>, Either<B, D>> IsoPlus<A, B, C, D>(ISO<A, B> ab, ISO<C, D> cd)
    {
        return IsoEither(ab, cd);
    }

    public static ISO<Optional<A>, Optional<B>> IsoS<A, B>(ISO<A, B> iso) => IsoOptional(iso);

    public static ISO<Func<A, C>, Func<B, D>> IsoPow<A, B, C, D>(ISO<A, B> ab, ISO<C, D> cd)
    {
        return IsoFunc(ab, cd);
    }

    public static ISO<Either<L, R>, Either<R, L>> PlusComm<L, R>()
    {
        return new(
            sum => sum.Match(Either<R, L>.Right, Either<R, L>.Left),
            sum => sum.Match(Either<L, R>.Right, Either<L, R>.Left));
    }

    public static ISO<Either<Either<A, B>, C>, Either<A, Either<B, C>>> PlusAssoc<A, B, C>()
    {
        var wrapBC = Either<A, Either<B, C>>.Right;
        var wrapAB = Either<Either<A, B>, C>.Left;

        return new(
            sum => sum.Match(
                ab => ab.Match(Either<A, Either<B, C>>.Left, b => wrapBC(Either<B, C>.Left(b))),
                c => wrapBC(Either<B, C>.Right(c))),
            sum => sum.Match(
                a => wrapAB(Either<A, B>.Left(a)),
                bc => bc.Match(b => wrapAB(Either<A, B>.Right(b)), Either<Either<A, B>, C>.Right)));
    }

    public static ISO<Tuple<A, B>, Tuple<B, A>> MultComm<A, B>()
    {
        return new(pair => Tuple.Create(pair.Item2, pair.Item1), pair => Tuple.Create(pair.Item2, pair.Item1));
    }

    public static ISO<Tuple<Tuple<A, B>, C>, Tuple<A, Tuple<B, C>>> PultAssoc<A, B, C>()
    {
        return new(
            pair => Tuple.Create(pair.Item1.Item1, Tuple.Create(pair.Item1.Item2, pair.Item2)),
            pair => Tuple.Create(Tuple.Create(pair.Item1, pair.Item2.Item1), pair.Item2.Item2));
    }

    public static ISO<Tuple<A, Either<B, C>>, Either<Tuple<A, B>, Tuple<A, C>>> Dist<A, B, C>()
    {
        return new(
            pair => pair.Item2.Match(
                b => Either<Tuple<A, B>, Tuple<A, C>>.Left(Tuple.Create(pair.Item1, b)),
                c => Either<Tuple<A, B>, Tuple<A, C>>.Right(Tuple.Create(pair.Item1, c))),
            sum => sum.Match(
                ab => Tuple.Create(ab.Item1, Either<B, C>.Left(ab.Item2)),
                ac => Tuple.Create(ac.Item1, Either<B, C>.Right(ac.Item2))));
    }

    public static ISO<Func<A, Func<B, C>>, Func<Tuple<A, B>, C>> CurryISO<A, B, C>()
    {
        return new(f => pair => f(pair.Item1)(pair.Item2), g => a => b => g(Tuple.Create(a, b)));
    }

    public static ISO<Unit, Optional<Void>> One()
    {
        return new(_ => Optional<Void>.Empty(), _ => Unit.INSTANCE);
    }

    public static ISO<bool, Optional<Optional<Void>>> Two()
    {
        static Optional<Optional<Void>> Encode(bool value)
        {
            if (value)
            {
                return Optional<Optional<Void>>.From(Optional<Void>.Empty());
            }

            return Optional<Optional<Void>>.Empty();
        }

        return new(Encode, value => value.IsPresent());
    }

    public static ISO<Either<Void, B>, B> PlusO<B>()
    {
        return new(sum => sum.Match(empty => empty.Absurd<B>(), b => b), Either<Void, B>.Right);
    }

    public static ISO<Either<Optional<A>, B>, Optional<Either<A, B>>> PlusS<A, B>()
    {
        static Either<Optional<A>, B> WrapLeft(A a) => Either<Optional<A>, B>.Left(Optional<A>.From(a));

        return new(
            sum => sum.Match(
                option => option.Map(Either<A, B>.Left),
                b => Optional<Either<A, B>>.From(Either<A, B>.Right(b))),
            option => option.Map(sum => sum.Match(WrapLeft, Either<Optional<A>, B>.Right))
                .OrElseGet(() => Either<Optional<A>, B>.Left(Optional<A>.Empty())));
    }

    public static ISO<Either<Unit, B>, Optional<B>> PlusSO<B>()
    {
        return Trans(IsoPlus(One(), Refl<B>()), Trans(PlusS<Void, B>(), IsoS(PlusO<B>())));
    }

    public static ISO<Tuple<Void, A>, Void> MultO<A>()
    {
        return new(pair => pair.Item1, empty => empty.Absurd<Tuple<Void, A>>());
    }

    public static ISO<Tuple<Optional<A>, B>, Either<B, Tuple<A, B>>> MultS<A, B>()
    {
        return new(
            pair => pair.Item1.Map(a => Either<B, Tuple<A, B>>.Right(Tuple.Create(a, pair.Item2)))
                .OrElseGet(() => Either<B, Tuple<A, B>>.Left(pair.Item2)),
            sum => sum.Match(
                b => Tuple.Create(Optional<A>.Empty(), b),
                ab => Tuple.Create(Optional<A>.From(ab.Item1), ab.Item2)));
    }

    public static ISO<Tuple<Unit, B>, B> MultSO<B>()
    {
        var expand = Trans(isoProd(One(), Refl<B>()), MultS<Void, B>());
        var reduce = Trans(IsoPlus(Refl<B>(), MultO<B>()), PlusComm<B, Void>());

        return Trans(expand, Trans(reduce, PlusO<B>()));
    }

    public static ISO<Func<Void, A>, Unit> PowO<A>()
    {
        return new(_ => Unit.INSTANCE, _ => empty => empty.Absurd<A>());
    }

    public static ISO<Func<Optional<B>, A>, Tuple<A, Func<B, A>>> PowS<A, B>()
    {
        return new(
            f => Tuple.Create<A, Func<B, A>>(f(Optional<B>.Empty()), b => f(Optional<B>.From(b))),
            pair => option => option.Map(pair.Item2).OrElseGet(() => pair.Item1));
    }

    public static ISO<Func<Unit, A>, A> PowSO<A>()
    {
        var expand = Trans(IsoPow(One(), Refl<A>()), PowS<A, Void>());
        var reduce = Trans(isoProd(Refl<A>(), PowO<A>()), MultComm<A, Unit>());

        return Trans(expand, Trans(reduce, MultSO<A>()));
    }
}
