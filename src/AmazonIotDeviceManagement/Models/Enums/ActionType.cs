using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Enum;

namespace AmazonIotDeviceManagement.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActionType>))]
public sealed class ActionType : OpenStringEnum<ActionType>
{
    private ActionType(string value) : base(value)
    {
    }

    public static readonly ActionType Publish = new("PUBLISH");

    public static readonly ActionType Subscribe = new("SUBSCRIBE");

    public static readonly ActionType Receive = new("RECEIVE");

    public static readonly ActionType Connect = new("CONNECT");

    public TResult Match<TResult>(Func<TResult> onPublish,
        Func<TResult> onSubscribe,
        Func<TResult> onReceive,
        Func<TResult> onConnect,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Publish => onPublish(),
            _ when this == Subscribe => onSubscribe(),
            _ when this == Receive => onReceive(),
            _ when this == Connect => onConnect(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublish,
        Action onSubscribe,
        Action onReceive,
        Action onConnect,
        Action<string> otherwise)
    {
        if (this == Publish) onPublish();
        else if (this == Subscribe) onSubscribe();
        else if (this == Receive) onReceive();
        else if (this == Connect) onConnect();
        else otherwise(Value);
    }
}
