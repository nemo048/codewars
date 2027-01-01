# [Create a simple Class at Runtime](https://www.codewars.com/kata/589394ae1a880832e2000092) · 3 kyu

Метод `Kata.DefineClass` получает имя класса без пространства имён и словарь, в котором каждому имени свойства соответствует его тип. Метод создаёт класс во время выполнения, записывает его тип в `ref actualType` и возвращает `true`. Все свойства доступны для чтения и записи.

Классы создаются в одной сборке `RuntimeAssembly`. Если имя в ней уже занято, метод возвращает `false`. Одноимённые классы из других сборок не мешают созданию.

## Пример

```csharp
var actualType = typeof(object);
var properties = new Dictionary<string, Type> { ["AString"] = typeof(string) };

var created = Kata.DefineClass("SimpleClass", properties, ref actualType);
dynamic instance = Activator.CreateInstance(actualType) ?? throw new InvalidOperationException();
instance.AString = "Hi";

Console.WriteLine(created);
Console.WriteLine(instance.AString);
Console.WriteLine(Kata.DefineClass("SimpleClass", properties, ref actualType));
```

Результат

```text
True
Hi
False
```

## Как устроены свойства

С помощью `System.Reflection.Emit` для каждого свойства создаём закрытое поле и два публичных метода. Например, `get_AString` читает поле `_AString` текущего экземпляра, а `set_AString` записывает в него переданное значение. У каждого экземпляра своё поле, поэтому изменение строки в одном объекте не затрагивает остальные.
