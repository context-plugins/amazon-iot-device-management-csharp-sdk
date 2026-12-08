using System;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record RulesRequest
{
    /// <summary>
    /// Describes a rule.
    /// </summary>
    [JsonPropertyName("topicRulePayload")]
    public required TopicRulePayload TopicRulePayload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
