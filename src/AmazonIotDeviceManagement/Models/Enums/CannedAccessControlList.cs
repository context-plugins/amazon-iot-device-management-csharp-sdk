using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CannedAccessControlList>))]
public sealed class CannedAccessControlList : OpenStringEnum<CannedAccessControlList>
{
    private CannedAccessControlList(string value) : base(value)
    {
    }

    public static readonly CannedAccessControlList Private = new("private");

    public static readonly CannedAccessControlList PublicRead = new("public-read");

    public static readonly CannedAccessControlList PublicReadWrite = new("public-read-write");

    public static readonly CannedAccessControlList AwsExecRead = new("aws-exec-read");

    public static readonly CannedAccessControlList AuthenticatedRead = new("authenticated-read");

    public static readonly CannedAccessControlList BucketOwnerRead = new("bucket-owner-read");

    public static readonly CannedAccessControlList BucketOwnerFullControl = new("bucket-owner-full-control");

    public static readonly CannedAccessControlList LogDeliveryWrite = new("log-delivery-write");

    public TResult Match<TResult>(Func<TResult> onPrivate,
        Func<TResult> onPublicRead,
        Func<TResult> onPublicReadWrite,
        Func<TResult> onAwsExecRead,
        Func<TResult> onAuthenticatedRead,
        Func<TResult> onBucketOwnerRead,
        Func<TResult> onBucketOwnerFullControl,
        Func<TResult> onLogDeliveryWrite,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Private => onPrivate(),
            _ when this == PublicRead => onPublicRead(),
            _ when this == PublicReadWrite => onPublicReadWrite(),
            _ when this == AwsExecRead => onAwsExecRead(),
            _ when this == AuthenticatedRead => onAuthenticatedRead(),
            _ when this == BucketOwnerRead => onBucketOwnerRead(),
            _ when this == BucketOwnerFullControl => onBucketOwnerFullControl(),
            _ when this == LogDeliveryWrite => onLogDeliveryWrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivate,
        Action onPublicRead,
        Action onPublicReadWrite,
        Action onAwsExecRead,
        Action onAuthenticatedRead,
        Action onBucketOwnerRead,
        Action onBucketOwnerFullControl,
        Action onLogDeliveryWrite,
        Action<string> otherwise)
    {
        if (this == Private) onPrivate();
        else if (this == PublicRead) onPublicRead();
        else if (this == PublicReadWrite) onPublicReadWrite();
        else if (this == AwsExecRead) onAwsExecRead();
        else if (this == AuthenticatedRead) onAuthenticatedRead();
        else if (this == BucketOwnerRead) onBucketOwnerRead();
        else if (this == BucketOwnerFullControl) onBucketOwnerFullControl();
        else if (this == LogDeliveryWrite) onLogDeliveryWrite();
        else otherwise(Value);
    }
}
