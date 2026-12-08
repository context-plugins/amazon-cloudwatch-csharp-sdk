using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListServiceLevelObjectives operation.
/// </summary>
public sealed record ListServiceLevelObjectivesRequest
{
    /// <summary>
    /// The name of the operation that this SLO is associated with.
    /// </summary>
    public string? OperationName { get; init; }

    /// <summary>
    /// The maximum number of results to return in one operation. If you omit this parameter, the default of 50 is used.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Include this value, if it was returned by the previous operation, to get the next set of service level objectives.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// If you are using this operation in a monitoring account, specify true to include SLO from source accounts in the returned data. When you are monitoring an account, you can use Amazon Web Services account ID in KeyAttribute filter for service source account and SloOwnerawsaccountID for SLO source account with IncludeLinkedAccounts to filter the returned data to only a single source account.
    /// </summary>
    public bool? IncludeLinkedAccounts { get; init; }

    /// <summary>
    /// SLO's Amazon Web Services account ID.
    /// </summary>
    public string? SloOwnerAwsAccountId { get; init; }

    public SlosRequest? Body { get; init; }
}
