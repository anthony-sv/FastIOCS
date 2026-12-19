# FastIOCS

Short, fast input and output for competitive programming in C#.

```cs
using static FastIOCS;

Read(out int n, out long k);
int[] a = Ints(n);

Println(a.Sum() + k);
Println(a);              // 1 2 3
```

It is one file, [src/FastIOCS.cs](https://github.com/anthony-sv/FastIOCS/blob/main/src/FastIOCS.cs), and it adds one name to your program: `FastIOCS`.

## Reading

Everything except `Line` skips spaces and line ends first, like `cin` in C++.

| Call | Reads |
|---|---|
| `Int()` `Long()` `Double()` `Str()` `Char()` | one value (`Str` is one word) |
| `Ints(n)` `Longs(n)` `Strs(n)` | an array |
| `Read(out int n, out string s)` | 1 to 5 values of any type that has `Parse` |
| `Read<decimal>()` | one value of such a type |
| `Line()` | the rest of the current line |
| `HasNext()` | nothing: tells you if there is another token |
| `HasLine()` | nothing: tells you if there is anything left |

`Line()` works like `getline`: after `Int()`, it first returns what is left of the line with the number.

Wrong input throws: text where a number should be, a number that does not fit, or no input left.

## Printing

| Call | Prints |
|---|---|
| `Print(x)` | one value, without a new line |
| `Println()` `Println(x)` `Println(x, y)` | up to 5 values, with spaces between them |
| `Println(array)` | the items, with spaces between them (a `char[]` is printed as a word) |
| `Println(Fixed(x, 6))` | a `double` with 6 decimals |
| `Flush()` | nothing: sends the output now |

You rarely need `Flush()`. The output is sent when the program ends, and before it waits for more input, so interactive problems work.

Don't mix it with `Console.WriteLine` or `Console.ReadLine`: the order of the output can change, and input can get lost.

If you write your own method called `Read` or `Print`, yours hides this one. Use `FastIOCS.Read(...)` in that case.

## Using it

With the .NET 10 SDK or newer, a solution is a single file that starts like this:

```cs
#:package FastIOCS@0.2.0
using static FastIOCS;
```

[template.cs](https://github.com/anthony-sv/FastIOCS/blob/main/template.cs) is a starting point, and [examples](https://github.com/anthony-sv/FastIOCS/tree/main/examples) has complete solutions.

In a normal project, use `dotnet add package FastIOCS` instead of the `#:package` line.

Run it with an input file:

```
dotnet run --file solution.cs < solution.in                  bash, cmd
Get-Content solution.in | dotnet run --file solution.cs      PowerShell
```

## Submitting

A judge doesn't have this package and takes a single file, so your solution has to include the library. Install the tool for that once:

```
dotnet tool install -g FastIOCS.Bundler
```

Then, before you submit:

```
fastiocs-bundle solution.cs
```

This writes `solution.submit.cs`: your code with the library below it. The tool pastes the library of its own version, and warns you if your solution uses another one. Update it with `dotnet tool update -g FastIOCS.Bundler`.

[SourceExpander](https://github.com/kzrnm/SourceExpander) works too, if you already use it.

## What the judge needs

.NET 8 and C# 12, or newer. On Codeforces, choose C# 13 (.NET SDK 9).

Your own code has to fit the judge's version too, even if your computer has a newer one.

## Working on the library

To use your local copy instead of the package, replace the `#:package` line with the path to `src`:

```cs
#:project C:/path/to/FastIOCS/src
```

The bundler runs from the repo with `dotnet run --project bundler -- solution.cs`.

To run the tests:

```
dotnet run --project tests                  the library
dotnet run --project tests -- --examples    also runs every example with the local library, normal and bundled
```

## License

MIT
