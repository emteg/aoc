using Common;

namespace _2026;

internal enum Waypoint
{
    Red = 0,
    Orange = 1,
    Yellow = 2,
    Green = 3,
    Blue = 4,
    Violet = 5,
}

public static class Day02
{
    public const byte NumberOfWaypoints = 6;
    
    public static string Part1(IEnumerable<string> input)
    {
        int distanceTravelled = 0;
        Waypoint currentWaypoint = Waypoint.Red;
        foreach (Waypoint next in input.First().Select(CharToWaypoint))
        {
            distanceTravelled += DistanceTo(currentWaypoint, next);
            currentWaypoint = next;
        }
        
        return distanceTravelled.ToString();
    }

    public static string Part1Sample() => Part1(Sample.Lines());
    
    public static string Part2(IEnumerable<string> input)
    {
        int distanceTravelled = 0;
        List<Waypoint> program = [.. input.First().Select(CharToWaypoint)];
        Waypoint currentWaypoint = Waypoint.Red;

        for (int i = 0; i < program.Count; i++)
        {
            int bestIndex = -1;
            int bestDelta = int.MinValue;

            for (int j = i; j < program.Count; j++)
            {
                Waypoint next = program[j];
                int delta = DistanceTo(currentWaypoint, next);
                if (delta > bestDelta)
                {
                    bestDelta = delta;
                    bestIndex = j;
                }

                if (bestDelta == NumberOfWaypoints)
                    break;
            }

            (program[i], program[bestIndex]) = (program[bestIndex], program[i]);
            currentWaypoint = program[i];
            distanceTravelled += bestDelta;
        }
        
        return distanceTravelled.ToString();
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());
    
    private static int DistanceTo(Waypoint current, Waypoint next)
    {
        if (current == next)
            return NumberOfWaypoints;
        
        int delta = next - current;
        if (current < next)
            return delta;
            
        return NumberOfWaypoints + delta;
    }

    private static Waypoint CharToWaypoint(char c)
    {
        return c switch
        {
            'r' => Waypoint.Red,
            'o' => Waypoint.Orange,
            'y' => Waypoint.Yellow,
            'g' => Waypoint.Green,
            'b' => Waypoint.Blue,
            'v' => Waypoint.Violet,
            _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
        };
    }
    
    private const string Sample = "roygbvroygbvroygbv";
}