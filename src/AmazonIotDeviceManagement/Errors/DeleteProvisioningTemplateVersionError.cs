using System;
using System.Text.Json;
using System.Threading.Tasks;
using AmazonIotDeviceManagement.Core.ErrorResponse;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Errors;

public sealed class DeleteProvisioningTemplateVersionError : ApiError
{
    private readonly Optional<JsonElement> _jsonElementValue;

    private DeleteProvisioningTemplateVersionError(Optional<JsonElement> jsonElementValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _jsonElementValue = jsonElementValue;
    }

    private static DeleteProvisioningTemplateVersionError AsJsonElement(JsonElement value) =>
        new(Optional<JsonElement>.Some(value), default);

    private static DeleteProvisioningTemplateVersionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<JsonElement, TResult> onJsonElement, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(DeleteProvisioningTemplateVersionError)} holds no value.")
        };

    public void Match(Action<JsonElement> onJsonElement, Action<RawError> otherwise)
    {
        if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteProvisioningTemplateVersionError)} holds no value.");
    }

    private static Task<DeleteProvisioningTemplateVersionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            480 or 481 or 482 or 483 or 484 or 485 or 486 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteProvisioningTemplateVersionError> Response { get; } = new(Create);
}
