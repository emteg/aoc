using System.Drawing;
using Common;

namespace _2026;

public static class Day03
{
    public static string Part1(IEnumerable<string> input)
    {
        List<List<char>> grid = BuildGrid(input);

        int squaresFound = FindStraightSquares(grid);

        return squaresFound.ToString();
    }

    public static string Part1Sample() => Part1(Sample.Lines());

    private static int FindStraightSquares(List<List<char>> grid)
    {
        int squaresFound = 0;
        for (int row = 0; row < grid.Count -1; row++)
        {
            for (int leftCol = 0; leftCol < grid[row].Count - 1; leftCol++)
            {
                if (grid[row][leftCol].IsFree())
                    continue;
                
                Point topLeft = new Point(leftCol, row);

                for (int rightCol = leftCol + 1; rightCol < grid[row].Count; rightCol++)
                {
                    if (grid[row][rightCol].IsFree())
                        continue;
                    
                    Point topRight = new Point(rightCol, row);
                    int width = topRight.X - topLeft.X + 1;
                    int bottom = row + width - 1;
                    
                    if (bottom > grid.Count - 1)
                        continue;
                    
                    if (grid[bottom][leftCol].IsFree())
                        continue;
                    
                    if (grid[bottom][rightCol].IsFree())
                        continue;
                    
                    squaresFound++;
                }
            }
        }

        return squaresFound;
    }

    private static List<List<char>> BuildGrid(IEnumerable<string> input)
    {
        List<List<char>> grid =
        [
            .. input.Select(line => (List<char>)[.. line.ToCharArray()])
        ];
        return grid;
    }

    public static string Part2(IEnumerable<string> input)
    {
        List<List<char>> grid = BuildGrid(input);

        int squaresFound = FindStraightSquares(grid);
        squaresFound += FindSkewedSquares(grid);
        
        return squaresFound.ToString();
    }
    
    public static string Part2Sample() => Part2(Sample.Lines());

    private static int FindSkewedSquares(List<List<char>> grid)
    {
        int squaresFound = 0;
        for (int row = 0; row < grid.Count - 1; row++)
        {
            for (int col = 1; col < grid[row].Count - 1; col++)
            {
                // start at index 1 from left because no rotated square can exist at index 0
                // for this reason we also iterate only to (width - 2) for the top of the square
                
                if (grid[row][col].IsFree())
                    continue;
                
                Point top = new Point(col, row);
                Skew skew = new() { Top = top };

                for (int right = 1; right < grid[row].Count; right++)
                {
                    skew.Right = right;
                    for (int down = 1; down < grid.Count; down++)
                    {
                        skew.Down = down;
                        
                        if (skew.LeftCorner.X < 0)
                            continue;
                        
                        if (skew.RightCorner.X > grid[row].Count - 1)
                            continue;
                        
                        if (skew.BottomCorner.Y > grid.Count - 1)
                            continue;
                        
                        if (grid[skew.RightCorner.Y][skew.RightCorner.X].IsFree())
                            continue;
                        
                        if (grid[skew.BottomCorner.Y][skew.BottomCorner.X].IsFree())
                            continue;
                        
                        if (grid[skew.LeftCorner.Y][skew.LeftCorner.X].IsFree())
                            continue;
                        
                        squaresFound++;
                    }
                }
            }
        }

        return squaresFound;
    }
    
    private const string Sample = """
                                  #######
                                  #######
                                  #######
                                  #######
                                  #######
                                  #######
                                  #######
                                  """;

    private static bool IsFree(this char c) => c == '.';
}

internal struct Skew
{
    public int Right;
    public int Down;
    public Point Top;
    public Point RightCorner => new Point(Top.X + Right, Top.Y + Down);
    public Point BottomCorner => new Point(Top.X + Right - Down, Top.Y + Right + Down);
    public Point LeftCorner => new Point(Top.X - Down, Top.Y + Right);
}