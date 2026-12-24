# Решения задач Codewars

У каждого языка своя папка. В `csharp/katas/` каждая ката лежит в отдельной папке со своим проектом NUnit. Поэтому в разных задачах можно использовать одинаковые имена классов, например `Kata`, и запускать тесты независимо.

| Ката | Уровень | Код и тесты |
| --- | --- | --- |
| [7×7 Skyscrapers](https://www.codewars.com/kata/5917a2205ffc30ec3a0000a8) | 1 kyu | [csharp/katas/7x7-skyscrapers](csharp/katas/7x7-skyscrapers/) |
| [BECOME IMMORTAL](https://www.codewars.com/kata/59568be9cc15b57637000054) | 1 kyu | [csharp/katas/become-immortal](csharp/katas/become-immortal/) |
| [Faberge easter eggs crush test \[linear\]](https://www.codewars.com/kata/5976c5a5cd933a7bbd000029) | 1 kyu | [csharp/katas/faberge-easter-eggs-crush-test-linear](csharp/katas/faberge-easter-eggs-crush-test-linear/) |
| [Loopover](https://www.codewars.com/kata/5c1d796370fee68b1e000611) | 1 kyu | [csharp/katas/loopover](csharp/katas/loopover/) |
| [Simple Interactive Interpreter](https://www.codewars.com/kata/52ffcfa4aff455b3c2000750) | 1 kyu | [csharp/katas/simple-interactive-interpreter](csharp/katas/simple-interactive-interpreter/) |
| [Tiny Three-Pass Compiler](https://www.codewars.com/kata/5265b0885fda8eac5900093b) | 1 kyu | [csharp/katas/tiny-three-pass-compiler](csharp/katas/tiny-three-pass-compiler/) |
| [Pisano Period - Performance Edition](https://www.codewars.com/kata/65de16794ccda6356de32bfa) | 2 kyu | [csharp/katas/pisano-period-performance-edition](csharp/katas/pisano-period-performance-edition/) |
| [Alphametics Solver](https://www.codewars.com/kata/5b5fe164b88263ad3d00250b) | 3 kyu | [csharp/katas/alphametics-solver](csharp/katas/alphametics-solver/) |

## Быстрый старт для C#

Установи SDK .NET 10 и проверь, что команда `dotnet --list-sdks` показывает версию `10.0.x`. Проекты используют синтаксис C# 12, совпадающий с выбранной версией языка в тренажёре Alphametics Solver. [Скачать SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) · [Версии C# на Codewars](https://docs.codewars.com/languages/csharp/)

```bash
git clone https://github.com/nemo048/codewars.git
cd codewars
dotnet test csharp/katas/alphametics-solver/Kata.csproj
```

При первом запуске `dotnet` скачает тестовые пакеты из NuGet. У Alphametics Solver есть пять открытых примеров из `Sample Tests` и два дополнительных локальных теста. В `Solution.cs` оставлена заготовка, поэтому до реализации метода тесты падают с `NotImplementedException`. Чтобы прогнать только примеры Codewars, добавь фильтр.

```bash
dotnet test csharp/katas/alphametics-solver/Kata.csproj --filter "FullyQualifiedName~MatchesCodewarsSample"
```

## Как добавить новую кату

1. Открой кату на Codewars и выбери **C# → Train**. Запиши название, уровень и ссылку для таблицы в этом README.
2. Скопируй `csharp/template` в новую папку внутри `csharp/katas/`. Используй короткое имя из URL каты, например `my-next-kata`.

   Для Bash (Linux, macOS или Git Bash) подойдёт `cp`.

   ```bash
   cp -R csharp/template csharp/katas/my-next-kata
   ```

   В PowerShell используй `Copy-Item`.

   ```powershell
   Copy-Item csharp/template csharp/katas/my-next-kata -Recurse
   ```

3. Перенеси стартовый код из панели **Solution** в `Solution.cs`. Сохрани имя класса, имя метода и его сигнатуру, чтобы тесты могли вызвать решение.
4. Замени учебный тест в `SolutionTests.cs` на примеры из **Sample Tests**. Можно перенести NUnit-тесты целиком или записать входные данные и ожидаемые ответы через `[TestCase]`, как в Alphametics Solver. Если открытых тестов нет, добавь примеры из условия.
5. Запусти тесты командой ниже из корня репозитория. С заготовкой без реализации тесты упадут. Напиши решение и повторяй запуск, пока все тесты не пройдут. Когда ката готова, добавь её в таблицу выше.

   ```bash
   dotnet test csharp/katas/my-next-kata/Kata.csproj
   ```

`Kata.csproj` остаётся в каждой папке. Общие настройки и зависимости подхватываются из `csharp/Directory.Build.props` автоматически. Для решения на другом языке создай отдельную папку в корне, например `python/`, со своей структурой и командой запуска.

## Проверка и отправка на Codewars

1. Прогони локальные тесты командой `dotnet test` с путём к проекту нужной каты.
2. Вставь содержимое `Solution.cs` в панель **Solution** на Codewars. Там код будет выполняться на версии C# и .NET, выбранной в тренажёре.
3. Нажми **Test** для запуска открытых примеров, затем **Attempt** для полного набора тестов. Если все проверки прошли, нажми **Submit**. [Руководство по тренажёру Codewars](https://docs.codewars.com/references/kata-trainer/)
