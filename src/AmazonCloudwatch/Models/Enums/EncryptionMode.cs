using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The encryption method to use for artifacts created by this canary. Specify SSE_S3 to use server-side encryption (SSE) with an Amazon S3-managed key. Specify SSE-KMS to use server-side encryption with a customer-managed KMS key. If you omit this parameter, an Amazon Web Services-managed KMS key is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionMode>))]
public sealed class EncryptionMode : OpenStringEnum<EncryptionMode>
{
    private EncryptionMode(string value) : base(value)
    {
    }

    public static readonly EncryptionMode SseS3 = new("SSE_S3");

    public static readonly EncryptionMode SseKms = new("SSE_KMS");

    public TResult Match<TResult>(Func<TResult> onSseS3, Func<TResult> onSseKms, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SseS3 => onSseS3(),
            _ when this == SseKms => onSseKms(),
            _ => otherwise(Value)
        };

    public void Match(Action onSseS3, Action onSseKms, Action<string> otherwise)
    {
        if (this == SseS3) onSseS3();
        else if (this == SseKms) onSseKms();
        else otherwise(Value);
    }
}
