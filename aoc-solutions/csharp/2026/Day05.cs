using System.Diagnostics;
using Common;

namespace _2026;

public static class Day05
{
    public static string Part1(IEnumerable<string> input)
    {
        Button[] buttons = ParseButtons(input.First().Split(' ')).ToArray();
        HashSet<int> uniqueDisplayValues = [];
        
        foreach (IEnumerable<Button> sequence in GenerateSequences(buttons))
        {
            FancyMicrowave microwave = new();
            foreach (Button button in sequence) 
                microwave.Push(button);
            
            uniqueDisplayValues.Add(microwave.Value);
        }
        
        return uniqueDisplayValues.Sum().ToString();
    }

    public static string Part1Sample() => Part1(Sample.Lines());
    
    public static string Part2(IEnumerable<string> input)
    {
        return string.Empty;
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());

    private static IEnumerable<IEnumerable<Button>> GenerateSequences(Button[] buttons)
    {
        // no buttons
        yield return [];
        
        // one button
        foreach (Button button in buttons)
            yield return [button];
        
        // 2 buttons
        foreach (Button b1 in buttons)
            foreach (Button b2 in buttons)
                yield return [b1, b2];

        // 3 buttons
        foreach (Button b1 in buttons)
            foreach (Button b2 in buttons)
                foreach (Button b3 in buttons)
                    yield return [b1, b2, b3];
    }

    private static IEnumerable<Button> ParseButtons(string[] input)
    {
        foreach (string s in input)
        {
            if (s == "[bksp]")
                yield return Button.Backspace();
            
            else if (s == "[oct]")
                yield return Button.ToOctal();
            
            else if (s.Contains("->"))
                yield return Button.Replace(s[1] - 48, s[4] - 48);
            
            else if (s.StartsWith("[/"))
                yield return Button.Divide(s[2] - 48);
            
            else if (s.StartsWith("[*"))
                yield return Button.Multiply(s[2] - 48);
            
            else
                yield return Button.Append(s[1] - 48);
        }
    }
    

    private const string Sample = "[9] [*9] [/2] [1->9] [oct] [bksp]";
}

internal enum ButtonAction
{
    Append,
    Multiply,
    Divide,
    Replace,
    ToOctal,
    Backspace
}

internal struct Button
{
    public ButtonAction Action;
    
    /// <summary>
    /// For actions Append, Multiply, and Divide: the value to use
    /// For action Replace: what to replace.
    /// For actions ToOctal and Backspace: 0.
    /// </summary>
    public int Value;
    
    /// <summary> Only for action Replace: what Value should be replaced with.</summary>
    public int ReplaceWith;

    public static Button Backspace() => new()
    {
        Action = ButtonAction.Backspace,
    };
    
    public static Button ToOctal() => new()
    {
        Action = ButtonAction.ToOctal,
    };

    public static Button Replace(int from, int to) => new()
    {
        Action = ButtonAction.Replace,
        Value = from,
        ReplaceWith = to
    };

    public static Button Divide(int i) => new()
    {
        Action = ButtonAction.Divide,
        Value = i,
    };

    public static Button Multiply(int i) => new()
    {
        Action = ButtonAction.Multiply,
        Value = i,
    };

    public static Button Append(int i) => new()
    {
        Action = ButtonAction.Append,
        Value = i,
    };
}

[DebuggerDisplay("{Display}")]
internal struct FancyMicrowave
{
    public string Display { get; private set; }
    public int Value { get; private set; }

    public FancyMicrowave()
    {
        Display = "0";
        Value = 0;
    }
    
    public FancyMicrowave(int value)
    {
        Value = value;
        Display = value.ToString();
    }

    public void Push(Button button)
    {
        Value = PushPreview(button);
        Display = Value.ToString();
    }
    
    public int PushPreview(Button button)
    {
        switch (button.Action)
        {
            case ButtonAction.Append:
                if (Value == 0)
                    return button.Value;
                return 10 * Value + button.Value;
            
            case ButtonAction.Backspace when Value == 0:
            case ButtonAction.Backspace when Display.Length == 1:
                return 0;
            case ButtonAction.Backspace:
                return int.Parse(Display[..^1]);
            
            case ButtonAction.ToOctal when Value == 0:
                return 0;
            case ButtonAction.ToOctal:
                return int.Parse(Convert.ToString(Value, 8));
            
            case ButtonAction.Divide when Value == 0:
                return 0;
            case ButtonAction.Divide:
                return (int)Math.Floor(Value / (double)button.Value);
            
            case ButtonAction.Multiply:
                return Value * button.Value;
            
            case ButtonAction.Replace:
                return int.Parse(Display.Replace(button.Value.ToString(), button.ReplaceWith.ToString()));
        }

        return Value;
    }
}