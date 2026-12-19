// Builds the single file that a judge needs: your solution with the library pasted below it.
//   fastiocs-bundle solution.cs [output.cs]
using System.Reflection;
using System.Text.RegularExpressions;

if (args.Length is < 1 or > 2 || args[0] is "-h" or "--help")
{
    Console.Error.WriteLine("usage: fastiocs-bundle solution.cs [output.cs]");
    return 1;
}

string solution = Path.GetFullPath(args[0]);
string target = Path.GetFullPath(args.Length == 2 ? args[1] : Path.ChangeExtension(solution, ".submit.cs"));

if (!File.Exists(solution)) return Fail($"there is no file {solution}");
if (string.Equals(solution, target, StringComparison.OrdinalIgnoreCase)) return Fail("the output would overwrite the solution");

// The ones 'dotnet run' adds by itself. A judge may not, so they are written out.
var usings = new SortedSet<string>(StringComparer.Ordinal)
{
    "using System;", "using System.Collections.Generic;", "using System.IO;",
    "using System.Linq;", "using System.Threading;", "using System.Threading.Tasks;",
};

string[] source = File.ReadAllLines(solution);
WarnAboutVersion(source);
string code = TakeUsings(source);
string lib = TakeUsings(Library());

if (Regex.IsMatch(code, @"^\s*namespace\s+[\w.]+\s*;", RegexOptions.Multiline))
    return Fail("'namespace X;' would swallow the library, remove it from the solution");
if (Regex.IsMatch(code, @"\bclass\s+FastIOCS\b"))
    return Fail("the solution already contains the library");

// 'using static' goes last and 'using X = Y' after it, only to make the top easier to read.
var ordered = usings.OrderBy(u => u.TrimEnd(';'), StringComparer.Ordinal).OrderBy(u => u.Contains('=') ? 2 : u.StartsWith("using static ") ? 1 : 0);
string text = string.Join("\n", ordered) + "\n\n" + code
    + "\n\n// ===== FastIOCS (MIT License, (c) 2026 anthony-sv) =====\n#nullable disable\n" + lib + "\n";
File.WriteAllText(target, text);
Console.WriteLine($"wrote {target}");
return 0;

int Fail(string why)
{
    Console.Error.WriteLine($"bundle: {why}");
    return 1;
}

// The library is stored inside this tool, so it works without the repo.
string[] Library()
{
    using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("FastIOCS.cs")!;
    return new StreamReader(stream).ReadToEnd().ReplaceLineEndings("\n").Split('\n');
}

// What you tested and what you submit should be the same library.
void WarnAboutVersion(string[] lines)
{
    string mine = Assembly.GetExecutingAssembly().GetName().Version!.ToString(3);
    foreach (string line in lines)
        if (Regex.Match(line, @"^\s*#:package\s+FastIOCS@(\S+)") is { Success: true } m && m.Groups[1].Value != mine)
            Console.Error.WriteLine($"warning: the solution uses FastIOCS {m.Groups[1].Value}, but this tool pastes {mine}");
}

// Moves the 'using' lines from the top of a file into the set, and returns the rest.
// '#:' lines only mean something to 'dotnet run', so they are dropped.
string TakeUsings(string[] lines)
{
    var rest = new List<string>();
    bool top = true;
    foreach (string line in lines)
    {
        string s = line.Trim();
        if (s.StartsWith("#:") || s.StartsWith("#!")) continue;
        if (top && Regex.Match(s, @"^(?:global\s+)?(using\s+(?:static\s+[\w.]+|\w+\s*=\s*[^;]+|[\w.]+)\s*;)\s*(?://.*)?$") is { Success: true } m)
        {
            usings.Add(Regex.Replace(m.Groups[1].Value, @"\s+", " "));
            continue;
        }
        if (s != "" && !s.StartsWith("//")) top = false;
        rest.Add(line);
    }
    return string.Join("\n", rest).Trim();
}
