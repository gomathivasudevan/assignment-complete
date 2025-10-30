using System.Text.RegularExpressions;

namespace TaskManagementApi.Shared.Utilities;

/// <summary>
/// Utility class for sanitizing user input before logging
/// </summary>
public static partial class InputSanitization
{
    private const int MaxLogLength = 100;

    /// <summary>
    /// Sanitizes input for safe logging
    /// </summary>
    public static string SanitizeForLogging(object? input)
    {
        if (input == null)
        {
            return "[null]";
        }

        var inputStr = input.ToString() ?? string.Empty;

        // Remove line breaks and control characters
        inputStr = RemoveControlCharacters(inputStr);

        // Truncate if too long
        if (inputStr.Length > MaxLogLength)
        {
            inputStr = $"{inputStr.Substring(0, MaxLogLength)}... [truncated]";
        }

        return inputStr;
    }

    private static string RemoveControlCharacters(string input)
    {
        // Remove line breaks and control characters that could be used for log injection
        return ControlCharRegex().Replace(input, " ");
    }

    [GeneratedRegex(@"[\r\n\x00-\x1F\x7F]", RegexOptions.Compiled)]
    private static partial Regex ControlCharRegex();
}
