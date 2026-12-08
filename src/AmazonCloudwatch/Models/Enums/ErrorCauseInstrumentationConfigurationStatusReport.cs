using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The error cause when the status is ERROR, such as the file or method not being found.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ErrorCauseInstrumentationConfigurationStatusReport>))]
public sealed class ErrorCauseInstrumentationConfigurationStatusReport : OpenStringEnum<ErrorCauseInstrumentationConfigurationStatusReport>
{
    private ErrorCauseInstrumentationConfigurationStatusReport(string value) : base(value)
    {
    }

    public static readonly ErrorCauseInstrumentationConfigurationStatusReport FileNotFound = new("FILE_NOT_FOUND");

    public static readonly ErrorCauseInstrumentationConfigurationStatusReport MethodNotFound = new("METHOD_NOT_FOUND");

    public static readonly ErrorCauseInstrumentationConfigurationStatusReport LineNotExecutable = new(
        "LINE_NOT_EXECUTABLE");

    public static readonly ErrorCauseInstrumentationConfigurationStatusReport OverloadedMethods = new(
        "OVERLOADED_METHODS");

    public static readonly ErrorCauseInstrumentationConfigurationStatusReport LanguageMismatch = new(
        "LANGUAGE_MISMATCH");

    public static readonly ErrorCauseInstrumentationConfigurationStatusReport RuntimeError = new("RUNTIME_ERROR");

    public TResult Match<TResult>(Func<TResult> onFileNotFound,
        Func<TResult> onMethodNotFound,
        Func<TResult> onLineNotExecutable,
        Func<TResult> onOverloadedMethods,
        Func<TResult> onLanguageMismatch,
        Func<TResult> onRuntimeError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FileNotFound => onFileNotFound(),
            _ when this == MethodNotFound => onMethodNotFound(),
            _ when this == LineNotExecutable => onLineNotExecutable(),
            _ when this == OverloadedMethods => onOverloadedMethods(),
            _ when this == LanguageMismatch => onLanguageMismatch(),
            _ when this == RuntimeError => onRuntimeError(),
            _ => otherwise(Value)
        };

    public void Match(Action onFileNotFound,
        Action onMethodNotFound,
        Action onLineNotExecutable,
        Action onOverloadedMethods,
        Action onLanguageMismatch,
        Action onRuntimeError,
        Action<string> otherwise)
    {
        if (this == FileNotFound) onFileNotFound();
        else if (this == MethodNotFound) onMethodNotFound();
        else if (this == LineNotExecutable) onLineNotExecutable();
        else if (this == OverloadedMethods) onOverloadedMethods();
        else if (this == LanguageMismatch) onLanguageMismatch();
        else if (this == RuntimeError) onRuntimeError();
        else otherwise(Value);
    }
}
