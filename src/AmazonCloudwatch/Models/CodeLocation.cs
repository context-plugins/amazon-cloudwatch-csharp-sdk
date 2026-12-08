using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record CodeLocation
{
    /// <summary>
    /// The programming language for this instrumentation point, such as Java, Python, or JavaScript.
    /// </summary>
    [JsonPropertyName("Language")]
    public required Language Language
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The package, module, or namespace that contains the target code, for example com.amazon.payment or payment_service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeUnit")]
    public string? CodeUnit { get; init; }

    /// <summary>
    /// The class or type name that contains the method. This is required for Java and optional for Python module-level functions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClassName")]
    public string? ClassName { get; init; }

    /// <summary>
    /// The method or function name to instrument, such as validateCreditCard or __init__.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MethodName")]
    public string? MethodName { get; init; }

    /// <summary>
    /// The source file path relative to the project or source root, such as src/payment/PaymentProcessor.java or src/payment/PaymentProcessor.py.
    /// </summary>
    [JsonPropertyName("FilePath")]
    public required string FilePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The line number to instrument. Provide this to disambiguate overloaded methods and to target a specific line when needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineNumber")]
    public int? LineNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
