using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListAuditFindings operation.
/// </summary>
public sealed record ListAuditFindingsRequest
{
    /// <summary>
    /// The start of the time period to retrieve audit findings for. When used in a raw HTTP Query API, it is formatted as epoch time in seconds. For example, 1698778057
    /// </summary>
    public required string StartTime { get; init; }

    /// <summary>
    /// The end of the time period to retrieve audit findings for. When used in a raw HTTP Query API, it is formatted as epoch time in seconds. For example, 1698778057
    /// </summary>
    public required string EndTime { get; init; }

    public AuditFindingsRequest? Body { get; init; }
}
