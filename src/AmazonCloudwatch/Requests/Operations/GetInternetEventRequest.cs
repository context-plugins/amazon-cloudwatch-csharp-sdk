namespace AmazonCloudwatch.Requests.Operations;

/// <summary>
/// The inputs of the GetInternetEvent operation.
/// </summary>
public sealed record GetInternetEventRequest
{
    /// <summary>
    /// The EventId of the internet event to return information for.
    /// </summary>
    public required string EventId { get; init; }
}
