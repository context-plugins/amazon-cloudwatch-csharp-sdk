using System;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Servers;

public class DefaultAmazonCloudWatchApplicationApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment switch
        {
            ServerEnvironment.Production => new UrlTemplate(
                Production.BaseUrl,
                path,
                [new ServerVariable("region", Production.Region)]),
            _ => throw new ArgumentOutOfRangeException(
                nameof(environment),
                environment,
                $"{nameof(ServerEnvironment)} holds no known value.")
        };

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://applicationinsights.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
