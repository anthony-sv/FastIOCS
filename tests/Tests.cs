// dotnet run --project tests                 the library
// dotnet run --project tests -- --examples   also bundles and runs every example (slower)
//
// The library talks to the real stdin and stdout, so every test runs in its own process.
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using static FastIOCS;

string big = string.Join(" ", Enumerable.Range(0, 40_000).Select(i => (i - 20_000) * 1_000_003L));
string longWord = new string('a', 200_000) + "b";

var tests = new List<Test>
{
    new("ints", "5 -7\n\n +3 0", "5 -7 3 0\n", () => Println(Ints(4))),
    new("limits", "9223372036854775807 -9223372036854775808 2147483647 -2147483648",
        "9223372036854775807 -9223372036854775808 2147483647 -2147483648\n", () => Println(Long(), Long(), Int(), Int())),
    new("windows line ends", "1\r\n2 abc\r\n", "1 2 abc\n", () => Println(Int(), Int(), Str())),
    new("numbers across the buffer", big, big + "\n", () => Println(Longs(40_000))),
    new("word across the buffer", "x " + longWord + " 7", "x 200001 b 7\n", () =>
    {
        string x = Str(), s = Str();
        Println(x, s.Length, s[^1], Int());
    }),
    new("word that ends the input", longWord, "200001\n", () => Println(Str().Length)),
    new("read many", "1 20000000000 2.5 word x", "1 20000000000 2.5 word x\n", () =>
    {
        Read(out int a, out long b, out double c, out string d, out char e);
        Println(a, b, c, d, e);
    }),
    new("read one", "4 ab", "4 a b\n", () => Println(Read<int>(), Read<char>(), Read<char>())),
    new("chars", " a\n b", "ab\n", () => { Print(Char()); Println(Char()); }),
    new("words", "#. .#", "#.\n.#\n", () => { foreach (string row in Strs(2)) Println(row); }),
    new("lines", "2\nhello big world\r\n\nlast", "[][hello big world][][last]\n", () =>
    {
        Int();   // like getline in C++, the next Line() is what is left of the line with the 2
        while (HasLine()) Print($"[{Line()}]");
        Println();
    }),
    new("until the end", "1 2\n3 \n\n", "6\n", () =>
    {
        long sum = 0;
        while (HasNext()) sum += Long();
        Println(sum);
    }),
    new("accents", "año ñandú", "ñandú año 3\n", () =>
    {
        string a = Str(), b = Str();
        Println(b, a, a.Length);
    }),
    new("utf-8 mark", "\uFEFF12 3", "15\n", () => Println(Int() + Int())),
    new("empty input", "", "False False\n", () => Println(HasNext(), HasLine())),

    new("collections", "", "1 2 3\n4 5\n6 7\n1 2\nabc\n1 2 x\n\n", () =>
    {
        Println(new[] { 1, 2, 3 });
        Println(new List<int> { 4, 5 });
        Println(new[] { 5, 6 }.Select(x => x + 1));
        Println(new[] { 2, 1 }.Order());
        Println("abc".ToCharArray());
        Println(new[] { 1, 2 }, "x");
        Println(Array.Empty<int>());
    }),
    new("decimals in any language", "2.5", "2.5 0.333 1234567.89\n", () =>
    {
        CultureInfo.CurrentCulture = new CultureInfo("es-ES");   // writes 2,5
        Println(Double(), Fixed(1.0 / 3, 3), 1234567.89m);
    }),
    new("long output", "", string.Concat(Enumerable.Range(0, 50_000).Select(i => i + "\n")), () =>
    {
        for (int i = 0; i < 50_000; i++) Println(i);
    }),

    new("not a number", "abc", "before\n", () => { Println("before"); Int(); }, "found 'a'"),
    new("no more input", "1 ", "", () => { Int(); Int(); }, "no more input"),
    new("too big for int", "3000000000", "", () => Int(), "OverflowException"),
    new("too big for long", "9223372036854775808", "", () => Long(), "OverflowException"),
};

const string Interactive = "interactive";

if (args is ["--run", var wanted])
{
    if (wanted == Interactive)
    {
        // Prints without flushing, and then waits. The answer only comes if the question was sent.
        Println("?");
        int answer = Int();
        Println("!", answer);
    }
    else tests.Single(t => t.Name == wanted).Body();
    return 0;
}

int failed = 0;
foreach (var t in tests)
{
    var (code, stdout, stderr) = Run(Environment.ProcessPath!, ["--run", t.Name], t.Input);
    bool ok = stdout == t.Output && (t.Error == null ? code == 0 : code != 0 && stderr.Contains(t.Error));
    Report(t.Name, ok, $"exit code {code}\n  expected: {Short(t.Output)}\n  got:      {Short(stdout)}\n  stderr:   {Short(stderr)}");
}

using (var p = Start(Environment.ProcessPath!, ["--run", Interactive]))
{
    var question = p.StandardOutput.ReadLineAsync();
    bool asked = question.Wait(10_000) && question.Result == "?";
    if (asked)
    {
        p.StandardInput.WriteLine("42");
        p.StandardInput.Flush();   // stays open, like a judge would
        var reply = p.StandardOutput.ReadLineAsync();
        asked = reply.Wait(10_000) && reply.Result == "! 42";
    }
    Report(Interactive, asked, "the output did not arrive before the program waited for input");
    if (!p.WaitForExit(2_000)) p.Kill();
}

Report("source stored for SourceExpander",
    typeof(FastIOCS).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Any(a => a.Key.StartsWith("SourceExpander.EmbeddedSourceCode")),
    "the library was built without SourceExpander.Embedder");

if (args.Contains("--examples"))
{
    string root = AppContext.BaseDirectory;
    while (!File.Exists(Path.Combine(root, "Package.props"))) root = Path.GetDirectoryName(root.TrimEnd(Path.DirectorySeparatorChar))!;

    foreach (string input in Directory.GetFiles(Path.Combine(root, "examples"), "*.in").Order())
    {
        string source = Path.ChangeExtension(input, ".cs");
        string expected = File.ReadAllText(Path.ChangeExtension(input, ".out")).ReplaceLineEndings("\n");

        // Both files are compiled away from the repo. The submit file is alone there, like on a judge.
        string folder = Directory.CreateTempSubdirectory("fastiocs").FullName;
        try
        {
            // The examples use the published package. Here they must test the library in this repo.
            string local = Path.Combine(folder, "local.cs"), submit = Path.Combine(folder, "submit.cs");
            string code = File.ReadAllText(source);
            string localCode = Regex.Replace(code, @"^#:package FastIOCS@\S+", $"#:project {root.Replace('\\', '/')}/src", RegexOptions.Multiline);
            if (localCode == code) throw new InvalidOperationException($"{source} has no '#:package FastIOCS' line");
            File.WriteAllText(local, localCode);

            var bundle = Run("dotnet", ["run", "--project", Path.Combine(root, "bundler"), "--", source, submit], "");
            foreach (string file in new[] { local, submit })
            {
                var (exit, stdout, stderr) = bundle.Code == 0 ? Run("dotnet", ["run", "--file", file], File.ReadAllText(input)) : bundle;
                Report($"example {Path.GetFileName(source)}{(file == submit ? " (bundled)" : "")}", exit == 0 && stdout == expected,
                    $"expected: {Short(expected)}\n  got: {Short(stdout)}\n  {stderr}");
            }
        }
        finally { Directory.Delete(folder, true); }
    }
}

Console.WriteLine(failed == 0 ? "all passed" : $"{failed} failed");
return failed == 0 ? 0 : 1;

void Report(string name, bool ok, string details)
{
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}");
    if (ok) return;
    failed++;
    Console.WriteLine("  " + details);
}

static string Short(string s)
{
    s = s.Replace("\r", "\\r").Replace("\n", "\\n");
    return s.Length > 300 ? s[..300] + "..." : s;
}

static Process Start(string program, string[] arguments)
{
    var info = new ProcessStartInfo(program, arguments)
    {
        RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
        StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = new UTF8Encoding(false),
    };
    return Process.Start(info)!;
}

static (int Code, string Out, string Err) Run(string program, string[] arguments, string input)
{
    using var p = Start(program, arguments);
    var stdout = p.StandardOutput.ReadToEndAsync();
    var stderr = p.StandardError.ReadToEndAsync();
    try
    {
        p.StandardInput.Write(input);
        p.StandardInput.Close();
    }
    catch (IOException) { }   // the program ended without reading everything
    p.WaitForExit();
    return (p.ExitCode, stdout.Result, stderr.Result);
}

record Test(string Name, string Input, string Output, Action Body, string? Error = null);
