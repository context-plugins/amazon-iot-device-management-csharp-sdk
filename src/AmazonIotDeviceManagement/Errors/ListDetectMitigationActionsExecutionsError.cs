using System;
using System.Text.Json;
using System.Threading.Tasks;
using AmazonIotDeviceManagement.Core.ErrorResponse;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Errors;

public sealed class ListDetectMitigationActionsExecutionsError : ApiError
{
    private readonly Optional<JsonElement> _jsonElementValue;

    private ListDetectMitigationActionsExecutionsError(Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
    }

    private static ListDetectMitigationActionsExecutionsError AsJsonElement(JsonElement value) =>
        new(Optional<JsonElement>.Some(value), default);

    private static ListDetectMitigationActionsExecutionsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListDetectMitigationActionsExecutionsError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(ListDetectMitigationActionsExecutionsError)} holds no value.");
    }

    private static Task<ListDetectMitigationActionsExecutionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            480 or 481 or 482 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListDetectMitigationActionsExecutionsError> Response { get; } = new(Create);
}
