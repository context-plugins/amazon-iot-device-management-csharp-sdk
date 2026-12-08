using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

/// <summary>
/// The type of the noncompliant resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeNonCompliantResource>))]
public sealed class ResourceTypeNonCompliantResource : OpenStringEnum<ResourceTypeNonCompliantResource>
{
    private ResourceTypeNonCompliantResource(string value) : base(value)
    {
    }

    public static readonly ResourceTypeNonCompliantResource DeviceCertificate = new("DEVICE_CERTIFICATE");

    public static readonly ResourceTypeNonCompliantResource CaCertificate = new("CA_CERTIFICATE");

    public static readonly ResourceTypeNonCompliantResource IotPolicy = new("IOT_POLICY");

    public static readonly ResourceTypeNonCompliantResource CognitoIdentityPool = new("COGNITO_IDENTITY_POOL");

    public static readonly ResourceTypeNonCompliantResource ClientId = new("CLIENT_ID");

    public static readonly ResourceTypeNonCompliantResource AccountSettings = new("ACCOUNT_SETTINGS");

    public static readonly ResourceTypeNonCompliantResource RoleAlias = new("ROLE_ALIAS");

    public static readonly ResourceTypeNonCompliantResource IamRole = new("IAM_ROLE");

    public static readonly ResourceTypeNonCompliantResource IssuerCertificate = new("ISSUER_CERTIFICATE");

    public TResult Match<TResult>(Func<TResult> onDeviceCertificate,
        Func<TResult> onCaCertificate,
        Func<TResult> onIotPolicy,
        Func<TResult> onCognitoIdentityPool,
        Func<TResult> onClientId,
        Func<TResult> onAccountSettings,
        Func<TResult> onRoleAlias,
        Func<TResult> onIamRole,
        Func<TResult> onIssuerCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeviceCertificate => onDeviceCertificate(),
            _ when this == CaCertificate => onCaCertificate(),
            _ when this == IotPolicy => onIotPolicy(),
            _ when this == CognitoIdentityPool => onCognitoIdentityPool(),
            _ when this == ClientId => onClientId(),
            _ when this == AccountSettings => onAccountSettings(),
            _ when this == RoleAlias => onRoleAlias(),
            _ when this == IamRole => onIamRole(),
            _ when this == IssuerCertificate => onIssuerCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeviceCertificate,
        Action onCaCertificate,
        Action onIotPolicy,
        Action onCognitoIdentityPool,
        Action onClientId,
        Action onAccountSettings,
        Action onRoleAlias,
        Action onIamRole,
        Action onIssuerCertificate,
        Action<string> otherwise)
    {
        if (this == DeviceCertificate) onDeviceCertificate();
        else if (this == CaCertificate) onCaCertificate();
        else if (this == IotPolicy) onIotPolicy();
        else if (this == CognitoIdentityPool) onCognitoIdentityPool();
        else if (this == ClientId) onClientId();
        else if (this == AccountSettings) onAccountSettings();
        else if (this == RoleAlias) onRoleAlias();
        else if (this == IamRole) onIamRole();
        else if (this == IssuerCertificate) onIssuerCertificate();
        else otherwise(Value);
    }
}
