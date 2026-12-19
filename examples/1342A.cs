// https://codeforces.com/problemset/problem/1342/A
#:package FastIOCS@0.2.0
using static FastIOCS;

int t = Int();
while (t-- > 0)
{
    Read(out long x, out long y, out long a, out long b);
    var (lo, hi) = (Math.Min(x, y), Math.Max(x, y));

    // either pay a for every step, or pay b for the shared part and a for the rest
    Println(Math.Min(a * (x + y), b * lo + a * (hi - lo)));
}
