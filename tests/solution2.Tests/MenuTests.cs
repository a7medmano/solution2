using System.Diagnostics;
using Xunit;

namespace Solution2.Tests;

/// <summary>
/// Runs the real program, with real keystrokes on its real menu, and reads what it printed. A test
/// that called a helper would prove the helper; this proves the thing a person runs.
/// </summary>
public sealed class MenuTests
{
    /// <summary>Runs the built app with the given answers on stdin and returns what it printed.</summary>
    private static (int ExitCode, string Output) Run(params string[] answers)
    {
        var assembly = Path.Combine(AppContext.BaseDirectory, "solution2.dll");
        Assert.True(File.Exists(assembly), $"the app was not copied to {assembly}");

        var start = new ProcessStartInfo("dotnet", $"\"{assembly}\"")
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        using var process = Process.Start(start)!;
        foreach (var answer in answers) process.StandardInput.WriteLine(answer);
        process.StandardInput.Close();

        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        Assert.True(process.WaitForExit(30_000), "the program did not finish within 30 seconds");
        return (process.ExitCode, output);
    }

    /// <summary>Protects the arithmetic: the mean of 5 and 7 is 6, and it is printed as a whole number.</summary>
    [Fact]
    public void The_mean_of_two_added_numbers_is_printed()
    {
        var (exit, output) = Run("A", "5", "A", "7", "M", "Q");

        Assert.Equal(0, exit);
        Assert.Contains("5 added", output);
        Assert.Contains("7 added", output);
        Assert.Contains("The mean is 6", output);
        Assert.Contains("Goodbye", output);
    }

    /// <summary>Protects the empty case: a mean with no data says so instead of dividing by zero.</summary>
    [Fact]
    public void The_mean_with_no_data_says_there_is_nothing_to_average()
    {
        var (exit, output) = Run("M", "Q");

        Assert.Equal(0, exit);
        Assert.Contains("Unable to calculate the mean - no data", output);
    }

    /// <summary>Protects clearing: after C the list is empty, and the count says zero.</summary>
    [Fact]
    public void Clearing_the_list_leaves_it_empty()
    {
        var (exit, output) = Run("A", "1", "C", "N", "Q");

        Assert.Equal(0, exit);
        Assert.Contains("The list has been cleared", output);
        Assert.Contains("Number of elements: 0", output);
    }

    /// <summary>Protects the menu itself: a letter that is not on it is refused, and the program keeps going.</summary>
    [Fact]
    public void An_unknown_selection_is_refused_without_ending_the_program()
    {
        var (exit, output) = Run("Z", "Q");

        Assert.Equal(0, exit);
        Assert.Contains("Unknown selection, please try again", output);
        Assert.Contains("Goodbye", output);
    }
}
