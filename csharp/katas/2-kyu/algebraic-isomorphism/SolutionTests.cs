using System;
using System.Collections.Generic;
using NUnit.Framework;
using static Isomorphism;

[TestFixture]
public class SolutionTests
{
    private static void CheckBothWays<A, B>(ISO<A, B> iso, A input, B expected)
    {
        Assert.That(iso.Fw(input), Is.EqualTo(expected));
        Assert.That(iso.Bw(expected), Is.EqualTo(input));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void MatchesCodewarsSample(bool value)
    {
        Assert.That(SubStL(IsoBool())(value), Is.EqualTo(value));
        Assert.That(SubStR(IsoBool())(value), Is.EqualTo(value));
    }

    [Test]
    public void CompositionReversesTheOrderOnTheWayBack()
    {
        var increment = new ISO<int, int>(x => x + 1, x => x - 1);
        var negate = new ISO<int, int>(x => -x, x => -x);
        var composed = Trans(increment, negate);

        CheckBothWays(composed, 3, -4);
        CheckBothWays(IsoSymm<int, int>().Fw(composed), -4, 3);
        CheckBothWays(IsoSymm<int, int>().Bw(composed), -4, 3);
    }

    [Test]
    public void ListPreservesOrderAndDuplicates()
    {
        var iso = IsoList(IsoBoolNot());

        CheckBothWays(iso, new List<bool>(), new List<bool>());
        CheckBothWays(iso, new List<bool> { true, false, false }, new List<bool> { false, true, true });
    }

    [Test]
    public void RemovingOptionalRecoversTheValuePairedWithEmpty()
    {
        static Optional<bool> SwapFalseAndEmpty(Optional<bool> value)
        {
            if (value.IsPresent() && !value.Get())
            {
                return Optional<bool>.Empty();
            }

            return Optional<bool>.From(value.OrElseGet(() => false));
        }

        var swap = new ISO<Optional<bool>, Optional<bool>>(SwapFalseAndEmpty, SwapFalseAndEmpty);
        var iso = IsoUnOptional(swap);

        CheckBothWays(iso, false, false);
        CheckBothWays(iso, true, true);
        CheckBothWays(IsoUnOptional(IsoS(IsoBoolNot())), false, true);
    }

    [Test]
    public void ProductAndSumApplyTheCorrectConversionToEachSide()
    {
        var product = isoProd(IsoBoolNot(), One());
        var sum = IsoPlus(IsoBoolNot(), One());

        CheckBothWays(product, Tuple.Create(true, Unit.INSTANCE), Tuple.Create(false, Optional<Void>.Empty()));
        CheckBothWays(sum, Either<bool, Unit>.Left(false), Either<bool, Optional<Void>>.Left(true));
        CheckBothWays(sum, Either<bool, Unit>.Right(Unit.INSTANCE),
            Either<bool, Optional<Void>>.Right(Optional<Void>.Empty()));
    }

    [Test]
    public void FunctionConvertsTheArgumentInTheOppositeDirection()
    {
        var increment = new ISO<int, int>(x => x + 1, x => x - 1);
        var iso = IsoPow(increment, increment);
        var converted = iso.Fw(x => x * 2);

        Assert.That(converted(5), Is.EqualTo(9));
        Assert.That(iso.Bw(converted)(4), Is.EqualTo(8));
    }

    [Test]
    public void SumSwapsBranchesEvenWhenTheTypesMatch()
    {
        var iso = PlusComm<int, int>();

        CheckBothWays(iso, Either<int, int>.Left(0), Either<int, int>.Right(0));
        CheckBothWays(iso, Either<int, int>.Right(0), Either<int, int>.Left(0));
    }

    [Test]
    public void SumRegroupsAllThreeBranches()
    {
        var iso = PlusAssoc<int, bool, string>();
        var wrapLeft = Either<Either<int, bool>, string>.Left;
        var wrapRight = Either<int, Either<bool, string>>.Right;

        CheckBothWays(iso, wrapLeft(Either<int, bool>.Left(5)), Either<int, Either<bool, string>>.Left(5));
        CheckBothWays(iso, wrapLeft(Either<int, bool>.Right(false)), wrapRight(Either<bool, string>.Left(false)));
        CheckBothWays(iso, Either<Either<int, bool>, string>.Right("c"), wrapRight(Either<bool, string>.Right("c")));
    }

    [Test]
    public void ProductSwapsAndRegroupsItems()
    {
        CheckBothWays(MultComm<int, string>(), Tuple.Create(2, "a"), Tuple.Create("a", 2));
        CheckBothWays(PultAssoc<int, string, bool>(),
            Tuple.Create(Tuple.Create(2, "a"), false), Tuple.Create(2, Tuple.Create("a", false)));
    }

    [Test]
    public void DistributionPreservesTheCommonFactor()
    {
        var iso = Dist<string, int, bool>();

        CheckBothWays(iso, Tuple.Create("a", Either<int, bool>.Left(0)),
            Either<Tuple<string, int>, Tuple<string, bool>>.Left(Tuple.Create("a", 0)));
        CheckBothWays(iso, Tuple.Create("a", Either<int, bool>.Right(false)),
            Either<Tuple<string, int>, Tuple<string, bool>>.Right(Tuple.Create("a", false)));
    }

    [Test]
    public void CurryingKeepsArgumentOrder()
    {
        var iso = CurryISO<int, int, int>();
        var subtract = iso.Fw(a => b => a - b);

        Assert.That(subtract(Tuple.Create(9, 4)), Is.EqualTo(5));
        Assert.That(iso.Bw(subtract)(2)(8), Is.EqualTo(-6));
    }

    [Test]
    public void OneAndTwoEncodeEveryPossibleValue()
    {
        CheckBothWays(One(), Unit.INSTANCE, Optional<Void>.Empty());
        CheckBothWays(Two(), false, Optional<Optional<Void>>.Empty());
        CheckBothWays(Two(), true, Optional<Optional<Void>>.From(Optional<Void>.Empty()));
    }

    [Test]
    public void AddingZeroOrOneKeepsAllOriginalValues()
    {
        CheckBothWays(PlusO<int>(), Either<Void, int>.Right(0), 0);
        CheckBothWays(PlusSO<int>(), Either<Unit, int>.Left(Unit.INSTANCE), Optional<int>.Empty());
        CheckBothWays(PlusSO<int>(), Either<Unit, int>.Right(0), Optional<int>.From(0));
    }

    [Test]
    public void SumMovesTheEmptyCaseOutside()
    {
        var iso = PlusS<int, bool>();
        var left = Either<Optional<int>, bool>.Left;
        var present = Optional<Either<int, bool>>.From;

        CheckBothWays(iso, left(Optional<int>.Empty()), Optional<Either<int, bool>>.Empty());
        CheckBothWays(iso, left(Optional<int>.From(0)), present(Either<int, bool>.Left(0)));
        CheckBothWays(iso, Either<Optional<int>, bool>.Right(false), present(Either<int, bool>.Right(false)));
    }

    [Test]
    public void ProductSeparatesTheEmptyCase()
    {
        var iso = MultS<int, string>();

        CheckBothWays(iso, Tuple.Create(Optional<int>.Empty(), "x"), Either<string, Tuple<int, string>>.Left("x"));
        CheckBothWays(iso, Tuple.Create(Optional<int>.From(0), "x"),
            Either<string, Tuple<int, string>>.Right(Tuple.Create(0, "x")));
        CheckBothWays(MultSO<string>(), Tuple.Create(Unit.INSTANCE, ""), "");
    }

    [Test]
    public void FunctionOnVoidIsNeverEvaluated()
    {
        var iso = PowO<int>();

        Assert.That(iso.Fw(_ => throw new InvalidOperationException()), Is.SameAs(Unit.INSTANCE));
        Assert.That(iso.Bw(Unit.INSTANCE), Is.Not.Null);
    }

    [Test]
    public void PowerSeparatesTheResultForEmptyFromTheRemainingFunction()
    {
        var iso = PowS<int, int>();
        var pair = iso.Fw(value => value.Map(x => x * 2).OrElseGet(() => -1));
        var restored = iso.Bw(pair);

        Assert.That(pair.Item1, Is.EqualTo(-1));
        Assert.That(pair.Item2(3), Is.EqualTo(6));
        Assert.That(restored(Optional<int>.Empty()), Is.EqualTo(-1));
        Assert.That(restored(Optional<int>.From(0)), Is.Zero);
    }

    [Test]
    public void FunctionOnUnitIsDeterminedByItsOnlyResult()
    {
        var iso = PowSO<string>();

        Assert.That(iso.Fw(_ => "x"), Is.EqualTo("x"));
        Assert.That(iso.Bw("y")(Unit.INSTANCE), Is.EqualTo("y"));
    }
}
