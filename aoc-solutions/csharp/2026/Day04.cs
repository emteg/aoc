using System.Text;
using Common;

namespace _2026;

public static class Day04
{
    public static string Part1(IEnumerable<string> input) => input.Sum(FindInstructionCount).ToString();

    public static string Part1Sample() => Part1(Sample1.Lines());

    private static int FindInstructionCount(string barcode)
    {
        char[] uniqueChars = barcode.Distinct().Where(c => c != '?').ToArray();
        int minSequenceLength = uniqueChars.Length;
        
        if (minSequenceLength <= 1) // barcode was '?' only, or only 1 unique non '?' char -> any single char sequence is ok
            return 1;
        
        if (barcode.Length == minSequenceLength && !barcode.Contains('?')) // a barcode without wildcards can be represented by itself
            return minSequenceLength;

        for (int i = minSequenceLength; i < barcode.Length; i++)
            if (CanBarcodeBeCreatedFromSequenceOfLength(barcode, i))
                return i; // we found a sequence of length i
        
        return barcode.Length; // no repeating sequence, just the barcode "as such"
    }

    private static bool CanBarcodeBeCreatedFromSequenceOfLength(string barcode, int sequenceLength)
    {
        while (barcode.Length % sequenceLength != 0) // make barcode divisible by sequenceLength by adding wildcards
            barcode += '?';
        
        int repetitions = barcode.Length / sequenceLength;
        HashSet<char> charsSeenAtIndex = []; // ensure that non-wildcard chars are the same at every expected position

        for (int sequenceIndex = 0; sequenceIndex < sequenceLength; sequenceIndex++)
        {
            char c1 = barcode[sequenceIndex];
            charsSeenAtIndex.Clear();
            if (c1 != '?')
                charsSeenAtIndex.Add(c1);

            for (int repetition = 1; repetition < repetitions; repetition++)
            {
                int repeatedIndex = sequenceIndex + repetition * sequenceLength;
                char c2 = barcode[repeatedIndex];
                if (c2 != '?')
                    charsSeenAtIndex.Add(c2);
                
                if (charsSeenAtIndex.Count > 1)
                    return false;
                
                if (!IsSameCharOrWildcard(c1, c2))
                    return false;
            }
        }

        return true;
    }

    private static bool IsSameCharOrWildcard(char c1, char c2)
    {
        if (c1 == c2)
            return true;
        
        if (c1 == '?' || c2 == '?')
            return true;
        
        return c1 == c2;
    }

    public static string Part2(IEnumerable<string> input)
    {
        StringBuilder builder = new();
        foreach (string line in input) 
            builder.Append(line);
        string s = builder.ToString();
        
        return FindInstructionCount(s).ToString();
    }
    
    public static string Part2Sample() => Part2(Sample2.Lines());
    
    private const string Sample1 = """
                                  rgbrgbrgbr
                                  ?rv
                                  o??v???y
                                  ??bg?v??
                                  ??b?????
                                  ???
                                  """;

    private const string Sample2 = """
                                   rro??
                                   ?g
                                   ?g???
                                   ??r?????
                                   ??g?
                                   ??
                                   yy?v?o
                                   ???v
                                   b?g??
                                   ?y??v?or
                                   ????r?o
                                   ??
                                   ?????
                                   ?r??v?r
                                   """;
}