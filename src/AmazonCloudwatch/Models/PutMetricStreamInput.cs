using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record PutMetricStreamInput
{
    /// <summary>
    /// If you are creating a new metric stream, this is the name for the new stream. The name must be different than the names of other metric streams in this account and Region. If you are updating a metric stream, specify the name of that stream here. Valid characters are A-Z, a-z, 0-9, "-" and "_".
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If you specify this parameter, the stream sends only the metrics from the metric namespaces that you specify here. You cannot include IncludeFilters and ExcludeFilters in the same operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeFilters")]
    public IReadOnlyList<MetricStreamFilter>? IncludeFilters { get; init; }

    /// <summary>
    /// If you specify this parameter, the stream sends metrics from all metric namespaces except for the namespaces that you specify here. You cannot include ExcludeFilters and IncludeFilters in the same operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeFilters")]
    public IReadOnlyList<MetricStreamFilter>? ExcludeFilters { get; init; }

    /// <summary>
    /// The ARN of the Amazon Kinesis Data Firehose delivery stream to use for this metric stream. This Amazon Kinesis Data Firehose delivery stream must already exist and must be in the same account as the metric stream.
    /// </summary>
    [JsonPropertyName("FirehoseArn")]
    public required string FirehoseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of an IAM role that this metric stream will use to access Amazon Kinesis Data Firehose resources. This IAM role must already exist and must be in the same account as the metric stream. This IAM role must include the following permissions: firehose:PutRecord firehose:PutRecordBatch
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The output format for the stream. Valid values are json, opentelemetry1.0, and opentelemetry0.7. For more information about metric stream output formats, see Metric streams output formats.
    /// </summary>
    [JsonPropertyName("OutputFormat")]
    public required OutputFormatAmazonCloudWatchMetricStreamApi OutputFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key-value pairs to associate with the metric stream. You can associate as many as 50 tags with a metric stream. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. You can use this parameter only when you are creating a new metric stream. If you are using this operation to update an existing metric stream, any tags you specify in this parameter are ignored. To change the tags of an existing metric stream, use TagResource or UntagResource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// By default, a metric stream always sends the MAX, MIN, SUM, and SAMPLECOUNT statistics for each metric that is streamed. You can use this parameter to have the metric stream also send additional statistics in the stream. This array can have up to 100 members. For each entry in this array, you specify one or more metrics and the list of additional statistics to stream for those metrics. The additional statistics that you can stream depend on the stream's OutputFormat. If the OutputFormat is json, you can stream any additional statistic that is supported by CloudWatch, listed in CloudWatch stati
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatisticsConfigurations")]
    public IReadOnlyList<MetricStreamStatisticsConfiguration>? StatisticsConfigurations { get; init; }

    /// <summary>
    /// If you are creating a metric stream in a monitoring account, specify true to include metrics from source accounts in the metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeLinkedAccountsMetrics")]
    public bool? IncludeLinkedAccountsMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutMetricStreamInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && IncludeFilters.ValueEquals(other.IncludeFilters)
            && ExcludeFilters.ValueEquals(other.ExcludeFilters)
            && FirehoseArn.ValueEquals(other.FirehoseArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && OutputFormat.ValueEquals(other.OutputFormat)
            && Tags.ValueEquals(other.Tags)
            && StatisticsConfigurations.ValueEquals(other.StatisticsConfigurations)
            && IncludeLinkedAccountsMetrics.ValueEquals(other.IncludeLinkedAccountsMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(IncludeFilters);
        hash.AddValue(ExcludeFilters);
        hash.AddValue(FirehoseArn);
        hash.AddValue(RoleArn);
        hash.AddValue(OutputFormat);
        hash.AddValue(Tags);
        hash.AddValue(StatisticsConfigurations);
        hash.AddValue(IncludeLinkedAccountsMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
