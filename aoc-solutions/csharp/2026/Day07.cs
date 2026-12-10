using Common;

namespace _2026;

public static class Day07
{
    public static string Part1(IEnumerable<string> input)
    {
        List<ILocation> unresolved = ParseInput(input).ToList();
        ILocation needle = unresolved.First(location => location.IsShovel);

        List<ILocation> resolved = [];
        while (true)
        {
            bool locationResolved = false;
            
            for (int i = unresolved.Count - 1; i >= 0; i--)
            {
                if (unresolved[i].IsAbsolute)
                {
                    resolved.Add(unresolved[i]);
                    unresolved.RemoveAt(i);
                    locationResolved = true;
                    continue;
                }

                if (unresolved[i] is RelativeLocation rel)
                {
                    ILocation? relativeTo = resolved.FirstOrDefault(loc => rel.DependsOn(loc.Name));
                    if (relativeTo is null)
                        continue;
                    
                    rel.ApplyDependency(relativeTo);
                    unresolved.RemoveAt(i);
                    resolved.Add(rel);
                    Console.Error.WriteLine($"Relative location '{rel.Name}' resolved");
                    locationResolved = true;
                    continue;
                }

                if (unresolved[i] is BetweenLocation betw)
                {
                    foreach (ILocation relativeTo in resolved.Where(loc => betw.DependsOn(loc.Name)))
                    {
                        betw.ApplyDependency(relativeTo);
                    }
                    
                    if (!betw.IsAbsolute)
                        continue;
                    
                    unresolved.RemoveAt(i);
                    resolved.Add(betw);
                    Console.Error.WriteLine($"'Between' location '{betw.Name}' resolved");
                    locationResolved = true;
                }
            }

            if (needle.IsAbsolute)
                break;

            if (!locationResolved)
                break;
        }
        
        Console.Error.WriteLine($"Found SHOVEL with {resolved.Count} locations resolved, {unresolved.Count} locations still open");
        
        return $"{needle.X},{needle.Y}";
    }

    public static string Part1Sample() => Part1(Sample.Lines());
    
    public static string Part2(IEnumerable<string> input)
    {
        List<ILocation> unresolved = ParseInput(input).ToList();

        List<ILocation> resolved = [];
        while (true)
        {
            bool locationResolved = false;
            
            for (int i = unresolved.Count - 1; i >= 0; i--)
            {
                if (unresolved[i].IsAbsolute)
                {
                    resolved.Add(unresolved[i]);
                    unresolved.RemoveAt(i);
                    locationResolved = true;
                    continue;
                }

                if (unresolved[i] is RelativeLocation rel)
                {
                    ILocation? relativeTo = resolved.FirstOrDefault(loc => rel.DependsOn(loc.Name));
                    if (relativeTo is null)
                        continue;
                    
                    rel.ApplyDependency(relativeTo);
                    unresolved.RemoveAt(i);
                    resolved.Add(rel);
                    Console.Error.WriteLine($"Relative location '{rel.Name}' resolved");
                    locationResolved = true;
                    continue;
                }

                if (unresolved[i] is BetweenLocation betw)
                {
                    foreach (ILocation relativeTo in resolved.Where(loc => betw.DependsOn(loc.Name)))
                    {
                        betw.ApplyDependency(relativeTo);
                    }
                    
                    if (!betw.IsAbsolute)
                        continue;
                    
                    unresolved.RemoveAt(i);
                    resolved.Add(betw);
                    Console.Error.WriteLine($"'Between' location '{betw.Name}' resolved");
                    locationResolved = true;
                }
            }

            if (!locationResolved)
                break;
        }
        
        return string.Empty;
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());

    private static IEnumerable<ILocation> ParseInput(IEnumerable<string> input)
    {
        foreach (string line in input)
        {
            string[] words = line.Split(' ');
            string name = words[0];

            if (words[2] == "at")
            {
                string[] coordinates = words[3].Split(',');
                AbsoluteLocation abs = new(name, int.Parse(coordinates[0]), int.Parse(coordinates[1]));
                yield return abs;
                continue;
            }
            
            if (words[3] == "from")
            {
                string[] coordinates = words[2].Split(',');
                string relativeToName = words[4];
                RelativeLocation rel = new(name, relativeToName, int.Parse(coordinates[0]), int.Parse(coordinates[1]));
                yield return rel;
                continue;
            }
            
            // "between" location
            string relativeTo1Name = words[3];
            string relativeTo2Name = words[5];
            BetweenLocation betw = new(name, relativeTo1Name, relativeTo2Name);
            yield return betw;
        }
    }
    
    private const string Sample = """
                                  A is at 10606,13707
                                  B is +17,-161 from A
                                  C is -91,+60 from D
                                  E is at 10379,13888
                                  G is +0,-0 from H
                                  SHOVEL is between F and C
                                  F is at 9960,13817
                                  D is between E and B
                                  """;
}

internal interface ILocation
{
    string Name { get; }
    bool IsShovel => Name == "SHOVEL";
    bool IsAbsolute { get; }
    int X { get; }
    int Y { get; }
    bool DependsOn(string name);
    void ApplyDependency(ILocation location);
    IEnumerable<string> DependsOnNames { get; }
}

internal sealed class AbsoluteLocation : ILocation
{
    public string Name { get; }
    public bool IsAbsolute => true;
    public int X { get; }
    public int Y { get; }
    public IEnumerable<string> DependsOnNames => [];

    public AbsoluteLocation(string name, int x, int y)
    {
        Name = name;
        X = x;
        Y = y;
    }

    public bool DependsOn(string name) => false;
    public void ApplyDependency(ILocation location) { }
}

internal sealed class RelativeLocation : ILocation
{
    public string Name { get; }
    public string RelativeToName { get; }
    public bool IsAbsolute { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public int DeltaX { get; }
    public int DeltaY { get; }
    public bool DependsOn(string name) => !IsAbsolute && RelativeToName == name;
    public IEnumerable<string> DependsOnNames => [RelativeToName];
    
    public RelativeLocation(string name, string relativeToName, int deltaX, int deltaY)
    {
        Name = name;
        RelativeToName = relativeToName;
        DeltaX = deltaX;
        DeltaY = deltaY;
    }

    public void ApplyDependency(ILocation location)
    {
        if (!location.IsAbsolute)
            throw new InvalidOperationException("The given location is not absolute!");

        if (IsAbsolute)
            return;
        
        IsAbsolute = true;
        X = location.X + DeltaX;
        Y = location.Y + DeltaY;
    }
}

internal sealed class BetweenLocation : ILocation
{
    public string Name { get; }
    public string RelativeToName1 { get; }
    public string RelativeToName2 { get; }
    public bool IsAbsolute { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool DependsOn(string name) => !IsAbsolute && (RelativeToName1 == name || RelativeToName2 == name);
    public IEnumerable<string> DependsOnNames => [RelativeToName1, RelativeToName2];
    
    public BetweenLocation(string name, string relativeToName1, string relativeToName2)
    {
        Name = name;
        RelativeToName1 = relativeToName1;
        RelativeToName2 = relativeToName2;
    }

    public void ApplyDependency(ILocation location)
    {
        if (!location.IsAbsolute)
            throw new InvalidOperationException("The given location is not absolute!");
        
        if (relativeTo1 is null && location.Name == RelativeToName1)
            relativeTo1 = location;
        else if (relativeTo2 is null && location.Name == RelativeToName2)
            relativeTo2 = location;

        if (relativeTo1 is not null && relativeTo2 is not null)
        {
            IsAbsolute = true;
            X = (relativeTo2.X - relativeTo1.X) / 2 + relativeTo1.X;
            Y = (relativeTo2.Y - relativeTo1.Y) / 2 + relativeTo1.Y;
        }
    }

    private ILocation? relativeTo1;
    private ILocation? relativeTo2;
}