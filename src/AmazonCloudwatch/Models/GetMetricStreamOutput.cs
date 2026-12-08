using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record GetMetricStreamOutput
{
    /// <summary>
    /// The ARN of the metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// If this array of metric namespaces is present, then these namespaces are the only metric namespaces that are streamed by this metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeFilters")]
    public IReadOnlyList<MetricStreamFilter>? IncludeFilters { get; init; }

    /// <summary>
    /// If this array of metric namespaces is present, then these namespaces are the only metric namespaces that are not streamed by this metric stream. In this case, all other metric namespaces in the account are streamed by this metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeFilters")]
    public IReadOnlyList<MetricStreamFilter>? ExcludeFilters { get; init; }

    /// <summary>
    /// The ARN of the Amazon Kinesis Data Firehose delivery stream that is used by this metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirehoseArn")]
    public string? FirehoseArn { get; init; }

    /// <summary>
    /// The ARN of the IAM role that is used by this metric stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The state of the metric stream. The possible values are running and stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The date that the metric stream was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date of the most recent update to the metric stream's configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateDate")]
    public DateTimeOffset? LastUpdateDate { get; init; }

    /// <summary>
    /// The output format for the stream. Valid values are json, opentelemetry1.0, and opentelemetry0.7. For more information about metric stream output formats, see Metric streams output formats.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputFormat")]
    public OutputFormatAmazonCloudWatchMetricStreamApi? OutputFormat { get; init; }

    /// <summary>
    /// Each entry in this array displays information about one or more metrics that include additional statistics in the metric stream. For more information about the additional statistics, see CloudWatch statistics definitions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatisticsConfigurations")]
    public IReadOnlyList<MetricStreamStatisticsConfiguration>? StatisticsConfigurations { get; init; }

    /// <summary>
    /// If this is true and this metric stream is in a monitoring account, then the stream includes metrics from source accounts that the monitoring account is linked to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeLinkedAccountsMetrics")]
    public bool? IncludeLinkedAccountsMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMetricStreamOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && IncludeFilters.ValueEquals(other.IncludeFilters)
            && ExcludeFilters.ValueEquals(other.ExcludeFilters)
            && FirehoseArn.ValueEquals(other.FirehoseArn)
            && RoleArn.ValueEquals(other.RoleArn)
            && State.ValueEquals(other.State)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastUpdateDate.ValueEquals(other.LastUpdateDate)
            && OutputFormat.ValueEquals(other.OutputFormat)
            && StatisticsConfigurations.ValueEquals(other.StatisticsConfigurations)
            && IncludeLinkedAccountsMetrics.ValueEquals(other.IncludeLinkedAccountsMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(IncludeFilters);
        hash.AddValue(ExcludeFilters);
        hash.AddValue(FirehoseArn);
        hash.AddValue(RoleArn);
        hash.AddValue(State);
        hash.AddValue(CreationDate);
        hash.AddValue(LastUpdateDate);
        hash.AddValue(OutputFormat);
        hash.AddValue(StatisticsConfigurations);
        hash.AddValue(IncludeLinkedAccountsMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
