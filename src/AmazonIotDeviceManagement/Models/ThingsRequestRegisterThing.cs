using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ThingsRequestRegisterThing
{
    /// <summary>
    /// The provisioning template. See &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/provision-w-cert.html"&gt;Provisioning Devices That Have Device Certificates&lt;/a&gt; for more information.
    /// </summary>
    [JsonPropertyName("templateBody")]
    [StringLength(10240, MinimumLength = 0)]
    [RegularExpression("[\\s\\S]*")]
    public required string TemplateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parameters for provisioning a thing. See &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/provision-template.html"&gt;Provisioning Templates&lt;/a&gt; for more information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, string>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ThingsRequestRegisterThing? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateBody.ValueEquals(other.TemplateBody)
            && Parameters.ValueEquals(other.Parameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateBody);
        hash.AddValue(Parameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
