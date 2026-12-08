namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the ListGroupingAttributeDefinitions operation.
/// </summary>
public sealed record ListGroupingAttributeDefinitionsRequest
{
    /// <summary>
    /// Include this value, if it was returned by the previous operation, to get the next set of grouping attribute definitions.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID to retrieve grouping attribute definitions for. Use this when accessing grouping configurations from a different account in cross-account monitoring scenarios.
    /// </summary>
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// If you are using this operation in a monitoring account, specify true to include grouping attributes from source accounts in the returned data.
    /// </summary>
    public bool? IncludeLinkedAccounts { get; init; }
}
