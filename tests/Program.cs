using System.Globalization;
using CalculatorApp;

void Check(string input, string? expected)
{
    var manager = new ExpressionManager();
    manager.AppendToExpression(input);
    var result = manager.Evaluate();
    if (result != expected || manager.GetCurrentExpression() != input)
        throw new Exception($"{CultureInfo.CurrentCulture} {input} expected {expected}, got {result}");
}

foreach (var locale in new[] { "en-US", "ru-RU" })
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(locale);
    Check("sqrt(2.25)+2^(3)", locale == "ru-RU" ? "9,5" : "9.5");
    Check("(7+5)*3", "36");
    Check("0!", "1");
    Check("13!", "6227020800");
    Check("27!", "10888869450418352160768000000");
    Check("21!+1", "51090942171709440001");
    Check("28!", null);
    Check("sqrt(", null);

    var editor = new ExpressionManager();
    editor.AppendToExpression("2+34");
    editor.RemoveLastCharacter();
    if (editor.Evaluate() != "5") throw new Exception("Backspace failed");
    editor.ClearExpression();
    if (editor.GetCurrentExpression() != "") throw new Exception("Clear failed");
    Console.WriteLine($"{locale} passed");
}
