#if NET11_0_OR_GREATER
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace MasonLab.Globalization.Tests;

// Runs tools/UpdateIso4217.cs against a small saved list. Once per test run (net11 only): the tool runs on the SDK, not
// on the target framework under test, and parallel runs would share its build output.
public sealed class UpdateIso4217ToolTests
{
    private const string ListOne = """
        <?xml version="1.0" encoding="UTF-8"?>
        <ISO_4217 Pblshd="2026-01-01">
          <CcyTbl>
            <CcyNtry><CtryNm>PAKISTAN</CtryNm><CcyNm>Pakistan Rupee</CcyNm><Ccy>PKR</Ccy><CcyNbr>586</CcyNbr><CcyMnrUnts>2</CcyMnrUnts></CcyNtry>
            <CcyNtry><CtryNm>CURAÇAO</CtryNm><CcyNm>Caribbean Guilder</CcyNm><Ccy>XCG</Ccy><CcyNbr>532</CcyNbr><CcyMnrUnts>2</CcyMnrUnts></CcyNtry>
            <CcyNtry><CtryNm>ZZ08_Gold</CtryNm><CcyNm>Gold</CcyNm><Ccy>XAU</Ccy><CcyNbr>959</CcyNbr><CcyMnrUnts>N.A.</CcyMnrUnts></CcyNtry>
          </CcyTbl>
        </ISO_4217>
        """;

    [Fact]
    public async Task Codes_the_new_list_drops_stay_in_the_table()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var root = RepoRoot();
        var directory = Directory.CreateTempSubdirectory("iso4217-");
        try
        {
            var list = Path.Combine(directory.FullName, "list-one.xml");
            var output = Path.Combine(directory.FullName, "Iso4217.Data.cs");
            await File.WriteAllTextAsync(list, ListOne, cancellation);
            File.Copy(Path.Combine(root, "src", "MasonLab.Globalization", "Iso4217.Data.cs"), output);

            await RunToolAsync(root, list, output, cancellation);

            var written = await File.ReadAllTextAsync(output, cancellation);
            Assert.Equal(Iso4217.All.Select(currency => currency.Code), Codes(written));
            Assert.Contains("published 2026-01-01", written, StringComparison.Ordinal);
            Assert.Contains("""new("ANG", 532, 2, "Netherlands Antillean Guilder", false),""", written, StringComparison.Ordinal);
            Assert.Contains("""new("BGN", 975, 2, "Bulgarian Lev", false),""", written, StringComparison.Ordinal);
            Assert.Contains("""new("CLF", 990, 4, "Unidad de Fomento", true),""", written, StringComparison.Ordinal);
            Assert.Matches(@"// Kept from earlier lists \(withdrawn since\): .*\bANG\b.*\bBGN\b", written);
            Assert.DoesNotContain("XAU", written, StringComparison.Ordinal);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static List<string> Codes(string table) =>
        [.. Regex.Matches(table, """new\("([A-Z]{3})",""").Select(match => match.Groups[1].Value)];

    private static async Task RunToolAsync(string root, string list, string output, CancellationToken cancellation)
    {
        var start = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argument in new[] { "run", Path.Combine("tools", "UpdateIso4217.cs"), "--", list, output })
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start)!;
        var stdout = process.StandardOutput.ReadToEndAsync(cancellation);
        var stderr = process.StandardError.ReadToEndAsync(cancellation);
        await process.WaitForExitAsync(cancellation);
        Assert.True(process.ExitCode == 0, $"The tool failed ({process.ExitCode}):\n{await stdout}\n{await stderr}");
    }

    private static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !directory.EnumerateFiles("*.slnx").Any())
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }
}
#endif
