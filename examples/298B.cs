// https://codeforces.com/problemset/problem/298/B
#:package FastIOCS@0.2.0
using static FastIOCS;

Read(out int t, out int sx, out int sy, out int ex, out int ey);
string wind = Str();

for (int i = 0; i < t; i++)
{
    // move only when the wind pushes the boat closer
    switch (wind[i])
    {
        case 'E' when sx < ex: sx++; break;
        case 'W' when sx > ex: sx--; break;
        case 'N' when sy < ey: sy++; break;
        case 'S' when sy > ey: sy--; break;
    }
    if (sx == ex && sy == ey)
    {
        Println(i + 1);
        return;
    }
}
Println(-1);
