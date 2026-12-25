using DevToys.Tools.Tools.Converters.NumberBase;

namespace DevToys.Tools.Models.NumberBase;

internal sealed class UnsignedBinary : UnsignedLongNumberBaseDefinition
{
    internal static readonly UnsignedBinary Instance = new();

    private UnsignedBinary()
        : base(
            displayName: NumberBaseConverter.Binary,
            dictionary: "01",
            isDictionaryCaseSensitive: false)
    {
    }
}
