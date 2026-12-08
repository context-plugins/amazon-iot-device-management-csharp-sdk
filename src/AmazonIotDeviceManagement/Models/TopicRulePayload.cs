using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Extensions;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

/// <summary>
/// Describes a rule.
/// </summary>
public record TopicRulePayload
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sql")]
    public string? Sql { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    [MinLength(0)]
    [MaxLength(10)]
    public IReadOnlyList<ActionModel>? Actions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleDisabled")]
    public bool? RuleDisabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotSqlVersion")]
    public string? AwsIotSqlVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorAction")]
    public ErrorAction? ErrorAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TopicRulePayload? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sql.ValueEquals(other.Sql)
            && Description.ValueEquals(other.Description)
            && Actions.ValueEquals(other.Actions)
            && RuleDisabled.ValueEquals(other.RuleDisabled)
            && AwsIotSqlVersion.ValueEquals(other.AwsIotSqlVersion)
            && ErrorAction.ValueEquals(other.ErrorAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sql);
        hash.AddValue(Description);
        hash.AddValue(Actions);
        hash.AddValue(RuleDisabled);
        hash.AddValue(AwsIotSqlVersion);
        hash.AddValue(ErrorAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
