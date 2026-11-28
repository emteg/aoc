using Common;

namespace _2015;

public static class Day17
{
    public const int Target = 150;
    
    public static string Part1(IEnumerable<string> input) => Part1(input, Target);
    
    private static string Part1(IEnumerable<string> input, int target)
    {
        int[] items = input.Select(int.Parse).OrderByDescending(x => x).ToArray();
        int numberOfSolutions = FindSolutions(items, target, []);
        return numberOfSolutions.ToString();
    }
    
    public static string Part1Sample() => Part1(Sample.Lines(), 25);

    private static int FindSolutions(ReadOnlySpan<int> items, int target, List<int> sequenceSoFar)
    {
        int result = 0;
        for (int index = 0; index < items.Length; index++)
        {
            if (items[index] > target)
                continue;

            if (items[index] == target)
            {
                Console.Error.WriteLine($"Found solution: {string.Join(", ", [..sequenceSoFar, items[index]])}");
                result++;
                continue;
            }
            
            result += FindSolutions(
                items[(index + 1)..], 
                target - items[index], 
                [..sequenceSoFar, items[index]]);
        }
        
        return result;
    }
    
    public static string Part2(IEnumerable<string> input)
    {
        return string.Empty;
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());
    
    private const string Sample = """
                                  20
                                  15
                                  10
                                  5
                                  5
                                  """;
}