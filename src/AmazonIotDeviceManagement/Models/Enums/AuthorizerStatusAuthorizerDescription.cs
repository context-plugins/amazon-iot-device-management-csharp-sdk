using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The status of the authorizer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthorizerStatusAuthorizerDescription>))]
public sealed class AuthorizerStatusAuthorizerDescription : OpenStringEnum<AuthorizerStatusAuthorizerDescription>
{
    private AuthorizerStatusAuthorizerDescription(string value) : base(value)
    {
    }

    public static readonly AuthorizerStatusAuthorizerDescription Active = new("ACTIVE");

    public static readonly AuthorizerStatusAuthorizerDescription Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
