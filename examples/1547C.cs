// https://codeforces.com/problemset/problem/1547/C
#:package FastIOCS@0.2.0
using static FastIOCS;

int t = Int();
while (t-- > 0)
{
    Read(out int k, out int n, out int m);
    int[] a = Ints(n), b = Ints(m);

    var order = new List<int>(n + m);
    int i = 0, j = 0;
    bool ok = true;
    while (ok && (i < n || j < m))
    {
        if (i < n && a[i] <= k)
        {
            if (a[i] == 0) k++;
            order.Add(a[i++]);
        }
        else if (j < m && b[j] <= k)
        {
            if (b[j] == 0) k++;
            order.Add(b[j++]);
        }
        else ok = false;
    }
    if (ok) Println(order);
    else Println(-1);
}
