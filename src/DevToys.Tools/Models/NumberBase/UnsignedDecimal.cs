using DevToys.Tools.Tools.Converters.NumberBase;

namespace DevToys.Tools.Models.NumberBase;

internal sealed class UnsignedDecimal : UnsignedLongNumberBaseDefinition
{
    internal static readonly UnsignedDecimal Instance = new();

    private UnsignedDecimal()
        : base(
            displayName: NumberBaseConverter.Decimal,
            dictionary: "0123456789",
            isDictionaryCaseSensitive: false)
    {
    }
}
