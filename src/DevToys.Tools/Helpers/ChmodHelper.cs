namespace DevToys.Tools.Helpers;

/// <summary>
/// Provides methods to build and parse Unix file permission modes (chmod).
/// </summary>
internal static class ChmodHelper
{
    internal const int ReadWeight = 4;
    internal const int WriteWeight = 2;
    internal const int ExecuteWeight = 1;

    /// <summary>
    /// Describes why a permission mode could not be parsed.
    /// </summary>
    internal enum ChmodParseError
    {
        None,
        Empty,
        InvalidLength,
        InvalidOctalDigit,
        InvalidFormat,
        InvalidSymbolicFormat,
        SpecialBitsNotSupported
    }

    /// <summary>
    /// Computes the octal digit (0-7) of a single permission triple.
    /// </summary>
    internal static int GetDigit(bool read, bool write, bool execute)
    {
        int digit = 0;
        if (read)
        {
            digit |= ReadWeight;
        }

        if (write)
        {
            digit |= WriteWeight;
        }

        if (execute)
        {
            digit |= ExecuteWeight;
        }

        return digit;
    }

    /// <summary>
    /// Gets whether the read permission is set in the given octal digit.
    /// </summary>
    internal static bool IsReadSet(int digit)
        => (digit & ReadWeight) == ReadWeight;

    /// <summary>
    /// Gets whether the write permission is set in the given octal digit.
    /// </summary>
    internal static bool IsWriteSet(int digit)
        => (digit & WriteWeight) == WriteWeight;

    /// <summary>
    /// Gets whether the execute permission is set in the given octal digit.
    /// </summary>
    internal static bool IsExecuteSet(int digit)
        => (digit & ExecuteWeight) == ExecuteWeight;

    /// <summary>
    /// Builds the three-digit octal mode of the owner, group and others permissions.
    /// </summary>
    internal static string ToOctal(int owner, int group, int other)
    {
        ValidateDigit(owner, nameof(owner));
        ValidateDigit(group, nameof(group));
        ValidateDigit(other, nameof(other));

        return $"{owner}{group}{other}";
    }

    /// <summary>
    /// Builds the symbolic representation of a single permission triple, such as <c>r-x</c>.
    /// </summary>
    internal static string ToSymbolic(int digit)
    {
        ValidateDigit(digit, nameof(digit));

        return string.Create(
            3,
            digit,
            static (span, value) =>
            {
                span[0] = (value & ReadWeight) == ReadWeight ? 'r' : '-';
                span[1] = (value & WriteWeight) == WriteWeight ? 'w' : '-';
                span[2] = (value & ExecuteWeight) == ExecuteWeight ? 'x' : '-';
            });
    }

    /// <summary>
    /// Builds the nine-character symbolic mode of the owner, group and others permissions,
    /// such as <c>rwxr-x--x</c>.
    /// </summary>
    internal static string ToSymbolic(int owner, int group, int other)
    {
        ValidateDigit(owner, nameof(owner));
        ValidateDigit(group, nameof(group));
        ValidateDigit(other, nameof(other));

        return string.Concat(ToSymbolic(owner), ToSymbolic(group), ToSymbolic(other));
    }

    /// <summary>
    /// Builds the <c>chmod</c> command of the owner, group and others permissions, such as <c>chmod 751</c>.
    /// </summary>
    internal static string ToCommand(int owner, int group, int other)
        => "chmod " + ToOctal(owner, group, other);

    /// <summary>
    /// Tries to parse an octal mode (such as <c>755</c> or <c>0755</c>) or a symbolic mode
    /// (such as <c>rwxr-xr-x</c>). An optional <c>chmod</c> prefix is ignored.
    /// </summary>
    internal static bool TryParse(
        string? input,
        out int owner,
        out int group,
        out int other,
        out ChmodParseError error)
    {
        owner = 0;
        group = 0;
        other = 0;
        error = ChmodParseError.None;

        if (string.IsNullOrWhiteSpace(input))
        {
            error = ChmodParseError.Empty;
            return false;
        }

        string text = input.Trim();

        if (text.StartsWith("chmod", StringComparison.OrdinalIgnoreCase)
            && (text.Length == 5 || char.IsWhiteSpace(text[5])))
        {
            text = text[5..].Trim();
            if (text.Length == 0)
            {
                error = ChmodParseError.Empty;
                return false;
            }
        }

        if (text.Length == 9)
        {
            if (!text.All(IsSymbolicCharacter))
            {
                error = ChmodParseError.InvalidFormat;
                return false;
            }

            return TryParseSymbolic(text, out owner, out group, out other, out error);
        }

        if (text.Length is 3 or 4)
        {
            if (!text.All(char.IsAsciiDigit))
            {
                error = text.All(IsSymbolicCharacter)
                    ? ChmodParseError.InvalidLength
                    : ChmodParseError.InvalidFormat;
                return false;
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] > '7')
                {
                    error = ChmodParseError.InvalidOctalDigit;
                    return false;
                }
            }

            if (text.Length == 4)
            {
                if (text[0] != '0')
                {
                    error = ChmodParseError.SpecialBitsNotSupported;
                    return false;
                }

                text = text[1..];
            }

            owner = text[0] - '0';
            group = text[1] - '0';
            other = text[2] - '0';
            return true;
        }

        error = ChmodParseError.InvalidLength;
        return false;
    }

    private static bool TryParseSymbolic(
        string text,
        out int owner,
        out int group,
        out int other,
        out ChmodParseError error)
    {
        owner = 0;
        group = 0;
        other = 0;
        error = ChmodParseError.None;

        int[] digits = new int[3];

        for (int role = 0; role < 3; role++)
        {
            char read = text[role * 3];
            char write = text[(role * 3) + 1];
            char execute = text[(role * 3) + 2];

            if ((read != 'r' && read != '-')
                || (write != 'w' && write != '-')
                || (execute != 'x' && execute != '-'))
            {
                error = ChmodParseError.InvalidSymbolicFormat;
                return false;
            }

            digits[role] = GetDigit(read == 'r', write == 'w', execute == 'x');
        }

        owner = digits[0];
        group = digits[1];
        other = digits[2];
        return true;
    }

    private static bool IsSymbolicCharacter(char character)
        => character is 'r' or 'w' or 'x' or '-';

    private static void ValidateDigit(int digit, string paramName)
    {
        if (digit is < 0 or > 7)
        {
            throw new ArgumentOutOfRangeException(paramName, digit, "The permission digit must be between 0 and 7.");
        }
    }
}
