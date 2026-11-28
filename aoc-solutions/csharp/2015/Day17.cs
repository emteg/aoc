using Common;

namespace _2015;

public static class Day17
{
    public const int Target = 150;
    public const int SampleTarget = 25;
    
    public static string Part1(IEnumerable<string> input) => Part1(input, Target);
    
    private static string Part1(IEnumerable<string> input, int target)
    {
        int[] items = input.Select(int.Parse).OrderByDescending(x => x).ToArray();
        int numberOfSolutions = FindSolutions(items, target, []).Count();
        return numberOfSolutions.ToString();
    }
    
    public static string Part1Sample() => Part1(Sample.Lines(), SampleTarget);

    private static IEnumerable<int[]> FindSolutions(ReadOnlyMemory<int> items, int target, List<int> sequenceSoFar)
    {
        for (int index = 0; index < items.Length; index++)
        {
            if (items.Span[index] > target)
                continue;

            if (items.Span[index] == target)
            {
                Console.Error.WriteLine($"Found solution: {string.Join(", ", [..sequenceSoFar, items.Span[index]])}");
                yield return [.. sequenceSoFar, items.Span[index]];
                continue;
            }
            
            foreach (int[] findSolution in FindSolutions(
                         items[(index + 1)..], 
                         target - items.Span[index], 
                         [..sequenceSoFar, items.Span[index]]))
            {
                yield return findSolution;
            }
        }
    }
    
    public static string Part2(IEnumerable<string> input) => Part2(input, Target);

    private static string Part2(IEnumerable<string> input, int target)
    {
        int[] items = input.Select(int.Parse).OrderByDescending(x => x).ToArray();
        int[][] solutions = FindSolutions(items, target, []).ToArray();
        
        int shortestSolutionLength = int.MaxValue;
        foreach (int[] solution in solutions)
        {
            if (solution.Length < shortestSolutionLength)
                shortestSolutionLength = solution.Length;
        }
        
        int shortestSolutions = solutions.Count(it => it.Length == shortestSolutionLength);

        return shortestSolutions.ToString();
    }
    
    public static string Part2Sample() => Part2(Sample.Lines(), SampleTarget);
    
    private const string Sample = """
                                  20
                                  15
                                  10
                                  5
                                  5
                                  """;
}