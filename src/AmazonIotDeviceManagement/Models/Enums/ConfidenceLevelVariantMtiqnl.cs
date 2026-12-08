using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The sensitivity of anomalous behavior evaluation. Can be &lt;code&gt;Low&lt;/code&gt;, &lt;code&gt;Medium&lt;/code&gt;, or &lt;code&gt;High&lt;/code&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConfidenceLevelVariantMtiqnl>))]
public sealed class ConfidenceLevelVariantMtiqnl : OpenStringEnum<ConfidenceLevelVariantMtiqnl>
{
    private ConfidenceLevelVariantMtiqnl(string value) : base(value)
    {
    }

    public static readonly ConfidenceLevelVariantMtiqnl Low = new("LOW");

    public static readonly ConfidenceLevelVariantMtiqnl Medium = new("MEDIUM");

    public static readonly ConfidenceLevelVariantMtiqnl High = new("HIGH");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
