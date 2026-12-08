using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type you define in a provisioning template. You can create a template with only one type. You can't change the template type after its creation. The default value is &lt;code&gt;FLEET_PROVISIONING&lt;/code&gt;. For more information about provisioning template, see: &lt;a href="https://docs.aws.amazon.com/iot/latest/developerguide/provision-template.html"&gt;Provisioning template&lt;/a&gt;.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateTypeVariantNshkjs>))]
public sealed class TemplateTypeVariantNshkjs : OpenStringEnum<TemplateTypeVariantNshkjs>
{
    private TemplateTypeVariantNshkjs(string value) : base(value)
    {
    }

    public static readonly TemplateTypeVariantNshkjs FleetProvisioning = new("FLEET_PROVISIONING");

    public static readonly TemplateTypeVariantNshkjs Jitp = new("JITP");

    public TResult Match<TResult>(Func<TResult> onFleetProvisioning,
        Func<TResult> onJitp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FleetProvisioning => onFleetProvisioning(),
            _ when this == Jitp => onJitp(),
            _ => otherwise(Value)
        };

    public void Match(Action onFleetProvisioning, Action onJitp, Action<string> otherwise)
    {
        if (this == FleetProvisioning) onFleetProvisioning();
        else if (this == Jitp) onJitp();
        else otherwise(Value);
    }
}
