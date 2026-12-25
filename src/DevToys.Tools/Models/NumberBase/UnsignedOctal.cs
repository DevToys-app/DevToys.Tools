using DevToys.Tools.Tools.Converters.NumberBase;

namespace DevToys.Tools.Models.NumberBase;

internal sealed class UnsignedOctal : UnsignedLongNumberBaseDefinition
{
    internal static readonly UnsignedOctal Instance = new();

    private UnsignedOctal()
        : base(
            displayName: NumberBaseConverter.Octal,
            dictionary: "01234567",
            isDictionaryCaseSensitive: false)
    {
    }
}
