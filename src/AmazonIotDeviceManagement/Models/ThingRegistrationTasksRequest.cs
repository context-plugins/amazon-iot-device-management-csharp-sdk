using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AmazonIotDeviceManagement.Core.Models;

namespace AmazonIotDeviceManagement.Models;

public record ThingRegistrationTasksRequest
{
    /// <summary>
    /// The provisioning template.
    /// </summary>
    [JsonPropertyName("templateBody")]
    [StringLength(10240, MinimumLength = 0)]
    [RegularExpression("[\\s\\S]*")]
    public required string TemplateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The S3 bucket that contains the input file.
    /// </summary>
    [JsonPropertyName("inputFileBucket")]
    [StringLength(256, MinimumLength = 3)]
    [RegularExpression("[a-zA-Z0-9._-]+")]
    public required string InputFileBucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of input file within the S3 bucket. This file contains a newline delimited JSON file. Each line contains the parameter values to provision one device (thing).
    /// </summary>
    [JsonPropertyName("inputFileKey")]
    [StringLength(1024, MinimumLength = 1)]
    [RegularExpression("[a-zA-Z0-9!_.*'()-\\/]+")]
    public required string InputFileKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM role ARN that grants permission the input file.
    /// </summary>
    [JsonPropertyName("roleArn")]
    [StringLength(2048, MinimumLength = 20)]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
