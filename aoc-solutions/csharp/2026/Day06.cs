using System.Drawing;
using Common;

namespace _2026;

internal struct Light
{
    public int Id { get; }
    public int ConnectionsCount { get; private set; }
    public IEnumerable<int> ConnectedIds => connectedIds[..ConnectionsCount];
    public int DistanceFromCorners { get; private set; } = -1;
    public bool IsCorner => ConnectionsCount == 2;
    public bool IsEdge => ConnectionsCount == 3;
    public Point? Location { get; private set; } = null;

    public Light(int id)
    {
        Id = id;
    }

    public Light ConnectTo(int id)
    {
        if (connectedIds.Contains(id))
            return this;
        
        if (ConnectionsCount == 4)
            throw new InvalidOperationException("Can't connect to more than 4 lights");

        connectedIds[ConnectionsCount] = id;
        ConnectionsCount++;
        return this;
    }

    public Light DistanceFromCornerIfLower(int distance)
    {
        if (DistanceFromCorners < 0 || distance < DistanceFromCorners)
            DistanceFromCorners = distance;

        return this;
    }

    public Light SetLocation(Point location)
    {
        Location = location;
        return this;
    }
    
    private readonly int[] connectedIds = [-1, -1, -1, -1];
}

public static class Day06
{
    public static string Part1(IEnumerable<string> input)
    {
        Dictionary<int, Light> lights = ParseInput(input);
        int[] cornerIds = lights.Values.Where(light => light.IsCorner).Select(light => light.Id).ToArray();
        int largestDistanceLightId = CalculateDistancesFromCorners(lights, cornerIds);

        return largestDistanceLightId.ToString();
    }

    private static int CalculateDistancesFromCorners(Dictionary<int, Light> lights, int[] cornerIds)
    {
        Queue<(Light Light, int Distance)> queue = new();
        foreach (int id in cornerIds) 
            queue.Enqueue((lights[id], 0));

        int largestDistance = int.MinValue;
        int largestDistanceLightId = -1;
        HashSet<int> completedLightIds = [];
        while (queue.Count > 0)
        {
            (Light light, int distance) = queue.Dequeue();
            if (completedLightIds.Contains(light.Id))
                continue;

            if (distance > largestDistance)
            {
                largestDistance = distance;
                largestDistanceLightId = light.Id;
            }
            
            lights[light.Id] = light.DistanceFromCornerIfLower(distance);
            completedLightIds.Add(light.Id);
            foreach (int id in light.ConnectedIds) 
                queue.Enqueue((lights[id], distance + 1));
        }

        return largestDistanceLightId;
    }

    public static string Part1Sample() => Part1(Sample.Lines());

    public static string Part2(IEnumerable<string> input)
    {
        Dictionary<int, Light> lights = ParseInput(input);
        int[] cornerIds = lights.Values.Where(light => light.IsCorner).Select(light => light.Id).ToArray();
        _ = CalculateDistancesFromCorners(lights, cornerIds);
        
        lights[cornerIds[0]] = lights[cornerIds[0]].SetLocation(new Point(0, 0));
        Size delta = new(1, 0);
        Light previousLight = lights[cornerIds[0]];
        int neighborId = lights[cornerIds[0]].ConnectedIds.First();
        while (true)
        {
            Light light = lights[neighborId];
            light.SetLocation(previousLight.Location!.Value + delta);
            lights[neighborId] = light;

            if (light.IsCorner)
                break;
            
            bool lightFound = false;
            foreach (int id in light.ConnectedIds)
            {
                if (lights[id].Location is not null)
                    continue;
                
                if (lights[id].IsCorner || lights[id].IsEdge)
                {
                    neighborId = id;
                    lightFound = true;
                    break;
                }
            }

            if (!lightFound)
                break;
            
            previousLight = light;
        }

        //lights[1] = lights[1].SetLocation(new Point(47, 30));
        //lights[2] = lights[2].SetLocation(new Point(29, 59));
        //lights[3] = lights[3].SetLocation(new Point(56, 35));
        
        return string.Empty;
    }

    public static string Part2Sample() => Part2(Sample.Lines());

    private static Dictionary<int, Light> ParseInput(IEnumerable<string> input)
    {
        Dictionary<int, Light> lights = [];

        foreach (string line in input)
        {
            string[] split = line.Split('-');
            int id = int.Parse(split[0]);
            string[] connectedIds = split[1].Split(',');

            if (!lights.TryGetValue(id, out Light light))
            {
                light = new Light(id);
                lights.Add(id, light);
            }
            foreach (string s in connectedIds)
            {
                int currentId = int.Parse(s);
                
                lights[light.Id] = light.ConnectTo(currentId);;
                if (lights.TryGetValue(currentId, out Light otherLight))
                {
                    lights[otherLight.Id] = otherLight.ConnectTo(id);
                    continue;
                }
                
                Light newLight = new(currentId);
                lights.Add(newLight.Id, newLight.ConnectTo(id));
            }
        }

        return lights;
    }

    private const string Sample = """
                                  7-8
                                  6-9,8
                                  1-4,6
                                  5-7,6,2
                                  9-2,4
                                  3-1
                                  8-3
                                  """;
}