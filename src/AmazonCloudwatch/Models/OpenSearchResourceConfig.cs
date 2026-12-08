using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record OpenSearchResourceConfig
{
    /// <summary>
    /// To have the vended dashboard data encrypted with KMS instead of the CloudWatch Logs default encryption method, specify the ARN of the KMS key that you want to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// Specify the ARN of an IAM role that CloudWatch Logs will use to create the integration. This role must have the permissions necessary to access the OpenSearch Service collection to be able to create the dashboards. For more information about the permissions needed, see Permissions that the integration needs in the CloudWatch Logs User Guide.
    /// </summary>
    [JsonPropertyName("dataSourceRoleArn")]
    public required string DataSourceRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify the ARNs of IAM roles and IAM users who you want to grant permission to for viewing the dashboards. In addition to specifying these users here, you must also grant them the CloudWatchOpenSearchDashboardAccess IAM policy. For more information, see IAM policies for users.
    /// </summary>
    [JsonPropertyName("dashboardViewerPrincipals")]
    public required IReadOnlyList<string> DashboardViewerPrincipals
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If you want to use an existing OpenSearch Service application for your integration with OpenSearch Service, specify it here. If you omit this, a new application will be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationArn")]
    public string? ApplicationArn { get; init; }

    /// <summary>
    /// Specify how many days that you want the data derived by OpenSearch Service to be retained in the index that the dashboard refers to. This also sets the maximum time period that you can choose when viewing data in the dashboard. Choosing a longer time frame will incur additional costs.
    /// </summary>
    [JsonPropertyName("retentionDays")]
    public required int RetentionDays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OpenSearchResourceConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && DataSourceRoleArn.ValueEquals(other.DataSourceRoleArn)
            && DashboardViewerPrincipals.ValueEquals(other.DashboardViewerPrincipals)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && RetentionDays.ValueEquals(other.RetentionDays)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(DataSourceRoleArn);
        hash.AddValue(DashboardViewerPrincipals);
        hash.AddValue(ApplicationArn);
        hash.AddValue(RetentionDays);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
