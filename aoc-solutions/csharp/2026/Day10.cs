using System.Text;
using Common;

namespace _2026;

public static class Day10
{
    public static string Part1(IEnumerable<string> input)
    {
        Region[] regions = ParseInput(input).ToArray();
        ulong total = 1;
        foreach (Region region in regions)
        {
            Console.Error.WriteLine(region.ToString());
            ulong regionStepCount = 0;
            foreach (MazeCell start in region.Robots)
            {
                MazeCell? shelter = null;
                Queue<MazeCell> toCheck = new();
                int steps = 0;
                start.Reached(steps);
                toCheck.Enqueue(start);
                
                while (toCheck.Count > 0)
                {
                    MazeCell current = toCheck.Dequeue();
                    steps = current.Steps!.Value;
                    
                    if (current.IsShelter)
                    {
                        shelter = current;
                        continue;
                    }
                    
                    foreach (MazeCell next in current.UnreachedTraversableNeighbors())
                    {
                        next.Reached(steps + 1);
                        toCheck.Enqueue(next);
                    }
                }
                
                if (shelter is null)
                    Console.Error.WriteLine($"Didn't find a path to a shelter for robot at {start.Location}");
                else
                {
                    Console.Error.WriteLine(
                        $"Shortest path to reach shelter at {shelter.Location} from robot at {start.Location} takes {shelter.Steps} steps");
                    regionStepCount += (ulong)(shelter.Steps ?? 0);
                }
            }
            Console.Error.WriteLine($"Region evaluated, total steps count is {regionStepCount}");
            total *= regionStepCount;
        }
        
        return total.ToString();
    }

    public static string Part1Sample() => Part1(Sample.Lines());
    
    public static string Part2(IEnumerable<string> input)
    {
        return string.Empty;
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());
    
    private static IEnumerable<Region> ParseInput(IEnumerable<string> input)
    {
        Region region = new();
        
        foreach (string line in input)
        {
            if (line.Length == 0)
            {
                yield return region;
                region = new Region();
                continue;
            }
            
            if (line.Count(c => c == '#') == line.Length)
                continue;
            
            region.ParseRow(line);
        }

        yield return region;
    }
    
    private const string Sample = """
                                  ###################
                                  #@#...#@....#@....#
                                  #.#.#.#.###.#.#####
                                  #...#.#.#.#.#.#...#
                                  #.#####.#.#.#.#.#.#
                                  #....S#...#S#...#S#
                                  ###################
                                  
                                  #########################
                                  #@..#.#@....#@..#.#@....#
                                  #.###.#.#####.#.#.#####.#
                                  #.....#.#...#.#.#.#.#...#
                                  #####.#.#.###.###.#.#.###
                                  #....S#....S#....S#....S#
                                  #########################
                                  
                                  #########################
                                  #@..#...#@....#.#@......#
                                  #.#.#.#.#.#####.#.#.#####
                                  #.#...#.#.#.....#.#.....#
                                  #.#######.#.###.#.#####.#
                                  #...#...#.#...#.#.#...#.#
                                  #.#.#.###.###.#.#.###.#.#
                                  #.#....S#.....#S#...#..S#
                                  #########################
                                  """;
}

internal static class CellKind
{
    public const char Path = '.';
    public const char Crystal = '#';
    public const char Robot = '@';
    public const char Shelter = 'S';
}

internal sealed class Region
{
    public IReadOnlyList<MazeCell> Robots => robots;
    public IReadOnlyList<MazeCell> Shelters => shelters;
    
    public void ParseRow(string line)
    {
        List<MazeCell>? lastRow = grid.Count > 0 ? grid[^1] : null;
        int x = 0;
        int y = grid.Count;
        MazeCell? lastCell = null;
        List<MazeCell> row = [];
        
        foreach (char c in line.Skip(1).Take(line.Length - 2))
        {
            MazeCell next = new(x, y, c);
            
            if (next.IsRobot)
                robots.Add(next);
            else if (next.IsShelter)
                shelters.Add(next);
            
            if (lastRow is not null && !lastRow[x].IsCrystal && !next.IsCrystal)
                next.ConnectUp(lastRow[x]);
            
            if (lastCell is not null && !lastCell.IsCrystal && !next.IsCrystal)
                next.ConnectLeft(lastCell);
            
            row.Add(next);
            x++;
            lastCell = next;
        }
        
        grid.Add(row);
    }

    public override string ToString()
    {
        StringBuilder builder = new();
        
        foreach (List<MazeCell> row in grid) 
            builder.AppendLine(string.Join(string.Empty, row.Select(cell => cell.ToChar())));
        
        return builder.ToString();
    }
    
    private readonly List<List<MazeCell>> grid = [];
    private readonly List<MazeCell> robots = [];
    private readonly List<MazeCell> shelters = [];
}

internal sealed class MazeCell : Cell2D
{
    public bool IsPath { get; }
    public bool IsRobot { get; }
    public bool IsShelter { get; }
    public bool IsCrystal { get; }
    public int? Steps { get; private set; } = null;

    public MazeCell(int x, int y, char c) : base(x, y)
    {
        IsPath = c == CellKind.Path;
        IsRobot = c == CellKind.Robot;
        IsShelter = c == CellKind.Shelter;
        IsCrystal = c == CellKind.Crystal;
    }

    public void Reached(int steps)
    {
        if (Steps is null || steps < Steps)
            Steps = steps;
    }

    public char ToChar()
    {
        if (IsPath)
            return CellKind.Path;
        if (IsRobot)
            return CellKind.Robot;
        if (IsShelter)
            return CellKind.Shelter;
        return CellKind.Crystal;
    }

    public IEnumerable<MazeCell> UnreachedTraversableNeighbors()
    {
        return Neighbors.Cast<MazeCell>().Where(c => (c.IsPath || c.IsShelter) && c.Steps is null);
    }
}