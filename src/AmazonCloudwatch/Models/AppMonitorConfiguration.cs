using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AppMonitorConfiguration
{
    /// <summary>
    /// The ID of the Amazon Cognito identity pool that is used to authorize the sending of data to RUM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityPoolId")]
    public string? IdentityPoolId { get; init; }

    /// <summary>
    /// A list of URLs in your website or application to exclude from RUM data collection. You can't include both ExcludedPages and IncludedPages in the same operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedPages")]
    public IReadOnlyList<string>? ExcludedPages { get; init; }

    /// <summary>
    /// If this app monitor is to collect data from only certain pages in your application, this structure lists those pages. You can't include both ExcludedPages and IncludedPages in the same operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludedPages")]
    public IReadOnlyList<string>? IncludedPages { get; init; }

    /// <summary>
    /// A list of pages in your application that are to be displayed with a "favorite" icon in the CloudWatch RUM console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FavoritePages")]
    public IReadOnlyList<string>? FavoritePages { get; init; }

    /// <summary>
    /// Specifies the portion of user sessions to use for RUM data collection. Choosing a higher portion gives you more data but also incurs more costs. The range for this value is 0 to 1 inclusive. Setting this to 1 means that 100% of user sessions are sampled, and setting it to 0.1 means that 10% of user sessions are sampled. If you omit this parameter, the default of 0.1 is used, and 10% of sessions will be sampled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionSampleRate")]
    public double? SessionSampleRate { get; init; }

    /// <summary>
    /// The ARN of the guest IAM role that is attached to the Amazon Cognito identity pool that is used to authorize the sending of data to RUM. It is possible that an app monitor does not have a value for GuestRoleArn. For example, this can happen when you use the console to create an app monitor and you allow CloudWatch RUM to create a new identity pool for Authorization. In this case, GuestRoleArn is not present in the GetAppMonitor response because it is not stored by the service. If this issue affects you, you can take one of the following steps: Use the Cloud Development Kit (CDK) to create an i
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GuestRoleArn")]
    public string? GuestRoleArn { get; init; }

    /// <summary>
    /// If you set this to true, the RUM web client sets two cookies, a session cookie and a user cookie. The cookies allow the RUM web client to collect data relating to the number of users an application has and the behavior of the application across a sequence of events. Cookies are stored in the top-level domain of the current page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowCookies")]
    public bool? AllowCookies { get; init; }

    /// <summary>
    /// An array that lists the types of telemetry data that this app monitor is to collect. errors indicates that RUM collects data about unhandled JavaScript errors raised by your application. performance indicates that RUM collects performance data about how your application and its resources are loaded and rendered. This includes Core Web Vitals. http indicates that RUM collects data about HTTP errors thrown by your application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Telemetries")]
    public IReadOnlyList<string>? Telemetries { get; init; }

    /// <summary>
    /// If you set this to true, RUM enables X-Ray tracing for the user sessions that RUM samples. RUM adds an X-Ray trace header to allowed HTTP requests. It also records an X-Ray segment for allowed HTTP requests. You can see traces and segments from these user sessions in the X-Ray console and the CloudWatch ServiceLens console. For more information, see What is X-Ray?
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableXRay")]
    public bool? EnableXRay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppMonitorConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityPoolId.ValueEquals(other.IdentityPoolId)
            && ExcludedPages.ValueEquals(other.ExcludedPages)
            && IncludedPages.ValueEquals(other.IncludedPages)
            && FavoritePages.ValueEquals(other.FavoritePages)
            && SessionSampleRate.ValueEquals(other.SessionSampleRate)
            && GuestRoleArn.ValueEquals(other.GuestRoleArn)
            && AllowCookies.ValueEquals(other.AllowCookies)
            && Telemetries.ValueEquals(other.Telemetries)
            && EnableXRay.ValueEquals(other.EnableXRay)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityPoolId);
        hash.AddValue(ExcludedPages);
        hash.AddValue(IncludedPages);
        hash.AddValue(FavoritePages);
        hash.AddValue(SessionSampleRate);
        hash.AddValue(GuestRoleArn);
        hash.AddValue(AllowCookies);
        hash.AddValue(Telemetries);
        hash.AddValue(EnableXRay);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
