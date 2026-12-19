using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

/// <summary>Short, fast input and output. Use it with <c>using static FastIOCS;</c></summary>
public static class FastIOCS
{
    static readonly Stream input = Console.OpenStandardInput();
    static readonly byte[] buf = new byte[1 << 16];
    static int pos, len;
    static bool started;
    static readonly StreamWriter output = OpenOutput();

    static StreamWriter OpenOutput()
    {
        var w = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false), 1 << 16) { NewLine = "\n" };
        AppDomain.CurrentDomain.ProcessExit += (_, _) => w.Flush();
        AppDomain.CurrentDomain.UnhandledException += (_, _) => w.Flush();
        return w;
    }

    // .NET first runs a slow version of each method and improves it later. These are worth compiling well at once.
    const MethodImplOptions Hot = MethodImplOptions.AggressiveOptimization;

    // ---------- input ----------

    // Next byte without taking it, or -1 at the end of the input.
    static int Peek() => pos < len ? buf[pos] : Refill();

    static int Refill()
    {
        output.Flush();   // we may be about to wait for an answer (interactive problems)
        pos = 0;
        len = input.Read(buf, 0, buf.Length);
        if (!started)
        {
            started = true;
            if (len >= 3 && buf[0] == 0xEF && buf[1] == 0xBB && buf[2] == 0xBF) pos = 3;   // UTF-8 mark
        }
        return pos < len ? buf[pos] : -1;
    }

    [MethodImpl(Hot)]
    static int SkipSpaces()
    {
        int c;
        while ((c = Peek()) >= 0 && c <= ' ') pos++;
        return c;
    }

    static int Token()
    {
        int c = SkipSpaces();
        if (c < 0) throw new EndOfStreamException("FastIOCS: there is no more input to read.");
        return c;
    }

    /// <summary>Is there another token? Skips spaces and line ends.</summary>
    public static bool HasNext() => SkipSpaces() >= 0;

    /// <summary>Is there anything left, even an empty line? Skips nothing.</summary>
    public static bool HasLine() => Peek() >= 0;

    [MethodImpl(Hot)]
    public static long Long()
    {
        int c = Token();
        bool negative = c == '-';
        if (c == '-' || c == '+') { pos++; c = Peek(); }
        if (c < '0' || c > '9')
            throw new FormatException(c < 0
                ? "FastIOCS: expected a number, but the input ended."
                : $"FastIOCS: expected a number, but found '{(char)c}'.");

        // Built as a negative number, because long.MinValue has no positive twin.
        long x = 0;
        do
        {
            // Local copies: much faster than touching the fields for every digit.
            byte[] b = buf;
            int p = pos, end = len;
            while (p < end && (uint)(b[p] - '0') <= 9) x = checked(x * 10 - (b[p++] - '0'));
            pos = p;
        } while (pos == len && Refill() >= 0);
        return negative ? x : checked(-x);
    }

    public static int Int() => checked((int)Long());

    public static double Double() => double.Parse(Str(), NumberStyles.Float, CultureInfo.InvariantCulture);

    /// <summary>The next character that is not a space.</summary>
    public static char Char()
    {
        int c = Token();
        pos++;
        return (char)c;
    }

    /// <summary>The next word: everything up to a space or line end.</summary>
    public static string Str()
    {
        Token();
        return TakeUntil(false);
    }

    /// <summary>The rest of the current line, like getline in C++.</summary>
    public static string Line()
    {
        if (!HasLine()) throw new EndOfStreamException("FastIOCS: there is no more input to read.");
        string s = TakeUntil(true);
        if (Peek() == '\n') pos++;
        return s.EndsWith('\r') ? s[..^1] : s;
    }

    static string TakeUntil(bool lineEnd)
    {
        byte[] saved = null;   // only needed when the text crosses the end of the buffer
        int count = 0;
        while (true)
        {
            int start = pos;
            while (pos < len && (lineEnd ? buf[pos] != '\n' : buf[pos] > ' ')) pos++;
            int part = pos - start;

            if (pos < len && saved == null) return Encoding.UTF8.GetString(buf, start, part);

            if (saved == null) saved = new byte[Math.Max(256, 2 * part)];
            if (count + part > saved.Length) Array.Resize(ref saved, 2 * (count + part));
            Array.Copy(buf, start, saved, count, part);
            count += part;

            if (pos < len || Refill() < 0) return Encoding.UTF8.GetString(saved, 0, count);
        }
    }

    public static int[] Ints(int n)
    {
        var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = Int();
        return a;
    }

    public static long[] Longs(int n)
    {
        var a = new long[n];
        for (int i = 0; i < n; i++) a[i] = Long();
        return a;
    }

    public static string[] Strs(int n)
    {
        var a = new string[n];
        for (int i = 0; i < n; i++) a[i] = Str();
        return a;
    }

    /// <summary>Reads one value of any type that has Parse.</summary>
    public static T Read<T>() where T : IParsable<T>
    {
        if (typeof(T) == typeof(int)) return (T)(object)Int();
        if (typeof(T) == typeof(long)) return (T)(object)Long();
        if (typeof(T) == typeof(char)) return (T)(object)Char();
        return T.Parse(Str(), CultureInfo.InvariantCulture);
    }

    public static void Read<A>(out A a) where A : IParsable<A> => a = Read<A>();

    public static void Read<A, B>(out A a, out B b) where A : IParsable<A> where B : IParsable<B>
    {
        a = Read<A>(); b = Read<B>();
    }

    public static void Read<A, B, C>(out A a, out B b, out C c)
        where A : IParsable<A> where B : IParsable<B> where C : IParsable<C>
    {
        a = Read<A>(); b = Read<B>(); c = Read<C>();
    }

    public static void Read<A, B, C, D>(out A a, out B b, out C c, out D d)
        where A : IParsable<A> where B : IParsable<B> where C : IParsable<C> where D : IParsable<D>
    {
        a = Read<A>(); b = Read<B>(); c = Read<C>(); d = Read<D>();
    }

    public static void Read<A, B, C, D, E>(out A a, out B b, out C c, out D d, out E e)
        where A : IParsable<A> where B : IParsable<B> where C : IParsable<C> where D : IParsable<D> where E : IParsable<E>
    {
        a = Read<A>(); b = Read<B>(); c = Read<C>(); d = Read<D>(); e = Read<E>();
    }

    // ---------- output ----------

    /// <summary>Prints one value. Arrays and other collections are printed with spaces between the items.</summary>
    public static void Print<T>(T x)
    {
        if (x is string s)
        {
            output.Write(s);
        }
        else if (x is ISpanFormattable)
        {
            // Numbers always use '.', whatever the language of the computer.
            Span<char> text = stackalloc char[64];
            if (((ISpanFormattable)x).TryFormat(text, out int n, default, CultureInfo.InvariantCulture)) output.Write(text[..n]);
            else output.Write(((ISpanFormattable)x).ToString(null, CultureInfo.InvariantCulture));
        }
        else if (x is char[] letters)
        {
            output.Write(letters);
        }
        else if (x is IEnumerable items)
        {
            bool first = true;
            foreach (object item in items)
            {
                if (!first) output.Write(' ');
                first = false;
                Print(item);
            }
        }
        else
        {
            output.Write(x?.ToString());
        }
    }

    public static void Print(char[] letters) => output.Write(letters);

    public static void Print<T>(T[] a)
    {
        for (int i = 0; i < a.Length; i++)
        {
            if (i > 0) output.Write(' ');
            Print(a[i]);
        }
    }

    public static void Print<T>(List<T> a)
    {
        for (int i = 0; i < a.Count; i++)
        {
            if (i > 0) output.Write(' ');
            Print(a[i]);
        }
    }

    public static void Println() => output.Write('\n');
    public static void Println<T>(T x) { Print(x); Println(); }
    public static void Println(char[] letters) { Print(letters); Println(); }
    public static void Println<T>(T[] a) { Print(a); Println(); }
    public static void Println<T>(List<T> a) { Print(a); Println(); }

    public static void Println<A, B>(A a, B b)
    {
        Print(a); Print(' '); Println(b);
    }

    public static void Println<A, B, C>(A a, B b, C c)
    {
        Print(a); Print(' '); Println(b, c);
    }

    public static void Println<A, B, C, D>(A a, B b, C c, D d)
    {
        Print(a); Print(' '); Println(b, c, d);
    }

    public static void Println<A, B, C, D, E>(A a, B b, C c, D d, E e)
    {
        Print(a); Print(' '); Println(b, c, d, e);
    }

    /// <summary>A number with a fixed count of decimals: Fixed(3.14159, 2) is "3.14".</summary>
    public static string Fixed(double x, int decimals) => x.ToString("F" + decimals, CultureInfo.InvariantCulture);

    /// <summary>Sends the output now. Rarely needed: it happens at exit and before waiting for input.</summary>
    public static void Flush() => output.Flush();
}
