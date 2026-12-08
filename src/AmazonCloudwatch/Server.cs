using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Servers;

namespace AmazonCloudwatch;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonCloudWatchAlarmMuteRuleApi(string path) =>
        _options.DefaultAmazonCloudWatchAlarmMuteRuleApi.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
    internal UrlTemplate Tertiary(string path) => _options.Tertiary.Resolve(_environment, path);
    internal UrlTemplate Quaternary(string path) => _options.Quaternary.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonCloudWatchApplicationApi(string path) =>
        _options.DefaultAmazonCloudWatchApplicationApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonCloudWatchAppmonitorApi(string path) =>
        _options.DefaultAmazonCloudWatchAppmonitorApi.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonCloudWatchMonitorsApi(string path) =>
        _options.DefaultAmazonCloudWatchMonitorsApi.Resolve(_environment, path);
}
