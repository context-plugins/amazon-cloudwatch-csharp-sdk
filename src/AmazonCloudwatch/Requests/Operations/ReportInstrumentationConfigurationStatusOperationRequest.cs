using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ReportInstrumentationConfigurationStatus operation.
/// </summary>
public sealed record ReportInstrumentationConfigurationStatusOperationRequest
{
    public ReportInstrumentationConfigurationStatusRequest? Body { get; init; }
}
