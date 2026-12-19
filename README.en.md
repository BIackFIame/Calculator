# Calculator

English · [Русский](README.md)

A desktop calculator with a live result. The left field shows your expression, and the right field updates as you enter it.

![Entering a square root and adding two cubed](docs/demo.gif)

[Still screenshot](docs/preview.png)

## Run locally

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8) and use a desktop session for the Avalonia 11 window.

```sh
git clone https://github.com/BIackFIame/Calculator.git
cd Calculator
dotnet run --project Calculator.csproj
```

## Try an expression

Tap **√** to insert `sqrt(` or **^** to insert `^(`. Close each argument with **)**. Use a point for decimal input. The result uses the system locale, so you may see either 9.5 or 9,5.

| Expression | Result |
| --- | ---: |
| `(7+5)*3` | 36 |
| `sqrt(2.25)+2^(3)` | 9.5 |
| `13!` | 6,227,020,800 |
| `21!+1` | 51,090,942,171,709,440,001 |

Use numeric arguments for roots and powers. Factorials accept integers from 0 to 27. Incomplete expressions can leave the result blank. **⌫** deletes one character and **C** clears the expression.

## Check the math

[CalculatorViewModel](CalculatorViewModel.cs) handles button commands. [ExpressionManager](ExpressionManager.cs) evaluates special operations before passing the expression to `DataTable.Compute`. Large factorials use decimal conversion to preserve the last digits.

```sh
dotnet build Calculator.csproj -c Release
dotnet run --project tests/Checks.csproj -c Release
```

The [checks](tests/Program.cs) run without a display and cover US English and Russian number formatting, factorial limits, incomplete input, backspace and clear.
