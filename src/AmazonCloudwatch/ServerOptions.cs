using AmazonCloudwatch.Servers;

namespace AmazonCloudwatch;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAmazonCloudWatchAlarmMuteRuleApiOptions DefaultAmazonCloudWatchAlarmMuteRuleApi { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public TertiaryOptions Tertiary { get; set; } = new();
    public QuaternaryOptions Quaternary { get; set; } = new();
    public DefaultAmazonCloudWatchApplicationApiOptions DefaultAmazonCloudWatchApplicationApi { get; set; } = new();
    public DefaultAmazonCloudWatchAppmonitorApiOptions DefaultAmazonCloudWatchAppmonitorApi { get; set; } = new();
    public DefaultAmazonCloudWatchMonitorsApiOptions DefaultAmazonCloudWatchMonitorsApi { get; set; } = new();
}
