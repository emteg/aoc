using Common;

namespace _2026;

public static class Day01
{
    public static string Part1(IEnumerable<string> input)
    {
        Dictionary<int, int> dict = CountValues(input);

        int result = 1;
        foreach ((int id, int _) in dict.Select(pair => (pair.Key, pair.Value)).OrderByDescending(tuple => tuple.Value).Take(3)) 
            result *= id;

        return result.ToString();
    }

    public static string Part1Sample() => Part1(Sample.Lines());
    
    public static string Part2(IEnumerable<string> input)
    {
        Dictionary<int, int> dict = CountValues(input);

        int result = 1;
        foreach ((int id, int _) in dict.Select(pair => (pair.Key, pair.Value)).OrderBy(tuple => tuple.Value).Take(3)) 
            result *= id;

        return result.ToString();
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());
    
    private static Dictionary<int, int> CountValues(IEnumerable<string> input)
    {
        Dictionary<int, int> dict = new();

        foreach (int id in input.Select(int.Parse))
        {
            if (dict.TryGetValue(id, out int count))
                dict[id] = count + 1;
            else
                dict.Add(id, 1);
        }

        return dict;
    }
    
    private const string Sample = """
                                  57
                                  57
                                  55
                                  57
                                  76
                                  78
                                  57
                                  45
                                  43
                                  78
                                  43
                                  76
                                  43
                                  78
                                  57
                                  45
                                  57
                                  76
                                  43
                                  43
                                  76
                                  """;
}