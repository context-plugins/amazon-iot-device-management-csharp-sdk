using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TemplateType>))]
public sealed class TemplateType : OpenStringEnum<TemplateType>
{
    private TemplateType(string value) : base(value)
    {
    }

    public static readonly TemplateType FleetProvisioning = new("FLEET_PROVISIONING");

    public static readonly TemplateType Jitp = new("JITP");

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
