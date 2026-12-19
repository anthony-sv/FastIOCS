// https://atcoder.jp/contests/abc212/tasks/abc212_c
#:package FastIOCS@0.2.0
using static FastIOCS;

Read(out int n, out int m);
int[] a = Ints(n), b = Ints(m);
Array.Sort(a);
Array.Sort(b);

int i = 0, j = 0, best = int.MaxValue;
while (i < n && j < m)
{
    best = Math.Min(best, Math.Abs(a[i] - b[j]));
    if (a[i] < b[j]) i++;   // the smaller one can only get closer by growing
    else j++;
}
Println(best);
