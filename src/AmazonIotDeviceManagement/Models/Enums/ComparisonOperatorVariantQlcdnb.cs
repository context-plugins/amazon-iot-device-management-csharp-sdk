using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// &lt;p&gt;The operator that relates the thing measured (&lt;code&gt;metric&lt;/code&gt;) to the criteria (containing a &lt;code&gt;value&lt;/code&gt; or &lt;code&gt;statisticalThreshold&lt;/code&gt;). Valid operators include:&lt;/p&gt; &lt;ul&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;string-list&lt;/code&gt;: &lt;code&gt;in-set&lt;/code&gt; and &lt;code&gt;not-in-set&lt;/code&gt; &lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;number-list&lt;/code&gt;: &lt;code&gt;in-set&lt;/code&gt; and &lt;code&gt;not-in-set&lt;/code&gt; &lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;ip-address-list&lt;/code&gt;: &lt;code&gt;in-cidr-set&lt;/code&gt; and &lt;code&gt;not-in-cidr-set&lt;/code&gt; &lt;/p&gt; &lt;/li&gt; &lt;li&gt; &lt;p&gt; &lt;code&gt;number&lt;/code&gt;: &lt;code&gt;less-than&lt;/code&gt;, &lt;code&gt;less-than-equals&lt;/code&gt;, &lt;code&gt;greater-than&lt;/code&gt;, and &lt;code&gt;greater-than-equals&lt;/code&gt; &lt;/p&gt; &lt;/li&gt; &lt;/ul&gt;
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonOperatorVariantQlcdnb>))]
public sealed class ComparisonOperatorVariantQlcdnb : OpenStringEnum<ComparisonOperatorVariantQlcdnb>
{
    private ComparisonOperatorVariantQlcdnb(string value) : base(value)
    {
    }

    public static readonly ComparisonOperatorVariantQlcdnb LessThan = new("less-than");

    public static readonly ComparisonOperatorVariantQlcdnb LessThanEquals = new("less-than-equals");

    public static readonly ComparisonOperatorVariantQlcdnb GreaterThan = new("greater-than");

    public static readonly ComparisonOperatorVariantQlcdnb GreaterThanEquals = new("greater-than-equals");

    public static readonly ComparisonOperatorVariantQlcdnb InCidrSet = new("in-cidr-set");

    public static readonly ComparisonOperatorVariantQlcdnb NotInCidrSet = new("not-in-cidr-set");

    public static readonly ComparisonOperatorVariantQlcdnb InPortSet = new("in-port-set");

    public static readonly ComparisonOperatorVariantQlcdnb NotInPortSet = new("not-in-port-set");

    public static readonly ComparisonOperatorVariantQlcdnb InSet = new("in-set");

    public static readonly ComparisonOperatorVariantQlcdnb NotInSet = new("not-in-set");

    public TResult Match<TResult>(Func<TResult> onLessThan,
        Func<TResult> onLessThanEquals,
        Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanEquals,
        Func<TResult> onInCidrSet,
        Func<TResult> onNotInCidrSet,
        Func<TResult> onInPortSet,
        Func<TResult> onNotInPortSet,
        Func<TResult> onInSet,
        Func<TResult> onNotInSet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanEquals => onLessThanEquals(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanEquals => onGreaterThanEquals(),
            _ when this == InCidrSet => onInCidrSet(),
            _ when this == NotInCidrSet => onNotInCidrSet(),
            _ when this == InPortSet => onInPortSet(),
            _ when this == NotInPortSet => onNotInPortSet(),
            _ when this == InSet => onInSet(),
            _ when this == NotInSet => onNotInSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onLessThan,
        Action onLessThanEquals,
        Action onGreaterThan,
        Action onGreaterThanEquals,
        Action onInCidrSet,
        Action onNotInCidrSet,
        Action onInPortSet,
        Action onNotInPortSet,
        Action onInSet,
        Action onNotInSet,
        Action<string> otherwise)
    {
        if (this == LessThan) onLessThan();
        else if (this == LessThanEquals) onLessThanEquals();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanEquals) onGreaterThanEquals();
        else if (this == InCidrSet) onInCidrSet();
        else if (this == NotInCidrSet) onNotInCidrSet();
        else if (this == InPortSet) onInPortSet();
        else if (this == NotInPortSet) onNotInPortSet();
        else if (this == InSet) onInSet();
        else if (this == NotInSet) onNotInSet();
        else otherwise(Value);
    }
}
