using System;
using System.Collections.Generic;
using NUnit.Framework;

public class SomeClass
{
}

public class SolutionTests
{
    [Test]
    public void MatchesCodewarsSample()
    {
        var type = typeof(object);
        var properties = new Dictionary<string, Type>
        {
            ["SomeInt"] = typeof(int),
            ["SomeString"] = typeof(string),
            ["SomeObject"] = typeof(object)
        };

        Assert.That(Kata.DefineClass(nameof(SomeClass), properties, ref type), Is.True);
        Assert.That(type.Name, Is.EqualTo(nameof(SomeClass)));
        Assert.That(type, Is.Not.EqualTo(typeof(SomeClass)));
        Assert.That(type.Assembly.GetName().Name, Is.EqualTo("RuntimeAssembly"));
        var firstType = type;
        var first = CreateInstance(type);
        first.SomeObject = first;
        first.SomeString = "Hey there";
        first.SomeInt = 3;
        Assert.That(first.SomeObject, Is.SameAs(first));
        Assert.That(first.SomeString, Is.EqualTo("Hey there"));
        Assert.That(first.SomeInt, Is.EqualTo(3));

        properties = new Dictionary<string, Type>
        {
            ["AnotherObject"] = typeof(object),
            ["SomeDouble"] = typeof(double),
            ["AnotherString"] = typeof(string)
        };

        Assert.That(Kata.DefineClass("AnotherClass_N42", properties, ref type), Is.True);
        Assert.That(type.Assembly, Is.SameAs(firstType.Assembly));
        var second = CreateInstance(type);
        second.AnotherObject = "User: ";
        second.AnotherString = "My lucky number is ";
        second.SomeDouble = 92835768;
        Assert.That(second.AnotherObject, Is.EqualTo("User: "));
        Assert.That(second.AnotherString, Is.EqualTo("My lucky number is "));
        Assert.That(second.SomeDouble, Is.EqualTo(92835768d));
        Assert.That(Kata.DefineClass(nameof(SomeClass), properties, ref type), Is.False);
    }

    [Test]
    public void KeepsValuesSeparateForEachInstance()
    {
        var type = typeof(object);
        var properties = new Dictionary<string, Type> { ["AString"] = typeof(string) };
        Assert.That(Kata.DefineClass("SimpleClass", properties, ref type), Is.True);

        var first = CreateInstance(type);
        var second = CreateInstance(type);
        first.AString = "Hi";
        Assert.That(first.AString, Is.EqualTo("Hi"));
        Assert.That(second.AString, Is.Null);

        second.AString = "Hello";
        first.AString = "Bye";
        Assert.That(first.AString, Is.EqualTo("Bye"));
        Assert.That(second.AString, Is.EqualTo("Hello"));
    }

    [Test]
    public void CreatesAnEmptyClassWithAPublicConstructor()
    {
        var type = typeof(object);
        Assert.That(Kata.DefineClass("EmptyClass", new(), ref type), Is.True);
        Assert.That(type.Name, Is.EqualTo("EmptyClass"));
        Assert.That(type.GetProperties(), Is.Empty);
        Assert.That(Activator.CreateInstance(type), Is.InstanceOf(type));
    }

    [Test]
    public void ExposesTypedPropertiesWithIndependentValues()
    {
        var type = typeof(object);
        var properties = new Dictionary<string, Type>
        {
            ["Start"] = typeof(int),
            ["End"] = typeof(int),
            ["Tags"] = typeof(List<string>)
        };
        Assert.That(Kata.DefineClass("Interval", properties, ref type), Is.True);
        Assert.That(type.GetProperties(), Has.Length.EqualTo(3));
        Assert.That(type.GetProperty("Start")?.PropertyType, Is.EqualTo(typeof(int)));
        Assert.That(type.GetProperty("Tags")?.PropertyType, Is.EqualTo(typeof(List<string>)));

        var instance = CreateInstance(type);
        var tags = new List<string> { "work" };
        instance.Start = 8;
        Assert.That(instance.End, Is.Zero);
        instance.End = 10;
        instance.Tags = tags;
        Assert.That(instance.Start, Is.EqualTo(8));
        Assert.That(instance.End, Is.EqualTo(10));
        Assert.That(instance.Tags, Is.SameAs(tags));
    }

    private static dynamic CreateInstance(Type type)
    {
        return Activator.CreateInstance(type) ?? throw new InvalidOperationException();
    }
}
