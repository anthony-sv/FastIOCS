// https://codeforces.com/problemset/problem/220/A
#:package FastIOCS@0.2.0
using static FastIOCS;

int n = Int();
int[] a = Ints(n);
int[] sorted = [.. a.Order()];

int wrong = a.Zip(sorted).Count(pair => pair.First != pair.Second);
Println(wrong <= 2 ? "YES" : "NO");
