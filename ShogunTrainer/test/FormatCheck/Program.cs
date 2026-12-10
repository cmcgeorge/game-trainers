// Headless verification for the Shogun trainer's game-knowledge layer (ShogunGame.cs): the shape
// of the overview grid the travel router walks, and the router itself. Exits 0 on success, 1 on
// any failure (Run.ps1 -Test). No game file or live process is touched.
//
// The grid is pinned to the evidence that fixed its width at 32 (it was once laid out 17 wide):
// at 32 every region is one compact block and the world is one connected piece, and the layout
// matches the general map printed in the game's manual. The 17-wide reading is checked to be the
// worse one so it cannot quietly come back.

using ShogunTrainer.Game;

int failures = 0;

void Check(string name, object? actual, object? expected)
{
    bool ok = Equals(actual, expected);
    Console.WriteLine($"  [{(ok ? "PASS" : "FAIL")}] {name}: got {actual ?? "null"}, expected {expected ?? "null"}");
    if (!ok) failures++;
}

byte[] grid = ShogunGame.ScreenRegion;
const int W = ShogunGame.MapWidth;

// Number of extra connected pieces regions break into when the cells are laid out `width` wide.
int Fragments(int width)
{
    var seen = new bool[grid.Length];
    var pieces = new Dictionary<int, int>();
    for (int s = 0; s < grid.Length; s++)
    {
        if (grid[s] == 0 || seen[s]) continue;
        pieces[grid[s]] = pieces.GetValueOrDefault(grid[s]) + 1;
        var stack = new Stack<int>();
        stack.Push(s); seen[s] = true;
        while (stack.Count > 0)
        {
            int a = stack.Pop(), col = a % width;
            foreach (int b in new[] { col + 1 < width ? a + 1 : -1, col > 0 ? a - 1 : -1, a + width, a - width })
            {
                if (b >= 0 && b < grid.Length && !seen[b] && grid[b] == grid[s]) { seen[b] = true; stack.Push(b); }
            }
        }
    }
    return pieces.Values.Sum(n => n - 1);
}

double MeanColumn(int region) =>
    Enumerable.Range(0, grid.Length).Where(a => grid[a] == region).Average(a => a % W);
double MeanRow(int region) =>
    Enumerable.Range(0, grid.Length).Where(a => grid[a] == region).Average(a => a / W);

Console.WriteLine("Overview grid shape:");
Check("map is 32 wide", ShogunGame.MapWidth, 32);
Check("map is 8 tall", ShogunGame.MapHeight, 8);
Check("grid has width x height cells", grid.Length, ShogunGame.MapWidth * ShogunGame.MapHeight);
Check("128 real screens", grid.Count(r => r != 0), 128);
Check("regions 2..35 all present", Enumerable.Range(2, 34).All(r => grid.Contains((byte)r)), true);
Check("no region id above 35", grid.All(r => r <= 35), true);
Check("area 0 is not a screen", ShogunGame.Passable(0), false);
Check("area 33 is the Temple of the Buddha (3)", (int)grid[33], 3);
Check("area 175 is Zen Masters Palace (19)", (int)grid[175], 19);
Check("area 255 is On the Shore (31)", (int)grid[255], 31);
Console.WriteLine();

Console.WriteLine("Width evidence (regions form compact blocks only at 32):");
int frag32 = Fragments(32), frag17 = Fragments(17);
Check("7 stray fragments at width 32", frag32, 7);
Check("17 wide scatters regions far more (47 fragments)", frag17, 47);
Check("no width from 8 to 64 beats 32",
    Enumerable.Range(8, 57).Where(w => w != 32).All(w => Fragments(w) > frag32), true);
Console.WriteLine();

Console.WriteLine("Layout agrees with the manual's general map:");
Check("Temple of the Buddha (3) is in the north-west", MeanColumn(3) < 4 && MeanRow(3) < 2, true);
Check("Shogun's Palace (10) lies west of the Mountains of Tears (14)", MeanColumn(10) < MeanColumn(14), true);
Check("West Palace (27) lies west of the East Palace (30)", MeanColumn(27) < MeanColumn(30), true);
Check("the Mountains of Tears (14) lie west of the West Palace (27)", MeanColumn(14) < MeanColumn(27), true);
Check("Tunnel of Love (20) is in the bottom row", MeanRow(20), 7.0);
Check("Old Palace (29) lies south of the East Palace (30)", MeanRow(29) > MeanRow(30), true);
Check("the shore (31) is in the south-east corner", MeanColumn(31) > 29 && MeanRow(31) == 7, true);
Console.WriteLine();

Console.WriteLine("Router:");
int[] real = Enumerable.Range(0, grid.Length).Where(ShogunGame.Passable).ToArray();
Check("every real screen is reachable from the Temple", real.All(a => ShogunGame.FindPath(33, a) is not null), true);
Check("Zen Masters Palace is reachable", ShogunGame.FindPath(33, 175) is not null, true);
Check("no route to an off-map area", ShogunGame.FindPath(33, 0) is null, true);
bool stepsLegal = real.All(a =>
{
    int[] p = ShogunGame.FindPath(200, a)!;
    for (int i = 1; i < p.Length; i++)
    {
        int d = p[i] - p[i - 1];
        bool sameRow = p[i] / W == p[i - 1] / W;
        if (!ShogunGame.Passable(p[i])) return false;
        if (!((Math.Abs(d) == 1 && sameRow) || Math.Abs(d) == W)) return false;
    }
    return true;
});
Check("every step is one screen E/W within a row or N/S by 32, onto a real screen", stepsLegal, true);
Check("Temple -> Seventh Heaven", ShogunGame.Directions(ShogunGame.FindPath(33, 2)!), "East 1 → North 1");
Check("south is +32", ShogunGame.Directions(ShogunGame.FindPath(66, 98)!), "South 1");
Check("Pawnbroker (22) from the Blue Caves (17) is one step east",
    ShogunGame.Directions(ShogunGame.FindPath(210, 211)!), "East 1");
Check("same screen", ShogunGame.Directions(ShogunGame.FindPath(33, 33)!), "you're already there");
Console.WriteLine();

Console.WriteLine(failures == 0 ? "ALL CHECKS PASSED" : $"{failures} CHECK(S) FAILED");
return failures == 0 ? 0 : 1;
