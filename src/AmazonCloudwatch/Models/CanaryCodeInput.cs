using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CanaryCodeInput
{
    /// <summary>
    /// If your canary script is located in Amazon S3, specify the bucket name here. Do not include s3:// as the start of the bucket name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Bucket")]
    public string? S3Bucket { get; init; }

    /// <summary>
    /// The Amazon S3 key of your script. For more information, see Working with Amazon S3 Objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Key")]
    public string? S3Key { get; init; }

    /// <summary>
    /// The Amazon S3 version ID of your script.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Version")]
    public string? S3Version { get; init; }

    /// <summary>
    /// If you input your canary script directly into the canary instead of referring to an Amazon S3 location, the value of this parameter is the base64-encoded contents of the .zip file that contains the script. It must be smaller than 225 Kb. For large canary scripts, we recommend that you use an Amazon S3 location instead of inputting it directly with this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZipFile")]
    public string? ZipFile { get; init; }

    /// <summary>
    /// The entry point to use for the source code when running the canary. For canaries that use the syn-python-selenium-1.0 runtime or a syn-nodejs.puppeteer runtime earlier than syn-nodejs.puppeteer-3.4, the handler must be specified as fileName.handler. For syn-python-selenium-1.1, syn-nodejs.puppeteer-3.4, and later runtimes, the handler can be specified as fileName.functionName , or you can specify a folder where canary scripts reside as folder/fileName.functionName . This field is required when you don't specify BlueprintTypes and is not allowed when you specify BlueprintTypes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Handler")]
    public string? Handler { get; init; }

    /// <summary>
    /// BlueprintTypes is a list of templates that enable simplified canary creation. You can create canaries for common monitoring scenarios by providing only a JSON configuration file instead of writing custom scripts. The only supported value is multi-checks. Multi-checks monitors HTTP/DNS/SSL/TCP endpoints with built-in authentication schemes (Basic, API Key, OAuth, SigV4) and assertion capabilities. When you specify BlueprintTypes, the Handler field cannot be specified since the blueprint provides a pre-defined entry point. BlueprintTypes is supported only on canaries for syn-nodejs-3.0 runtime o
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlueprintTypes")]
    public IReadOnlyList<string>? BlueprintTypes { get; init; }

    /// <summary>
    /// A list of dependencies that should be used for running this canary. Specify the dependencies as a key-value pair, where the key is the type of dependency and the value is the dependency reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dependencies")]
    public IReadOnlyList<Dependency>? Dependencies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CanaryCodeInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3Bucket.ValueEquals(other.S3Bucket)
            && S3Key.ValueEquals(other.S3Key)
            && S3Version.ValueEquals(other.S3Version)
            && ZipFile.ValueEquals(other.ZipFile)
            && Handler.ValueEquals(other.Handler)
            && BlueprintTypes.ValueEquals(other.BlueprintTypes)
            && Dependencies.ValueEquals(other.Dependencies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3Bucket);
        hash.AddValue(S3Key);
        hash.AddValue(S3Version);
        hash.AddValue(ZipFile);
        hash.AddValue(Handler);
        hash.AddValue(BlueprintTypes);
        hash.AddValue(Dependencies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
