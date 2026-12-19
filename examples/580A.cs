// https://codeforces.com/problemset/problem/580/A
#:package FastIOCS@0.2.0
using static FastIOCS;

int n = Int();
int[] a = Ints(n);

int best = 1, run = 1;
for (int i = 1; i < n; i++)
{
    run = a[i] >= a[i - 1] ? run + 1 : 1;
    best = Math.Max(best, run);
}
Println(best);
