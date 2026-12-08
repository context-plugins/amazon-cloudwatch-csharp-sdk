using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetServiceLevelObjectiveBudgetReport operation.
/// </summary>
public sealed record BatchGetServiceLevelObjectiveBudgetReportRequest
{
    public BudgetReportRequest? Body { get; init; }
}
