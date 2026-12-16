# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudwatchClient](src/AmazonCloudwatch/AmazonCloudwatchClient.cs)

## AccountPolicyApi

> Source: [AccountPolicyApi](src/AmazonCloudwatch/Api/AccountPolicyApi.cs)

<details>
<summary><code>Task DeleteAccountPolicy(DeleteAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a CloudWatch Logs account policy. This stops the account-wide policy from applying to log groups or data sources in the account. If you delete a data protection policy or subscription filter policy, any log-group level policies of those types remain in effect. If you delete a retention policy, the log groups that it applied to use their own retention setting, unless another retention policy applies to them. Deleting a retention policy does not restore log events that CloudWatch Logs has already deleted. This operation supports deletion of data source-based field index policies, including facet configurations, in addition to log group-based policies. To use this operation, you must be signed on with the correct permissions depending on the type of policy that you are deleting. To delete a data protection policy, you must have the logs:DeleteDataProtectionPolicy and logs:DeleteAccountPolicy permissions. To delete a subscription filter policy, you must have the logs:DeleteSubscriptionFilter and logs:DeleteAccountPolicy permissions. To delete a transformer policy, you must have the logs:DeleteTransformer and logs:DeleteAccountPolicy permissions. To delete a field index policy,

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountPolicyApi.DeleteAccountPolicy(new DeleteAccountPolicyOperationRequest
    {
        XAmzTarget = XAmzTarget.Logs20140328DeleteAccountPolicy,
    });
}
catch (ApiException<DeleteAccountPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountPolicyApi.DeleteAccountPolicyAsResult(new DeleteAccountPolicyOperationRequest
{
    XAmzTarget = XAmzTarget.Logs20140328DeleteAccountPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountPolicyOperationRequest](src/AmazonCloudwatch/Requests/AccountPolicyApi/DeleteAccountPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountPolicyError](src/AmazonCloudwatch/Errors/DeleteAccountPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAccountPolicyError&gt;&gt; DeleteAccountPolicyAsResult(DeleteAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccountPolicies(DescribeAccountPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all CloudWatch Logs account policies in the account. To use this operation, you must be signed on with the correct permissions depending on the type of policy that you are retrieving information for. To see data protection policies, you must have the logs:GetDataProtectionPolicy and logs:DescribeAccountPolicies permissions. To see subscription filter policies, you must have the logs:DescribeSubscriptionFilters and logs:DescribeAccountPolicies permissions. To see transformer policies, you must have the logs:GetTransformer and logs:DescribeAccountPolicies permissions. To see field index policies, you must have the logs:DescribeIndexPolicies and logs:DescribeAccountPolicies permissions. To see retention policies, you must have the logs:DescribeAccountPolicies permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountPolicyApi.DescribeAccountPolicies(new DescribeAccountPoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAccountPolicies.Logs20140328DescribeAccountPolicies,
    });
}
catch (ApiException<DescribeAccountPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountPolicyApi.DescribeAccountPoliciesAsResult(new DescribeAccountPoliciesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeAccountPolicies.Logs20140328DescribeAccountPolicies,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccountPoliciesOperationRequest](src/AmazonCloudwatch/Requests/AccountPolicyApi/DescribeAccountPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountPoliciesError](src/AmazonCloudwatch/Errors/DescribeAccountPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAccountPoliciesError&gt;&gt; DescribeAccountPoliciesAsResult(DescribeAccountPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAccountPolicy(PutAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an account-level data protection policy, subscription filter policy, field index policy, transformer policy, metric extraction policy, or retention policy that applies to all log groups, a subset of log groups, or a data source name and type combination in the account. Account-level policies are Region-specific: a policy applies only to log groups in the Region where you create it. To apply a policy across multiple Regions, create the policy separately in each Region. PutAccountPolicy is an account-wide administrative operation intended for CloudWatch Logs administrators. Because it affects all log groups (or a broad subset) in the account, you should grant logs:PutAccountPolicy permissions only to administrators who manage logging configuration across the account, not to application teams or individual log group owners. Conflict resolution between account-level and log-group-level policies When both an account-level policy and a log-group-level policy of the same type apply to a log group, the resolution depends on the policy type: Data protection — The two policies are cumulative. Any sensitive term specified in either the account-level or the log-group-level policy is ma

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountPolicyApi.PutAccountPolicy(new PutAccountPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutAccountPolicy.Logs20140328PutAccountPolicy,
    });
}
catch (ApiException<PutAccountPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountPolicyApi.PutAccountPolicyAsResult(new PutAccountPolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutAccountPolicy.Logs20140328PutAccountPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountPolicyOperationRequest](src/AmazonCloudwatch/Requests/AccountPolicyApi/PutAccountPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutAccountPolicyError](src/AmazonCloudwatch/Errors/PutAccountPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAccountPolicyError&gt;&gt; PutAccountPolicyAsResult(PutAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AlarmMuteRule

> Source: [AlarmMuteRule](src/AmazonCloudwatch/Api/AlarmMuteRule.cs)

<details>
<summary><code>Task DeleteAlarmMuteRule(DeleteAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific alarm mute rule. When you delete a mute rule, any alarms that are currently being muted by that rule are immediately unmuted. If those alarms are in an ALARM state, their configured actions will trigger. This operation is idempotent. If you delete a mute rule that does not exist, the operation succeeds without returning an error. Permissions To delete a mute rule, you need the cloudwatch:DeleteAlarmMuteRule permission on the alarm mute rule resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AlarmMuteRule.DeleteAlarmMuteRule(new DeleteAlarmMuteRuleRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchAlarmMuteRuleApi.GraniteServiceVersion20100801DeleteAlarmMuteRule,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AlarmMuteRule.DeleteAlarmMuteRuleAsResult(new DeleteAlarmMuteRuleRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchAlarmMuteRuleApi.GraniteServiceVersion20100801DeleteAlarmMuteRule,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAlarmMuteRuleRequest](src/AmazonCloudwatch/Requests/AlarmMuteRule/DeleteAlarmMuteRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DeleteAlarmMuteRuleAsResult(DeleteAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAlarmMuteRule(GetAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details for a specific alarm mute rule. This operation returns complete information about the mute rule, including its configuration, status, targeted alarms, and metadata. The returned status indicates the current state of the mute rule: SCHEDULED: The mute rule is configured and will become active in the future ACTIVE: The mute rule is currently muting alarm actions EXPIRED: The mute rule has passed its expiration date and will no longer become active Permissions To retrieve details for a mute rule, you need the cloudwatch:GetAlarmMuteRule permission on the alarm mute rule resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AlarmMuteRule.GetAlarmMuteRule(new GetAlarmMuteRuleRequest
    {
        XAmzTarget = XAmzTargetGetAlarmMuteRule.GraniteServiceVersion20100801GetAlarmMuteRule,
    });
}
catch (ApiException<GetAlarmMuteRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AlarmMuteRule.GetAlarmMuteRuleAsResult(new GetAlarmMuteRuleRequest
{
    XAmzTarget = XAmzTargetGetAlarmMuteRule.GraniteServiceVersion20100801GetAlarmMuteRule,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAlarmMuteRuleRequest](src/AmazonCloudwatch/Requests/AlarmMuteRule/GetAlarmMuteRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetAlarmMuteRuleError](src/AmazonCloudwatch/Errors/GetAlarmMuteRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAlarmMuteRuleError&gt;&gt; GetAlarmMuteRuleAsResult(GetAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAlarmMuteRules(ListAlarmMuteRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists alarm mute rules in your Amazon Web Services account and region. You can filter the results by alarm name to find all mute rules targeting a specific alarm, or by status to find rules that are scheduled, active, or expired. This operation supports pagination for accounts with many mute rules. Use the MaxRecords and NextToken parameters to retrieve results in multiple calls. Permissions To list mute rules, you need the cloudwatch:ListAlarmMuteRules permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AlarmMuteRule.ListAlarmMuteRules(new ListAlarmMuteRulesRequest
    {
        XAmzTarget = XAmzTargetListAlarmMuteRules.GraniteServiceVersion20100801ListAlarmMuteRules,
    });
}
catch (ApiException<ListAlarmMuteRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AlarmMuteRule.ListAlarmMuteRulesAsResult(new ListAlarmMuteRulesRequest
{
    XAmzTarget = XAmzTargetListAlarmMuteRules.GraniteServiceVersion20100801ListAlarmMuteRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAlarmMuteRulesRequest](src/AmazonCloudwatch/Requests/AlarmMuteRule/ListAlarmMuteRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAlarmMuteRulesError](src/AmazonCloudwatch/Errors/ListAlarmMuteRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAlarmMuteRulesError&gt;&gt; ListAlarmMuteRulesAsResult(ListAlarmMuteRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAlarmMuteRule(PutAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an alarm mute rule. Alarm mute rules automatically mute alarm actions during predefined time windows. When a mute rule is active, targeted alarms continue to evaluate metrics and transition between states, but their configured actions (such as Amazon SNS notifications or Auto Scaling actions) are muted. You can create mute rules with recurring schedules using cron expressions or one-time mute windows using at expressions. Each mute rule can target up to 100 specific alarms by name. If you specify a rule name that already exists, this operation updates the existing rule with the new configuration. Permissions To create or update a mute rule, you must have the cloudwatch:PutAlarmMuteRule permission on two types of resources: the alarm mute rule resource itself, and each alarm that the rule targets. For example, If you want to allow a user to create mute rules that target only specific alarms named "WebServerCPUAlarm" and "DatabaseConnectionAlarm", you would create an IAM policy with one statement granting cloudwatch:PutAlarmMuteRule on the alarm mute rule resource (arn:aws:cloudwatch:[REGION]:123456789012:alarm-mute-rule:*), and another statement granting cloudwatc

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AlarmMuteRule.PutAlarmMuteRule(new PutAlarmMuteRuleRequest
    {
        XAmzTarget = XAmzTargetPutAlarmMuteRule.GraniteServiceVersion20100801PutAlarmMuteRule,
    });
}
catch (ApiException<PutAlarmMuteRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AlarmMuteRule.PutAlarmMuteRuleAsResult(new PutAlarmMuteRuleRequest
{
    XAmzTarget = XAmzTargetPutAlarmMuteRule.GraniteServiceVersion20100801PutAlarmMuteRule,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAlarmMuteRuleRequest](src/AmazonCloudwatch/Requests/AlarmMuteRule/PutAlarmMuteRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutAlarmMuteRuleError](src/AmazonCloudwatch/Errors/PutAlarmMuteRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAlarmMuteRuleError&gt;&gt; PutAlarmMuteRuleAsResult(PutAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Alarms

> Source: [Alarms](src/AmazonCloudwatch/Api/Alarms.cs)

<details>
<summary><code>Task DeleteAlarms(DeleteAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified alarms. You can delete up to 100 alarms in one operation. However, this total can include no more than one composite alarm. For example, you could delete 99 metric alarms and one composite alarms with one operation, but you can't delete two composite alarms with one operation. Log alarms cannot be batch deleted. If you specify any incorrect alarm names, the alarms you specify with correct names are still deleted. Other syntax errors might result in no alarms being deleted. To confirm that alarms were deleted successfully, you can use the DescribeAlarms operation after using DeleteAlarms. It is possible to create a loop or cycle of composite alarms, where composite alarm A depends on composite alarm B, and composite alarm B also depends on composite alarm A. In this scenario, you can't delete any composite alarm that is part of the cycle because there is always still a composite alarm that depends on that alarm that you want to delete. To get out of such a situation, you must break the cycle by changing the rule of one of the composite alarms in the cycle to remove a dependency that creates the cycle. The simplest change to make to break a cycle is to change th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Alarms.DeleteAlarms(new DeleteAlarmsRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchAlarmsApi.GraniteServiceVersion20100801DeleteAlarms,
    });
}
catch (ApiException<DeleteAlarmsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Alarms.DeleteAlarmsAsResult(new DeleteAlarmsRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchAlarmsApi.GraniteServiceVersion20100801DeleteAlarms,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAlarmsRequest](src/AmazonCloudwatch/Requests/Alarms/DeleteAlarmsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteAlarmsError](src/AmazonCloudwatch/Errors/DeleteAlarmsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAlarmsError&gt;&gt; DeleteAlarmsAsResult(DeleteAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAlarms(DescribeAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the specified alarms. You can filter the results by specifying a prefix for the alarm name, the alarm state, or a prefix for any action. To use this operation and return information about composite alarms, you must be signed on with the cloudwatch:DescribeAlarms permission that is scoped to *. You can't return information about composite alarms if your cloudwatch:DescribeAlarms permission has a narrower scope.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Alarms.DescribeAlarms(new DescribeAlarmsRequest
    {
        XAmzTarget = XAmzTargetDescribeAlarms.GraniteServiceVersion20100801DescribeAlarms,
    });
}
catch (ApiException<DescribeAlarmsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Alarms.DescribeAlarmsAsResult(new DescribeAlarmsRequest
{
    XAmzTarget = XAmzTargetDescribeAlarms.GraniteServiceVersion20100801DescribeAlarms,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAlarmsRequest](src/AmazonCloudwatch/Requests/Alarms/DescribeAlarmsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeAlarmsError](src/AmazonCloudwatch/Errors/DescribeAlarmsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAlarmsError&gt;&gt; DescribeAlarmsAsResult(DescribeAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAlarmsForMetric(DescribeAlarmsForMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the alarms for the specified metric. To filter the results, specify a statistic, period, or unit. This operation retrieves only standard alarms that are based on the specified metric. It does not return alarms based on math expressions that use the specified metric, or composite alarms that use the specified metric.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Alarms.DescribeAlarmsForMetric(new DescribeAlarmsForMetricRequest
    {
        XAmzTarget = XAmzTargetDescribeAlarmsForMetric.GraniteServiceVersion20100801DescribeAlarmsForMetric,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Alarms.DescribeAlarmsForMetricAsResult(new DescribeAlarmsForMetricRequest
{
    XAmzTarget = XAmzTargetDescribeAlarmsForMetric.GraniteServiceVersion20100801DescribeAlarmsForMetric,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAlarmsForMetricRequest](src/AmazonCloudwatch/Requests/Alarms/DescribeAlarmsForMetricRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeAlarmsForMetricAsResult(DescribeAlarmsForMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutMetricAlarm(PutMetricAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an alarm and associates it with the specified metric, metric math expression, anomaly detection model, Metrics Insights query, or PromQL query. For more information about using a Metrics Insights query for an alarm, see Create alarms on Metrics Insights queries. Alarms based on anomaly detection models cannot have Auto Scaling actions. When this operation creates an alarm, the alarm state is immediately set to INSUFFICIENT_DATA. For PromQL alarms, the alarm state is instead immediately set to OK. The alarm is then evaluated and its state is set appropriately. Any actions associated with the new state are then executed. When you update an existing alarm, its state is left unchanged, but the update completely overwrites the previous configuration of the alarm. If you are an IAM user, you must have Amazon EC2 permissions for some alarm operations: The iam:CreateServiceLinkedRole permission for all alarms with EC2 actions The iam:CreateServiceLinkedRole permissions to create an alarm with Systems Manager OpsItem or response plan actions. The first time you create an alarm in the Amazon Web Services Management Console, the CLI, or by using the PutMetricAlarm API, Clou

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Alarms.PutMetricAlarm(new PutMetricAlarmRequest
    {
        XAmzTarget = XAmzTargetPutMetricAlarm.GraniteServiceVersion20100801PutMetricAlarm,
    });
}
catch (ApiException<PutMetricAlarmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Alarms.PutMetricAlarmAsResult(new PutMetricAlarmRequest
{
    XAmzTarget = XAmzTargetPutMetricAlarm.GraniteServiceVersion20100801PutMetricAlarm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetricAlarmRequest](src/AmazonCloudwatch/Requests/Alarms/PutMetricAlarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutMetricAlarmError](src/AmazonCloudwatch/Errors/PutMetricAlarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutMetricAlarmError&gt;&gt; PutMetricAlarmAsResult(PutMetricAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AmazonCloudwatchApi

> Source: [AmazonCloudwatchApi](src/AmazonCloudwatch/Api/AmazonCloudwatchApi.cs)

<details>
<summary><code>Task AssociateDatasetKmsKey(AssociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an Amazon Web Services Key Management Service (Amazon Web Services KMS) customer managed key with the specified dataset. After this operation completes, all data published to the dataset is encrypted at rest using the specified KMS key. Callers must have kms:Decrypt permission on the key to read the encrypted data. Only the default dataset is supported. The default dataset is implicit for every account in every Region — you do not need to create it before calling this operation. You can call AssociateDatasetKmsKey on a dataset that is already associated with a KMS key to replace the existing key with a different one. The caller must have kms:Decrypt permission on both the current key and the new key. If the currently associated key has been deleted, is scheduled for deletion, is pending import, is unavailable, or has been disabled, Amazon CloudWatch does not require kms:Decrypt permission on the current key and the rotation proceeds. If the key was only disabled, consider re-enabling it instead of rotating, because re-enabling allows Amazon CloudWatch to resume decrypting your existing metric data encrypted with that key. The KMS key that you specify must meet all of the

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.AssociateDatasetKmsKey(new AssociateDatasetKmsKeyRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi.GraniteServiceVersion20100801AssociateDatasetKmsKey,
    });
}
catch (ApiException<AssociateDatasetKmsKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.AssociateDatasetKmsKeyAsResult(new AssociateDatasetKmsKeyRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi.GraniteServiceVersion20100801AssociateDatasetKmsKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateDatasetKmsKeyRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/AssociateDatasetKmsKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[AssociateDatasetKmsKeyError](src/AmazonCloudwatch/Errors/AssociateDatasetKmsKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateDatasetKmsKeyError&gt;&gt; AssociateDatasetKmsKeyAsResult(AssociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAlarmContributors(DescribeAlarmContributorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the information of the current alarm contributors that are in ALARM state. This operation returns details about the individual time series that contribute to the alarm's state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.DescribeAlarmContributors(new DescribeAlarmContributorsRequest
    {
        XAmzTarget = XAmzTargetDescribeAlarmContributors.GraniteServiceVersion20100801DescribeAlarmContributors,
    });
}
catch (ApiException<DescribeAlarmContributorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.DescribeAlarmContributorsAsResult(new DescribeAlarmContributorsRequest
{
    XAmzTarget = XAmzTargetDescribeAlarmContributors.GraniteServiceVersion20100801DescribeAlarmContributors,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAlarmContributorsRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DescribeAlarmContributorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeAlarmContributorsError](src/AmazonCloudwatch/Errors/DescribeAlarmContributorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAlarmContributorsError&gt;&gt; DescribeAlarmContributorsAsResult(DescribeAlarmContributorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAlarmHistory(DescribeAlarmHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the history for the specified alarm. You can filter the results by date range or item type. If an alarm name is not specified, the histories for either all metric alarms or all composite alarms are returned. CloudWatch retains the history of an alarm even if you delete the alarm. To use this operation and return information about a composite alarm, you must be signed on with the cloudwatch:DescribeAlarmHistory permission that is scoped to *. You can't return information about composite alarms if your cloudwatch:DescribeAlarmHistory permission has a narrower scope.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.DescribeAlarmHistory(new DescribeAlarmHistoryRequest
    {
        XAmzTarget = XAmzTargetDescribeAlarmHistory.GraniteServiceVersion20100801DescribeAlarmHistory,
    });
}
catch (ApiException<DescribeAlarmHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.DescribeAlarmHistoryAsResult(new DescribeAlarmHistoryRequest
{
    XAmzTarget = XAmzTargetDescribeAlarmHistory.GraniteServiceVersion20100801DescribeAlarmHistory,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAlarmHistoryRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DescribeAlarmHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeAlarmHistoryError](src/AmazonCloudwatch/Errors/DescribeAlarmHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAlarmHistoryError&gt;&gt; DescribeAlarmHistoryAsResult(DescribeAlarmHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableAlarmActions(DisableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the actions for the specified alarms. When an alarm's actions are disabled, the alarm actions do not execute when the alarm state changes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.DisableAlarmActions(new DisableAlarmActionsRequest
    {
        XAmzTarget = XAmzTargetDisableAlarmActions.GraniteServiceVersion20100801DisableAlarmActions,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.DisableAlarmActionsAsResult(new DisableAlarmActionsRequest
{
    XAmzTarget = XAmzTargetDisableAlarmActions.GraniteServiceVersion20100801DisableAlarmActions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableAlarmActionsRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DisableAlarmActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DisableAlarmActionsAsResult(DisableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateDatasetKmsKey(DisassociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the customer managed Amazon Web Services Key Management Service (Amazon Web Services KMS) key association from the specified dataset. After this operation completes, data that you publish to the dataset is encrypted at rest using an Amazon Web Services owned key managed by Amazon CloudWatch. Only the default dataset is supported. To call this operation, the dataset must currently have a customer managed KMS key associated with it. If the dataset has no associated KMS key, the operation fails with ResourceNotFoundException. Amazon CloudWatch performs a dry-run kms:Decrypt call on the currently associated key as part of this operation. The caller must have kms:Decrypt permission on the currently associated key. If the key is accessible but the caller lacks kms:Decrypt permission, the operation fails with AccessDeniedException. If the currently associated key has been deleted, is scheduled for deletion, is pending import, is unavailable, or has been disabled, Amazon CloudWatch does not require kms:Decrypt permission on that key and the disassociation proceeds. If the key was only disabled, consider re-enabling it instead of disassociating, because re-enabling allows Amazon Clo

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.DisassociateDatasetKmsKey(new DisassociateDatasetKmsKeyRequest
    {
        XAmzTarget = XAmzTargetDisassociateDatasetKmsKey.GraniteServiceVersion20100801DisassociateDatasetKmsKey,
    });
}
catch (ApiException<DisassociateDatasetKmsKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.DisassociateDatasetKmsKeyAsResult(new DisassociateDatasetKmsKeyRequest
{
    XAmzTarget = XAmzTargetDisassociateDatasetKmsKey.GraniteServiceVersion20100801DisassociateDatasetKmsKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateDatasetKmsKeyRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DisassociateDatasetKmsKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DisassociateDatasetKmsKeyError](src/AmazonCloudwatch/Errors/DisassociateDatasetKmsKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateDatasetKmsKeyError&gt;&gt; DisassociateDatasetKmsKeyAsResult(DisassociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableAlarmActions(EnableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the actions for the specified alarms.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.EnableAlarmActions(new EnableAlarmActionsRequest
    {
        XAmzTarget = XAmzTargetEnableAlarmActions.GraniteServiceVersion20100801EnableAlarmActions,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.EnableAlarmActionsAsResult(new EnableAlarmActionsRequest
{
    XAmzTarget = XAmzTargetEnableAlarmActions.GraniteServiceVersion20100801EnableAlarmActions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableAlarmActionsRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/EnableAlarmActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; EnableAlarmActionsAsResult(EnableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDataset(GetDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified dataset. This includes its identifier, Amazon Resource Name (ARN), and any customer managed Amazon Web Services Key Management Service (Amazon Web Services KMS) key that is currently associated with it. Only the default dataset is supported. The default dataset is implicit for every account in every Region — you can call GetDataset for it without first creating it. If no customer managed KMS key has been associated with the dataset, the response omits the KmsKeyArn field, indicating that data is encrypted at rest using an Amazon Web Services owned key managed by Amazon CloudWatch. To associate a customer managed KMS key with a dataset, use AssociateDatasetKmsKey. To remove the association, use DisassociateDatasetKmsKey.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.GetDataset(new GetDatasetRequest
    {
        XAmzTarget = XAmzTargetGetDataset.GraniteServiceVersion20100801GetDataset,
    });
}
catch (ApiException<GetDatasetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.GetDatasetAsResult(new GetDatasetRequest
{
    XAmzTarget = XAmzTargetGetDataset.GraniteServiceVersion20100801GetDataset,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDatasetRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDatasetError](src/AmazonCloudwatch/Errors/GetDatasetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDatasetError&gt;&gt; GetDatasetAsResult(GetDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInsightRuleReport(GetInsightRuleReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns the time series data collected by a Contributor Insights rule. The data includes the identity and number of contributors to the log group. You can also optionally return one or more statistics about each data point in the time series. These statistics can include the following: UniqueContributors -- the number of unique contributors for each data point. MaxContributorValue -- the value of the top contributor for each data point. The identity of the contributor might change for each data point in the graph. If this rule aggregates by COUNT, the top contributor for each data point is the contributor with the most occurrences in that period. If the rule aggregates by SUM, the top contributor is the contributor with the highest sum in the log field specified by the rule's Value, during that period. SampleCount -- the number of data points matched by the rule. Sum -- the sum of the values from all contributors during the time period represented by that data point. Minimum -- the minimum value from a single observation during the time period represented by that data point. Maximum -- the maximum value from a single observation during the time period represented by

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.GetInsightRuleReport(new GetInsightRuleReportRequest
    {
        XAmzTarget = XAmzTargetGetInsightRuleReport.GraniteServiceVersion20100801GetInsightRuleReport,
    });
}
catch (ApiException<GetInsightRuleReportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.GetInsightRuleReportAsResult(new GetInsightRuleReportRequest
{
    XAmzTarget = XAmzTargetGetInsightRuleReport.GraniteServiceVersion20100801GetInsightRuleReport,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInsightRuleReportRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetInsightRuleReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetInsightRuleReportError](src/AmazonCloudwatch/Errors/GetInsightRuleReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetInsightRuleReportError&gt;&gt; GetInsightRuleReportAsResult(GetInsightRuleReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMetricData(GetMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use the GetMetricData API to retrieve CloudWatch metric values. The operation can also include a CloudWatch Metrics Insights query, and one or more metric math functions. A GetMetricData operation that does not include a query can retrieve as many as 500 different metrics in a single request, with a total of as many as 100,800 data points. You can also optionally perform metric math expressions on the values of the returned statistics, to create new time series that represent new insights into your data. For example, using Lambda metrics, you could divide the Errors metric by the Invocations metric to get an error rate time series. For more information about metric math expressions, see Metric Math Syntax and Functions in the Amazon CloudWatch User Guide. If you include a Metrics Insights query, each GetMetricData operation can include only one query. But the same GetMetricData operation can also retrieve other metrics. Metrics Insights queries can query the most recent two weeks of metric data. For alarm condition evaluations, Metrics Insights queries can query only the most recent three hours of metric data. For more information about Metrics Insights, see Query your metr

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.GetMetricData(new GetMetricDataRequest
    {
        XAmzTarget = XAmzTargetGetMetricData.GraniteServiceVersion20100801GetMetricData,
    });
}
catch (ApiException<GetMetricDataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.GetMetricDataAsResult(new GetMetricDataRequest
{
    XAmzTarget = XAmzTargetGetMetricData.GraniteServiceVersion20100801GetMetricData,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricDataRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetMetricDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetMetricDataError](src/AmazonCloudwatch/Errors/GetMetricDataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMetricDataError&gt;&gt; GetMetricDataAsResult(GetMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMetricStatistics(GetMetricStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets statistics for the specified metric. The maximum number of data points returned from a single call is 1,440. If you request more than 1,440 data points, CloudWatch returns an error. To reduce the number of data points, you can narrow the specified time range and make multiple requests across adjacent time ranges, or you can increase the specified period. Data points are not returned in chronological order. CloudWatch aggregates data points based on the length of the period that you specify. For example, if you request statistics with a one-hour period, CloudWatch aggregates all data points with time stamps that fall within each one-hour period. Therefore, the number of values aggregated by CloudWatch is larger than the number of data points returned. CloudWatch needs raw data points to calculate percentile statistics. If you publish data using a statistic set instead, you can only retrieve percentile statistics for this data if one of the following conditions is true: The SampleCount value of the statistic set is 1. The Min and the Max values of the statistic set are equal. Percentile statistics are not available for metrics when any of the metric values are negative numbers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.GetMetricStatistics(new GetMetricStatisticsRequest
    {
        XAmzTarget = XAmzTargetGetMetricStatistics.GraniteServiceVersion20100801GetMetricStatistics,
    });
}
catch (ApiException<GetMetricStatisticsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.GetMetricStatisticsAsResult(new GetMetricStatisticsRequest
{
    XAmzTarget = XAmzTargetGetMetricStatistics.GraniteServiceVersion20100801GetMetricStatistics,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricStatisticsRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetMetricStatisticsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetMetricStatisticsError](src/AmazonCloudwatch/Errors/GetMetricStatisticsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMetricStatisticsError&gt;&gt; GetMetricStatisticsAsResult(GetMetricStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMetricWidgetImage(GetMetricWidgetImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use the GetMetricWidgetImage API to retrieve a snapshot graph of one or more Amazon CloudWatch metrics as a bitmap image. You can then embed this image into your services and products, such as wiki pages, reports, and documents. You could also retrieve images regularly, such as every minute, and create your own custom live dashboard. GetMetricWidgetImage is not available in the Amazon Web Services GovCloud (US) Regions. In those Regions, calls to this operation fail. For the list of Amazon CloudWatch features that are not available in Amazon Web Services GovCloud (US), see Amazon CloudWatch in Amazon Web Services GovCloud (US). The graph you retrieve can include all CloudWatch metric graph features, including metric math and horizontal and vertical annotations. There is a limit of 20 transactions per second for this API. Each GetMetricWidgetImage action has the following limits: As many as 100 metrics in the graph. Up to 100 KB uncompressed payload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.GetMetricWidgetImage(new GetMetricWidgetImageRequest
    {
        XAmzTarget = XAmzTargetGetMetricWidgetImage.GraniteServiceVersion20100801GetMetricWidgetImage,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.GetMetricWidgetImageAsResult(new GetMetricWidgetImageRequest
{
    XAmzTarget = XAmzTargetGetMetricWidgetImage.GraniteServiceVersion20100801GetMetricWidgetImage,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricWidgetImageRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetMetricWidgetImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetMetricWidgetImageAsResult(GetMetricWidgetImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListManagedInsightRules(ListManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list that contains the number of managed Contributor Insights rules in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.ListManagedInsightRules(new ListManagedInsightRulesRequest
    {
        XAmzTarget = XAmzTargetListManagedInsightRules.GraniteServiceVersion20100801ListManagedInsightRules,
    });
}
catch (ApiException<ListManagedInsightRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.ListManagedInsightRulesAsResult(new ListManagedInsightRulesRequest
{
    XAmzTarget = XAmzTargetListManagedInsightRules.GraniteServiceVersion20100801ListManagedInsightRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListManagedInsightRulesRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListManagedInsightRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListManagedInsightRulesError](src/AmazonCloudwatch/Errors/ListManagedInsightRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListManagedInsightRulesError&gt;&gt; ListManagedInsightRulesAsResult(ListManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the tags associated with a CloudWatch resource. Currently, alarms, dashboards, metric streams and Contributor Insights rules support tagging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.ListTagsForResource(new ListTagsForResourceRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.GraniteServiceVersion20100801ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.GraniteServiceVersion20100801ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCloudwatch/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ApplicationSignalsListTagsForResourceResponse&gt; ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the tags associated with a CloudWatch resource. Tags can be assigned to service level objectives.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.ListTagsForResource1(new ListTagsForResource1Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ApplicationSignalsListTagsForResourceResponse
}
catch (ApiException<ListTagsForResource1Error> ex)
{
    if (ex.Error.TryGetApplicationSignalsResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ApplicationSignalsResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.ListTagsForResource1AsResult(new ListTagsForResource1Request
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ApplicationSignalsListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetApplicationSignalsResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ApplicationSignalsResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource1Request](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListTagsForResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ApplicationSignalsListTagsForResourceResponse](src/AmazonCloudwatch/Models/ApplicationSignalsListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource1Error](src/AmazonCloudwatch/Errors/ListTagsForResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ApplicationSignalsListTagsForResourceResponse, ListTagsForResource1Error&gt;&gt; ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SyntheticsListTagsForResourceResponse&gt; ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApi(ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the tags associated with a canary or group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApi(
        new ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type SyntheticsListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(
    new ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SyntheticsListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SyntheticsListTagsForResourceResponse](src/AmazonCloudwatch/Models/SyntheticsListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError](src/AmazonCloudwatch/Errors/ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SyntheticsListTagsForResourceResponse, ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError&gt;&gt; ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutCompositeAlarm(PutCompositeAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a composite alarm. When you create a composite alarm, you specify a rule expression for the alarm that takes into account the alarm states of other alarms that you have created. The composite alarm goes into ALARM state only if all conditions of the rule are met. The alarms specified in a composite alarm's rule expression can include metric alarms and other composite alarms. The rule expression of a composite alarm can include as many as 100 underlying alarms. Any single alarm can be included in the rule expressions of as many as 150 composite alarms. Using composite alarms can reduce alarm noise. You can create multiple metric alarms, and also create a composite alarm and set up alerts only for the composite alarm. For example, you could create a composite alarm that goes into ALARM state only when more than one of the underlying metric alarms are in ALARM state. Composite alarms can take the following actions: Notify Amazon SNS topics. Invoke Lambda functions. Create OpsItems in Systems Manager Ops Center. Create incidents in Systems Manager Incident Manager. It is possible to create a loop or cycle of composite alarms, where composite alarm A depends on compos

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.PutCompositeAlarm(new PutCompositeAlarmRequest
    {
        XAmzTarget = XAmzTargetPutCompositeAlarm.GraniteServiceVersion20100801PutCompositeAlarm,
    });
}
catch (ApiException<PutCompositeAlarmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.PutCompositeAlarmAsResult(new PutCompositeAlarmRequest
{
    XAmzTarget = XAmzTargetPutCompositeAlarm.GraniteServiceVersion20100801PutCompositeAlarm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutCompositeAlarmRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutCompositeAlarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutCompositeAlarmError](src/AmazonCloudwatch/Errors/PutCompositeAlarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutCompositeAlarmError&gt;&gt; PutCompositeAlarmAsResult(PutCompositeAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLogAlarm(PutLogAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a log alarm. A log alarm evaluates the results of a CloudWatch Logs scheduled query against the configured threshold and comparison operator to determine its state. When you create a log alarm, the operation creates a service-managed CloudWatch Logs scheduled query that runs the query string you provide on the schedule you configure. Each scheduled query execution returns one or more aggregated values determined by the AggregationExpression, and each aggregated value is compared against the alarm Threshold to determine the alarm state. The alarm uses M-out-of-N evaluation: if QueryResultsToAlarm out of the most recent QueryResultsToEvaluate query results breach the threshold, the alarm transitions to ALARM. Log alarms support the alarm states (OK, ALARM, INSUFFICIENT_DATA). Configure transition actions using OKActions, AlarmActions, and InsufficientDataActions. If you call this operation with the name of an existing log alarm, the operation replaces the previous configuration of that alarm. Permissions To create or update a log alarm, you must have the cloudwatch:PutLogAlarm permission. The IAM role specified in ScheduledQueryRoleARN must grant the CloudWatch Ala

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.PutLogAlarm(new PutLogAlarmRequest
    {
        XAmzTarget = XAmzTargetPutLogAlarm.GraniteServiceVersion20100801PutLogAlarm,
    });
}
catch (ApiException<PutLogAlarmError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.PutLogAlarmAsResult(new PutLogAlarmRequest
{
    XAmzTarget = XAmzTargetPutLogAlarm.GraniteServiceVersion20100801PutLogAlarm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLogAlarmRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutLogAlarmRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutLogAlarmError](src/AmazonCloudwatch/Errors/PutLogAlarmError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutLogAlarmError&gt;&gt; PutLogAlarmAsResult(PutLogAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutManagedInsightRules(PutManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a managed Contributor Insights rule for a specified Amazon Web Services resource. When you enable a managed rule, you create a Contributor Insights rule that collects data from Amazon Web Services services. You cannot edit these rules with PutInsightRule. The rules can be enabled, disabled, and deleted using EnableInsightRules, DisableInsightRules, and DeleteInsightRules. If a previously created managed rule is currently disabled, a subsequent call to this API will re-enable it. Use ListManagedInsightRules to describe all available rules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.PutManagedInsightRules(new PutManagedInsightRulesRequest
    {
        XAmzTarget = XAmzTargetPutManagedInsightRules.GraniteServiceVersion20100801PutManagedInsightRules,
    });
}
catch (ApiException<PutManagedInsightRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.PutManagedInsightRulesAsResult(new PutManagedInsightRulesRequest
{
    XAmzTarget = XAmzTargetPutManagedInsightRules.GraniteServiceVersion20100801PutManagedInsightRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutManagedInsightRulesRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutManagedInsightRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutManagedInsightRulesError](src/AmazonCloudwatch/Errors/PutManagedInsightRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutManagedInsightRulesError&gt;&gt; PutManagedInsightRulesAsResult(PutManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutMetricAlarm2(PutMetricAlarm2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an alarm and associates it with the specified metric, metric math expression, anomaly detection model, Metrics Insights query, or PromQL query. For more information about using a Metrics Insights query for an alarm, see Create alarms on Metrics Insights queries. Alarms based on anomaly detection models cannot have Auto Scaling actions. When this operation creates an alarm, the alarm state is immediately set to INSUFFICIENT_DATA. For PromQL alarms, the alarm state is instead immediately set to OK. The alarm is then evaluated and its state is set appropriately. Any actions associated with the new state are then executed. When you update an existing alarm, its state is left unchanged, but the update completely overwrites the previous configuration of the alarm. If you are an IAM user, you must have Amazon EC2 permissions for some alarm operations: The iam:CreateServiceLinkedRole permission for all alarms with EC2 actions The iam:CreateServiceLinkedRole permissions to create an alarm with Systems Manager OpsItem or response plan actions. The first time you create an alarm in the Amazon Web Services Management Console, the CLI, or by using the PutMetricAlarm API, Clou

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.PutMetricAlarm2(new PutMetricAlarm2Request
    {
        XAmzTarget = XAmzTargetPutMetricAlarm.GraniteServiceVersion20100801PutMetricAlarm,
    });
}
catch (ApiException<PutMetricAlarm2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.PutMetricAlarm2AsResult(new PutMetricAlarm2Request
{
    XAmzTarget = XAmzTargetPutMetricAlarm.GraniteServiceVersion20100801PutMetricAlarm,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetricAlarm2Request](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutMetricAlarm2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutMetricAlarm2Error](src/AmazonCloudwatch/Errors/PutMetricAlarm2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutMetricAlarm2Error&gt;&gt; PutMetricAlarm2AsResult(PutMetricAlarm2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutMetricData(PutMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes metric data to Amazon CloudWatch. CloudWatch associates the data with the specified metric. If the specified metric does not exist, CloudWatch creates the metric. When CloudWatch creates a metric, it can take up to fifteen minutes for the metric to appear in calls to ListMetrics. You can publish metrics with associated entity data (so that related telemetry can be found and viewed together), or publish metric data by itself. To send entity data with your metrics, use the EntityMetricData parameter. To send metrics without entity data, use the MetricData parameter. The EntityMetricData structure includes MetricData structures for the metric data. You can publish either individual values in the Value field, or arrays of values and the number of times each value occurred during the period by using the Values and Counts fields in the MetricData structure. Using the Values and Counts method enables you to publish up to 150 values per metric with one PutMetricData request, and supports retrieving percentile statistics on this data. Each PutMetricData request is limited to 1 MB in size for HTTP POST requests. You can send a payload compressed by gzip. Each request is also limite

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.PutMetricData(new PutMetricDataRequest
    {
        XAmzTarget = XAmzTargetPutMetricData.GraniteServiceVersion20100801PutMetricData,
    });
}
catch (ApiException<PutMetricDataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.PutMetricDataAsResult(new PutMetricDataRequest
{
    XAmzTarget = XAmzTargetPutMetricData.GraniteServiceVersion20100801PutMetricData,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetricDataRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutMetricDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutMetricDataError](src/AmazonCloudwatch/Errors/PutMetricDataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutMetricDataError&gt;&gt; PutMetricDataAsResult(PutMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetAlarmState(SetAlarmStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Temporarily sets the state of an alarm for testing purposes. When the updated state differs from the previous value, the action configured for the appropriate state is invoked. For example, if your alarm is configured to send an Amazon SNS message when an alarm is triggered, temporarily changing the alarm state to ALARM sends an SNS message. Metric alarms returns to their actual state quickly, often within seconds. Because the metric alarm state change happens quickly, it is typically only visible in the alarm's History tab in the Amazon CloudWatch console or through DescribeAlarmHistory. If you use SetAlarmState on a composite alarm, the composite alarm is not guaranteed to return to its actual state. It returns to its actual state only once any of its children alarms change state. It is also reevaluated if you update its configuration. If an alarm triggers EC2 Auto Scaling policies or application Auto Scaling policies, you must include information in the StateReasonData parameter to enable the policy to take the correct action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.SetAlarmState(new SetAlarmStateRequest
    {
        XAmzTarget = XAmzTargetSetAlarmState.GraniteServiceVersion20100801SetAlarmState,
    });
}
catch (ApiException<SetAlarmStateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.SetAlarmStateAsResult(new SetAlarmStateRequest
{
    XAmzTarget = XAmzTargetSetAlarmState.GraniteServiceVersion20100801SetAlarmState,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetAlarmStateRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/SetAlarmStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[SetAlarmStateError](src/AmazonCloudwatch/Errors/SetAlarmStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SetAlarmStateError&gt;&gt; SetAlarmStateAsResult(SetAlarmStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified CloudWatch resource. Currently, the only CloudWatch resources that can be tagged are alarms, dashboards, metric streams and Contributor Insights rules. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can use the TagResource action with an alarm that already has tags. If you specify a new tag key for the alarm, this tag is appended to the list of tags associated with the alarm. If you specify a tag key that is already associated with the alarm, the new tag value that you specify replaces the previous value for that tag. You can associate as many as 50 tags with a CloudWatch resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.GraniteServiceVersion20100801TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.TagResourceAsResult(new TagResourceOperationRequest
{
    XAmzTarget = XAmzTargetTagResource.GraniteServiceVersion20100801TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCloudwatch/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified resource. Both sinks and links can be tagged. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can use the TagResource action with a resource that already has tags. If you specify a new tag key for the alarm, this tag is appended to the list of tags associated with the alarm. If you specify a tag key that is already associated with the alarm, the new tag value that you specify replaces the previous value for that tag. You can associate as many as 50 tags with a resource. Unlike tagging permissions in other Amazon Web Services services, to tag or untag links and sinks you must have the oam:ResourceTag permission. The iam:ResourceTag permission does not allow you to tag and untag links and sinks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.TagResource1(new TagResource1Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResource1Error> ex)
{
    if (ex.Error.TryGetTooManyTagsException(out var error))
    {
        // TODO: Handle 'error' of type TooManyTagsException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.TagResource1AsResult(new TagResource1Request
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetTooManyTagsException(out var payload))
    {
        // TODO: Handle 'payload' of type TooManyTagsException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource1Request](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResource1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TagResource1Error](src/AmazonCloudwatch/Errors/TagResource1Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResource1Error&gt;&gt; TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResourceAmazonCloudWatchAmazonCloudwatchApiApi(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified canary or group. Tags can help you organize and categorize your resources. You can also use them to scope user permissions, by granting a user permission to access or change only resources with certain tag values. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can use the TagResource action with a resource that already has tags. If you specify a new tag key for the resource, this tag is appended to the list of tags associated with the resource. If you specify a tag key that is already associated with the resource, the new tag value that you specify replaces the previous value for that tag. You can associate as many as 50 tags with a canary or group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.TagResourceAmazonCloudWatchAmazonCloudwatchApiApi(
        new TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.TagResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(
    new TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError](src/AmazonCloudwatch/Errors/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError&gt;&gt; TagResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzs(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified CloudWatch resource, such as a service level objective. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can use the TagResource action with an alarm that already has tags. If you specify a new tag key for the alarm, this tag is appended to the list of tags associated with the alarm. If you specify a tag key that is already associated with the alarm, the new tag value that you specify replaces the previous value for that tag. You can associate as many as 50 tags with a CloudWatch resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzs(
        new TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError> ex)
{
    if (ex.Error.TryGetApplicationSignalsServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ApplicationSignalsServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsAsResult(
    new TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetApplicationSignalsServiceQuotaExceededException(out var payload))
    {
        // TODO: Handle 'payload' of type ApplicationSignalsServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError](src/AmazonCloudwatch/Errors/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError&gt;&gt; TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsAsResult(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified resource. Currently, alarms, dashboards, metric streams and Contributor Insights rules support tagging.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCloudwatchApi.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.GraniteServiceVersion20100801UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.UntagResourceAsResult(new UntagResourceOperationRequest
{
    XAmzTarget = XAmzTargetUntagResource.GraniteServiceVersion20100801UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCloudwatch/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResourceAmazonCloudWatchAmazonCloudwatchApiApi(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.UntagResourceAmazonCloudWatchAmazonCloudwatchApiApi(
        new UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest
        {
            ResourceArn = "some example string",
            TagKeys = ["some example string"],
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError> ex)
{
    if (ex.Error.TryGetBadRequestException(out var error))
    {
        // TODO: Handle 'error' of type BadRequestException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(
    new UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequestException(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequestException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError](src/AmazonCloudwatch/Errors/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError&gt;&gt; UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPost(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AmazonCloudwatchApi.UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPost(
        new UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError> ex)
{
    if (ex.Error.TryGetApplicationSignalsResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ApplicationSignalsResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonCloudwatchApi.UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostAsResult(
    new UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetApplicationSignalsResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ApplicationSignalsResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest](src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError](src/AmazonCloudwatch/Errors/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError&gt;&gt; UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostAsResult(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AnomalyDetectorApi

> Source: [AnomalyDetectorApi](src/AmazonCloudwatch/Api/AnomalyDetectorApi.cs)

<details>
<summary><code>Task DeleteAnomalyDetector(DeleteAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified anomaly detection model from your account. For more information about how to delete an anomaly detection model, see Deleting an anomaly detection model in the CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AnomalyDetectorApi.DeleteAnomalyDetector(new DeleteAnomalyDetectorRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchAnomalyDetectorApi.GraniteServiceVersion20100801DeleteAnomalyDetector,
    });
}
catch (ApiException<DeleteAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnomalyDetectorApi.DeleteAnomalyDetectorAsResult(new DeleteAnomalyDetectorRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchAnomalyDetectorApi.GraniteServiceVersion20100801DeleteAnomalyDetector,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnomalyDetectorRequest](src/AmazonCloudwatch/Requests/AnomalyDetectorApi/DeleteAnomalyDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteAnomalyDetectorError](src/AmazonCloudwatch/Errors/DeleteAnomalyDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAnomalyDetectorError&gt;&gt; DeleteAnomalyDetectorAsResult(DeleteAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAnomalyDetectors(DescribeAnomalyDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the anomaly detection models that you have created in your account. For single metric anomaly detectors, you can list all of the models in your account or filter the results to only the models that are related to a certain namespace, metric name, or metric dimension. For metric math anomaly detectors, you can list them by adding METRIC_MATH to the AnomalyDetectorTypes array. This will return all metric math anomaly detectors in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AnomalyDetectorApi.DescribeAnomalyDetectors(new DescribeAnomalyDetectorsRequest
    {
        XAmzTarget = XAmzTargetDescribeAnomalyDetectors.GraniteServiceVersion20100801DescribeAnomalyDetectors,
    });
}
catch (ApiException<DescribeAnomalyDetectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnomalyDetectorApi.DescribeAnomalyDetectorsAsResult(new DescribeAnomalyDetectorsRequest
{
    XAmzTarget = XAmzTargetDescribeAnomalyDetectors.GraniteServiceVersion20100801DescribeAnomalyDetectors,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAnomalyDetectorsRequest](src/AmazonCloudwatch/Requests/AnomalyDetectorApi/DescribeAnomalyDetectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeAnomalyDetectorsError](src/AmazonCloudwatch/Errors/DescribeAnomalyDetectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAnomalyDetectorsError&gt;&gt; DescribeAnomalyDetectorsAsResult(DescribeAnomalyDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAnomalyDetector(PutAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an anomaly detection model for a CloudWatch metric. You can use the model to display a band of expected normal values when the metric is graphed. If you have enabled unified cross-account observability, and this account is a monitoring account, the metric can be in the same account or a source account. You can specify the account ID in the object you specify in the SingleMetricAnomalyDetector parameter. For more information, see CloudWatch Anomaly Detection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AnomalyDetectorApi.PutAnomalyDetector(new PutAnomalyDetectorRequest
    {
        XAmzTarget = XAmzTargetPutAnomalyDetector.GraniteServiceVersion20100801PutAnomalyDetector,
    });
}
catch (ApiException<PutAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AnomalyDetectorApi.PutAnomalyDetectorAsResult(new PutAnomalyDetectorRequest
{
    XAmzTarget = XAmzTargetPutAnomalyDetector.GraniteServiceVersion20100801PutAnomalyDetector,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAnomalyDetectorRequest](src/AmazonCloudwatch/Requests/AnomalyDetectorApi/PutAnomalyDetectorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutAnomalyDetectorError](src/AmazonCloudwatch/Errors/PutAnomalyDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAnomalyDetectorError&gt;&gt; PutAnomalyDetectorAsResult(PutAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Application

> Source: [Application](src/AmazonCloudwatch/Api/Application.cs)

<details>
<summary><code>Task CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an application that is created from a resource group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Application.CreateApplication(new CreateApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchApplicationApi.Ec2WindowsBarleyServiceCreateApplication,
    });
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Application.CreateApplicationAsResult(new CreateApplicationOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchApplicationApi.Ec2WindowsBarleyServiceCreateApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationOperationRequest](src/AmazonCloudwatch/Requests/Application/CreateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonCloudwatch/Errors/CreateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateApplicationError&gt;&gt; CreateApplicationAsResult(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified application from monitoring. Does not delete the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Application.DeleteApplication(new DeleteApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApplication.Ec2WindowsBarleyServiceDeleteApplication,
    });
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Application.DeleteApplicationAsResult(new DeleteApplicationOperationRequest
{
    XAmzTarget = XAmzTargetDeleteApplication.Ec2WindowsBarleyServiceDeleteApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationOperationRequest](src/AmazonCloudwatch/Requests/Application/DeleteApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonCloudwatch/Errors/DeleteApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteApplicationError&gt;&gt; DeleteApplicationAsResult(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApplication(DescribeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Application.DescribeApplication(new DescribeApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApplication.Ec2WindowsBarleyServiceDescribeApplication,
    });
}
catch (ApiException<DescribeApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Application.DescribeApplicationAsResult(new DescribeApplicationOperationRequest
{
    XAmzTarget = XAmzTargetDescribeApplication.Ec2WindowsBarleyServiceDescribeApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApplicationOperationRequest](src/AmazonCloudwatch/Requests/Application/DescribeApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeApplicationError](src/AmazonCloudwatch/Errors/DescribeApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeApplicationError&gt;&gt; DescribeApplicationAsResult(DescribeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IDs of the applications that you are monitoring.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Application.ListApplications(new ListApplicationsOperationRequest
    {
        XAmzTarget = XAmzTargetListApplications.Ec2WindowsBarleyServiceListApplications,
    });
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Application.ListApplicationsAsResult(new ListApplicationsOperationRequest
{
    XAmzTarget = XAmzTargetListApplications.Ec2WindowsBarleyServiceListApplications,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsOperationRequest](src/AmazonCloudwatch/Requests/Application/ListApplicationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonCloudwatch/Errors/ListApplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListApplicationsError&gt;&gt; ListApplicationsAsResult(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Application.UpdateApplication(new UpdateApplicationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateApplication.Ec2WindowsBarleyServiceUpdateApplication,
    });
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Application.UpdateApplicationAsResult(new UpdateApplicationOperationRequest
{
    XAmzTarget = XAmzTargetUpdateApplication.Ec2WindowsBarleyServiceUpdateApplication,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationOperationRequest](src/AmazonCloudwatch/Requests/Application/UpdateApplicationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonCloudwatch/Errors/UpdateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateApplicationError&gt;&gt; UpdateApplicationAsResult(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AppmonitorApi

> Source: [AppmonitorApi](src/AmazonCloudwatch/Api/AppmonitorApi.cs)

<details>
<summary><code>Task&lt;CreateAppMonitorResponse&gt; CreateAppMonitor(CreateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Amazon CloudWatch RUM app monitor, which collects telemetry data from your application and sends that data to RUM. The data includes performance and reliability information such as page load time, client-side errors, and user behavior. You use this operation only to create a new app monitor. To update an existing app monitor, use UpdateAppMonitor instead. After you create an app monitor, sign in to the CloudWatch RUM console to get the JavaScript code snippet to add to your web application. For more information, see How do I find a code snippet that I've already generated?

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppmonitorApi.CreateAppMonitor(new CreateAppMonitorRequest());
    // TODO: Handle 'response' of type CreateAppMonitorResponse
}
catch (ApiException<CreateAppMonitorError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppmonitorApi.CreateAppMonitorAsResult(new CreateAppMonitorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAppMonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAppMonitorRequest](src/AmazonCloudwatch/Requests/AppmonitorApi/CreateAppMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAppMonitorResponse](src/AmazonCloudwatch/Models/CreateAppMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateAppMonitorError](src/AmazonCloudwatch/Errors/CreateAppMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAppMonitorResponse, CreateAppMonitorError&gt;&gt; CreateAppMonitorAsResult(CreateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAppMonitor(DeleteAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing app monitor. This immediately stops the collection of data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppmonitorApi.DeleteAppMonitor(new DeleteAppMonitorRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAppMonitorError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppmonitorApi.DeleteAppMonitorAsResult(new DeleteAppMonitorRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAppMonitorRequest](src/AmazonCloudwatch/Requests/AppmonitorApi/DeleteAppMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteAppMonitorError](src/AmazonCloudwatch/Errors/DeleteAppMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAppMonitorError&gt;&gt; DeleteAppMonitorAsResult(DeleteAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAppMonitorResponse&gt; GetAppMonitor(GetAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the complete configuration information for one app monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppmonitorApi.GetAppMonitor(new GetAppMonitorRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetAppMonitorResponse
}
catch (ApiException<GetAppMonitorError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppmonitorApi.GetAppMonitorAsResult(new GetAppMonitorRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAppMonitorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAppMonitorRequest](src/AmazonCloudwatch/Requests/AppmonitorApi/GetAppMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAppMonitorResponse](src/AmazonCloudwatch/Models/GetAppMonitorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetAppMonitorError](src/AmazonCloudwatch/Errors/GetAppMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAppMonitorResponse, GetAppMonitorError&gt;&gt; GetAppMonitorAsResult(GetAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAppMonitorsResponse&gt; ListAppMonitors(ListAppMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the Amazon CloudWatch RUM app monitors in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppmonitorApi.ListAppMonitors(new ListAppMonitorsRequest());
    // TODO: Handle 'response' of type ListAppMonitorsResponse
}
catch (ApiException<ListAppMonitorsError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppmonitorApi.ListAppMonitorsAsResult(new ListAppMonitorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAppMonitorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAppMonitorsRequest](src/AmazonCloudwatch/Requests/AppmonitorApi/ListAppMonitorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAppMonitorsResponse](src/AmazonCloudwatch/Models/ListAppMonitorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAppMonitorsError](src/AmazonCloudwatch/Errors/ListAppMonitorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAppMonitorsResponse, ListAppMonitorsError&gt;&gt; ListAppMonitorsAsResult(ListAppMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutRumEvents(PutRumEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends telemetry events about your application performance and user behavior to CloudWatch RUM. The code snippet that RUM generates for you to add to your application includes PutRumEvents operations to send this data to RUM. Each PutRumEvents operation can send a batch of events from one user session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppmonitorApi.PutRumEvents(new PutRumEventsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutRumEventsError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppmonitorApi.PutRumEventsAsResult(new PutRumEventsRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRumEventsRequest](src/AmazonCloudwatch/Requests/AppmonitorApi/PutRumEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutRumEventsError](src/AmazonCloudwatch/Errors/PutRumEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, PutRumEventsError&gt;&gt; PutRumEventsAsResult(PutRumEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAppMonitor(UpdateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an existing app monitor. When you use this operation, only the parts of the app monitor configuration that you specify in this operation are changed. For any parameters that you omit, the existing values are kept. You can't use this operation to change the tags of an existing app monitor. To change the tags of an existing app monitor, use TagResource. To create a new app monitor, use CreateAppMonitor. After you update an app monitor, sign in to the CloudWatch RUM console to get the updated JavaScript code snippet to add to your web application. For more information, see How do I find a code snippet that I've already generated?

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AppmonitorApi.UpdateAppMonitor(new UpdateAppMonitorRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAppMonitorError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppmonitorApi.UpdateAppMonitorAsResult(new UpdateAppMonitorRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAppMonitorRequest](src/AmazonCloudwatch/Requests/AppmonitorApi/UpdateAppMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateAppMonitorError](src/AmazonCloudwatch/Errors/UpdateAppMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateAppMonitorError&gt;&gt; UpdateAppMonitorAsResult(UpdateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CanaryApi

> Source: [CanaryApi](src/AmazonCloudwatch/Api/CanaryApi.cs)

<details>
<summary><code>Task&lt;CreateCanaryResponse&gt; CreateCanary(CreateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a canary. Canaries are scripts that monitor your endpoints and APIs from the outside-in. Canaries help you check the availability and latency of your web services and troubleshoot anomalies by investigating load time data, screenshots of the UI, logs, and metrics. You can set up a canary to run continuously or just once. Do not use CreateCanary to modify an existing canary. Use UpdateCanary instead. To create canaries, you must have the CloudWatchSyntheticsFullAccess policy. If you are creating a new IAM role for the canary, you also need the iam:CreateRole, iam:CreatePolicy and iam:AttachRolePolicy permissions. For more information, see Necessary Roles and Permissions. Do not include secrets or proprietary information in your canary names. The canary name makes up part of the Amazon Resource Name (ARN) for the canary, and the ARN is included in outbound calls over the internet. For more information, see Security Considerations for Synthetics Canaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CanaryApi.CreateCanary(new CreateCanaryRequest());
    // TODO: Handle 'response' of type CreateCanaryResponse
}
catch (ApiException<CreateCanaryError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CanaryApi.CreateCanaryAsResult(new CreateCanaryRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateCanaryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCanaryRequest](src/AmazonCloudwatch/Requests/CanaryApi/CreateCanaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateCanaryResponse](src/AmazonCloudwatch/Models/CreateCanaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateCanaryError](src/AmazonCloudwatch/Errors/CreateCanaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateCanaryResponse, CreateCanaryError&gt;&gt; CreateCanaryAsResult(CreateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteCanary(DeleteCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes the specified canary. If the canary's ProvisionedResourceCleanup field is set to AUTOMATIC or you specify DeleteLambda in this operation as true, CloudWatch Synthetics also deletes the Lambda functions and layers that are used by the canary. Other resources used and created by the canary are not automatically deleted. After you delete a canary, you should also delete the following: The CloudWatch alarms created for this canary. These alarms have a name of Synthetics-Alarm-first-198-characters-of-canary-name-canaryId-alarm number Amazon S3 objects and buckets, such as the canary's artifact location. IAM roles created for the canary. If they were created in the console, these roles have the name role/service-role/CloudWatchSyntheticsRole-First-21-Characters-of-CanaryName CloudWatch Logs log groups created for the canary. These logs groups have the name /aws/lambda/cwsyn-First-21-Characters-of-CanaryName Before you delete a canary, you might want to use GetCanary to display the information about this canary. Make note of the information returned by this operation so that you can delete these resources after you delete the canary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CanaryApi.DeleteCanary(new DeleteCanaryRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteCanaryError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CanaryApi.DeleteCanaryAsResult(new DeleteCanaryRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCanaryRequest](src/AmazonCloudwatch/Requests/CanaryApi/DeleteCanaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteCanaryError](src/AmazonCloudwatch/Errors/DeleteCanaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteCanaryError&gt;&gt; DeleteCanaryAsResult(DeleteCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCanariesResponse&gt; DescribeCanaries(DescribeCanariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns a list of the canaries in your account, along with full details about each canary. This operation supports resource-level authorization using an IAM policy and the Names parameter. If you specify the Names parameter, the operation is successful only if you have authorization to view all the canaries that you specify in your request. If you do not have permission to view any of the canaries, the request fails with a 403 response. You are required to use the Names parameter if you are logged on to a user or role that has an IAM policy that restricts which canaries that you are allowed to view. For more information, see Limiting a user to viewing specific canaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CanaryApi.DescribeCanaries(new DescribeCanariesRequest());
    // TODO: Handle 'response' of type DescribeCanariesResponse
}
catch (ApiException<DescribeCanariesError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CanaryApi.DescribeCanariesAsResult(new DescribeCanariesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCanariesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCanariesRequest](src/AmazonCloudwatch/Requests/CanaryApi/DescribeCanariesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCanariesResponse](src/AmazonCloudwatch/Models/DescribeCanariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeCanariesError](src/AmazonCloudwatch/Errors/DescribeCanariesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCanariesResponse, DescribeCanariesError&gt;&gt; DescribeCanariesAsResult(DescribeCanariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCanariesLastRunResponse&gt; DescribeCanariesLastRun(DescribeCanariesLastRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to see information from the most recent run of each canary that you have created. This operation supports resource-level authorization using an IAM policy and the Names parameter. If you specify the Names parameter, the operation is successful only if you have authorization to view all the canaries that you specify in your request. If you do not have permission to view any of the canaries, the request fails with a 403 response. You are required to use the Names parameter if you are logged on to a user or role that has an IAM policy that restricts which canaries that you are allowed to view. For more information, see Limiting a user to viewing specific canaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CanaryApi.DescribeCanariesLastRun(new DescribeCanariesLastRunRequest());
    // TODO: Handle 'response' of type DescribeCanariesLastRunResponse
}
catch (ApiException<DescribeCanariesLastRunError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CanaryApi.DescribeCanariesLastRunAsResult(new DescribeCanariesLastRunRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCanariesLastRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCanariesLastRunRequest](src/AmazonCloudwatch/Requests/CanaryApi/DescribeCanariesLastRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCanariesLastRunResponse](src/AmazonCloudwatch/Models/DescribeCanariesLastRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeCanariesLastRunError](src/AmazonCloudwatch/Errors/DescribeCanariesLastRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCanariesLastRunResponse, DescribeCanariesLastRunError&gt;&gt; DescribeCanariesLastRunAsResult(DescribeCanariesLastRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCanaryResponse&gt; GetCanary(GetCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves complete information about one canary. You must specify the name of the canary that you want. To get a list of canaries and their names, use DescribeCanaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CanaryApi.GetCanary(new GetCanaryRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetCanaryResponse
}
catch (ApiException<GetCanaryError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CanaryApi.GetCanaryAsResult(new GetCanaryRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCanaryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCanaryRequest](src/AmazonCloudwatch/Requests/CanaryApi/GetCanaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCanaryResponse](src/AmazonCloudwatch/Models/GetCanaryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetCanaryError](src/AmazonCloudwatch/Errors/GetCanaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCanaryResponse, GetCanaryError&gt;&gt; GetCanaryAsResult(GetCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateCanary(UpdateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a canary that has already been created. For multibrowser canaries, you can add or remove browsers by updating the browserConfig list in the update call. For example: To add Firefox to a canary that currently uses Chrome, specify browserConfigs as [CHROME, FIREFOX] To remove Firefox and keep only Chrome, specify browserConfigs as [CHROME] You can't use this operation to update the tags of an existing canary. To change the tags of an existing canary, use TagResource. When you use the dryRunId field when updating a canary, the only other field you can provide is the Schedule. Adding any other field will thrown an exception.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CanaryApi.UpdateCanary(new UpdateCanaryRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateCanaryError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CanaryApi.UpdateCanaryAsResult(new UpdateCanaryRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCanaryRequest](src/AmazonCloudwatch/Requests/CanaryApi/UpdateCanaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateCanaryError](src/AmazonCloudwatch/Errors/UpdateCanaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateCanaryError&gt;&gt; UpdateCanaryAsResult(UpdateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Component

> Source: [Component](src/AmazonCloudwatch/Api/Component.cs)

<details>
<summary><code>Task CreateComponent(CreateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom component by grouping similar standalone instances to monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Component.CreateComponent(new CreateComponentOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchComponentApi.Ec2WindowsBarleyServiceCreateComponent,
    });
}
catch (ApiException<CreateComponentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Component.CreateComponentAsResult(new CreateComponentOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchComponentApi.Ec2WindowsBarleyServiceCreateComponent,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateComponentOperationRequest](src/AmazonCloudwatch/Requests/Component/CreateComponentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateComponentError](src/AmazonCloudwatch/Errors/CreateComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateComponentError&gt;&gt; CreateComponentAsResult(CreateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteComponent(DeleteComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ungroups a custom component. When you ungroup custom components, all applicable monitors that are set up for the component are removed and the instances revert to their standalone status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Component.DeleteComponent(new DeleteComponentOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteComponent.Ec2WindowsBarleyServiceDeleteComponent,
    });
}
catch (ApiException<DeleteComponentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Component.DeleteComponentAsResult(new DeleteComponentOperationRequest
{
    XAmzTarget = XAmzTargetDeleteComponent.Ec2WindowsBarleyServiceDeleteComponent,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteComponentOperationRequest](src/AmazonCloudwatch/Requests/Component/DeleteComponentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteComponentError](src/AmazonCloudwatch/Errors/DeleteComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteComponentError&gt;&gt; DeleteComponentAsResult(DeleteComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeComponent(DescribeComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a component and lists the resources that are grouped together in a component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Component.DescribeComponent(new DescribeComponentOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeComponent.Ec2WindowsBarleyServiceDescribeComponent,
    });
}
catch (ApiException<DescribeComponentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Component.DescribeComponentAsResult(new DescribeComponentOperationRequest
{
    XAmzTarget = XAmzTargetDescribeComponent.Ec2WindowsBarleyServiceDescribeComponent,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComponentOperationRequest](src/AmazonCloudwatch/Requests/Component/DescribeComponentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeComponentError](src/AmazonCloudwatch/Errors/DescribeComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeComponentError&gt;&gt; DescribeComponentAsResult(DescribeComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListComponents(ListComponentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the auto-grouped, standalone, and custom components of the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Component.ListComponents(new ListComponentsOperationRequest
    {
        XAmzTarget = XAmzTargetListComponents.Ec2WindowsBarleyServiceListComponents,
    });
}
catch (ApiException<ListComponentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Component.ListComponentsAsResult(new ListComponentsOperationRequest
{
    XAmzTarget = XAmzTargetListComponents.Ec2WindowsBarleyServiceListComponents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComponentsOperationRequest](src/AmazonCloudwatch/Requests/Component/ListComponentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListComponentsError](src/AmazonCloudwatch/Errors/ListComponentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListComponentsError&gt;&gt; ListComponentsAsResult(ListComponentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateComponent(UpdateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the custom component name and/or the list of resources that make up the component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Component.UpdateComponent(new UpdateComponentOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateComponent.Ec2WindowsBarleyServiceUpdateComponent,
    });
}
catch (ApiException<UpdateComponentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Component.UpdateComponentAsResult(new UpdateComponentOperationRequest
{
    XAmzTarget = XAmzTargetUpdateComponent.Ec2WindowsBarleyServiceUpdateComponent,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateComponentOperationRequest](src/AmazonCloudwatch/Requests/Component/UpdateComponentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateComponentError](src/AmazonCloudwatch/Errors/UpdateComponentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateComponentError&gt;&gt; UpdateComponentAsResult(UpdateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Dashboards

> Source: [Dashboards](src/AmazonCloudwatch/Api/Dashboards.cs)

<details>
<summary><code>Task DeleteDashboards(DeleteDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes all dashboards that you specify. You can specify up to 100 dashboards to delete. If there is an error during this call, the operation attempts to delete as many dashboards as possible.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboards.DeleteDashboards(new DeleteDashboardsRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDashboardsApi.GraniteServiceVersion20100801DeleteDashboards,
    });
}
catch (ApiException<DeleteDashboardsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Dashboards.DeleteDashboardsAsResult(new DeleteDashboardsRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchDashboardsApi.GraniteServiceVersion20100801DeleteDashboards,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDashboardsRequest](src/AmazonCloudwatch/Requests/Dashboards/DeleteDashboardsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDashboardsError](src/AmazonCloudwatch/Errors/DeleteDashboardsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDashboardsError&gt;&gt; DeleteDashboardsAsResult(DeleteDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDashboard(GetDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the details of the dashboard that you specify. To copy an existing dashboard, use GetDashboard, and then use the data returned within DashboardBody as the template for the new dashboard when you call PutDashboard to create the copy. You might have recently enabled an opt-in Region (Region that is disabled by default) for your account. In that Region, GetDashboard can return an access denied error for up to 24 hours after you enable the Region. This delay occurs while dashboard data propagates. The error does not indicate a problem with your permissions. Because dashboards are global, you can call GetDashboard in any other enabled Region, or retry after propagation completes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboards.GetDashboard(new GetDashboardRequest
    {
        XAmzTarget = XAmzTargetGetDashboard.GraniteServiceVersion20100801GetDashboard,
    });
}
catch (ApiException<GetDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Dashboards.GetDashboardAsResult(new GetDashboardRequest
{
    XAmzTarget = XAmzTargetGetDashboard.GraniteServiceVersion20100801GetDashboard,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDashboardRequest](src/AmazonCloudwatch/Requests/Dashboards/GetDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDashboardError](src/AmazonCloudwatch/Errors/GetDashboardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDashboardError&gt;&gt; GetDashboardAsResult(GetDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDashboards(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the dashboards for your account. If you include DashboardNamePrefix, only those dashboards with names starting with the prefix are listed. Otherwise, all dashboards in your account are listed. ListDashboards returns up to 1000 results on one page. If there are more than 1000 dashboards, you can call ListDashboards again and include the value you received for NextToken in the first call, to receive the next 1000 results. You might have recently enabled an opt-in Region (Region that is disabled by default) for your account. In that Region, ListDashboards can return an access denied error for up to 24 hours after you enable the Region. This delay occurs while dashboard data propagates. The error does not indicate a problem with your permissions. Because dashboards are global, you can call ListDashboards in any other enabled Region, or retry after propagation completes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboards.ListDashboards(new ListDashboardsRequest
    {
        XAmzTarget = XAmzTargetListDashboards.GraniteServiceVersion20100801ListDashboards,
    });
}
catch (ApiException<ListDashboardsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Dashboards.ListDashboardsAsResult(new ListDashboardsRequest
{
    XAmzTarget = XAmzTargetListDashboards.GraniteServiceVersion20100801ListDashboards,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDashboardsRequest](src/AmazonCloudwatch/Requests/Dashboards/ListDashboardsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListDashboardsError](src/AmazonCloudwatch/Errors/ListDashboardsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDashboardsError&gt;&gt; ListDashboardsAsResult(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDashboard(PutDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a dashboard if it does not already exist, or updates an existing dashboard. If you update a dashboard, the entire contents are replaced with what you specify here. All dashboards in your account are global, not region-specific. A simple way to create a dashboard using PutDashboard is to copy an existing dashboard. To copy an existing dashboard using the console, you can load the dashboard and then use the View/edit source command in the Actions menu to display the JSON block for that dashboard. Another way to copy a dashboard is to use GetDashboard, and then use the data returned within DashboardBody as the template for the new dashboard when you call PutDashboard. When you create a dashboard with PutDashboard, a good practice is to add a text widget at the top of the dashboard with a message that the dashboard was created by script and should not be changed in the console. This message could also point console users to the location of the DashboardBody script or the CloudFormation template used to create the dashboard.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboards.PutDashboard(new PutDashboardRequest
    {
        XAmzTarget = XAmzTargetPutDashboard.GraniteServiceVersion20100801PutDashboard,
    });
}
catch (ApiException<PutDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Dashboards.PutDashboardAsResult(new PutDashboardRequest
{
    XAmzTarget = XAmzTargetPutDashboard.GraniteServiceVersion20100801PutDashboard,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDashboardRequest](src/AmazonCloudwatch/Requests/Dashboards/PutDashboardRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDashboardError](src/AmazonCloudwatch/Errors/PutDashboardError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDashboardError&gt;&gt; PutDashboardAsResult(PutDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataProtectionPolicy

> Source: [DataProtectionPolicy](src/AmazonCloudwatch/Api/DataProtectionPolicy.cs)

<details>
<summary><code>Task DeleteDataProtectionPolicy(DeleteDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the data protection policy from the specified log group. For more information about data protection policies, see PutDataProtectionPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProtectionPolicy.DeleteDataProtectionPolicy(new DeleteDataProtectionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDataProtectionPolicyApi.Logs20140328DeleteDataProtectionPolicy,
    });
}
catch (ApiException<DeleteDataProtectionPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProtectionPolicy.DeleteDataProtectionPolicyAsResult(
    new DeleteDataProtectionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDataProtectionPolicyApi.Logs20140328DeleteDataProtectionPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataProtectionPolicyOperationRequest](src/AmazonCloudwatch/Requests/DataProtectionPolicy/DeleteDataProtectionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDataProtectionPolicyError](src/AmazonCloudwatch/Errors/DeleteDataProtectionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDataProtectionPolicyError&gt;&gt; DeleteDataProtectionPolicyAsResult(DeleteDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDataProtectionPolicy(GetDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a log group data protection policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProtectionPolicy.GetDataProtectionPolicy(new GetDataProtectionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetDataProtectionPolicy.Logs20140328GetDataProtectionPolicy,
    });
}
catch (ApiException<GetDataProtectionPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProtectionPolicy.GetDataProtectionPolicyAsResult(
    new GetDataProtectionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetDataProtectionPolicy.Logs20140328GetDataProtectionPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataProtectionPolicyOperationRequest](src/AmazonCloudwatch/Requests/DataProtectionPolicy/GetDataProtectionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDataProtectionPolicyError](src/AmazonCloudwatch/Errors/GetDataProtectionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDataProtectionPolicyError&gt;&gt; GetDataProtectionPolicyAsResult(GetDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDataProtectionPolicy(PutDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a data protection policy for the specified log group. A data protection policy can help safeguard sensitive data that's ingested by the log group by auditing and masking the sensitive log data. Sensitive data is detected and masked when it is ingested into the log group. When you set a data protection policy, log events ingested into the log group before that time are not masked. By default, when a user views a log event that includes masked data, the sensitive data is replaced by asterisks. A user who has the logs:Unmask permission can use a GetLogEvents or FilterLogEvents operation with the unmask parameter set to true to view the unmasked log events. Users with the logs:Unmask can also view unmasked data in the CloudWatch Logs console by running a CloudWatch Logs Insights query with the unmask query command. For more information, including a list of types of data that can be audited and masked, see Protect sensitive log data with masking. The PutDataProtectionPolicy operation applies to only the specified log group. You can also use PutAccountPolicy to create an account-level data protection policy that applies to all log groups in the account, including both existing lo

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DataProtectionPolicy.PutDataProtectionPolicy(new PutDataProtectionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutDataProtectionPolicy.Logs20140328PutDataProtectionPolicy,
    });
}
catch (ApiException<PutDataProtectionPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataProtectionPolicy.PutDataProtectionPolicyAsResult(
    new PutDataProtectionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutDataProtectionPolicy.Logs20140328PutDataProtectionPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDataProtectionPolicyOperationRequest](src/AmazonCloudwatch/Requests/DataProtectionPolicy/PutDataProtectionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDataProtectionPolicyError](src/AmazonCloudwatch/Errors/PutDataProtectionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDataProtectionPolicyError&gt;&gt; PutDataProtectionPolicyAsResult(PutDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeliveryApi

> Source: [DeliveryApi](src/AmazonCloudwatch/Api/DeliveryApi.cs)

<details>
<summary><code>Task CreateDelivery(CreateDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a delivery. A delivery is a connection between a logical delivery source and a logical delivery destination that you have already created. Only some Amazon Web Services services support being configured as a delivery source using this operation. These services are listed as Supported [V2 Permissions] in the table at Enabling logging from Amazon Web Services services. A delivery destination can represent a log group in CloudWatch Logs, an Amazon S3 bucket, a delivery stream in Firehose, or X-Ray. To configure logs delivery between a supported Amazon Web Services service and a destination, you must do the following: Create a delivery source, which is a logical object that represents the resource that is actually sending the logs. For more information, see PutDeliverySource. Create a delivery destination, which is a logical object that represents the actual delivery destination. For more information, see PutDeliveryDestination. If you are delivering logs cross-account, you must use PutDeliveryDestinationPolicy in the destination account to assign an IAM policy to the destination. This policy allows delivery to that destination. Use CreateDelivery to create a delivery by pairin

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryApi.CreateDelivery(new CreateDeliveryOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDeliveryApi.Logs20140328CreateDelivery,
    });
}
catch (ApiException<CreateDeliveryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryApi.CreateDeliveryAsResult(new CreateDeliveryOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchDeliveryApi.Logs20140328CreateDelivery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeliveryOperationRequest](src/AmazonCloudwatch/Requests/DeliveryApi/CreateDeliveryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateDeliveryError](src/AmazonCloudwatch/Errors/CreateDeliveryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDeliveryError&gt;&gt; CreateDeliveryAsResult(CreateDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDelivery(DeleteDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a delivery. A delivery is a connection between a logical delivery source and a logical delivery destination. Deleting a delivery only deletes the connection between the delivery source and delivery destination. It does not delete the delivery destination or the delivery source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryApi.DeleteDelivery(new DeleteDeliveryOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDelivery.Logs20140328DeleteDelivery,
    });
}
catch (ApiException<DeleteDeliveryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryApi.DeleteDeliveryAsResult(new DeleteDeliveryOperationRequest
{
    XAmzTarget = XAmzTargetDeleteDelivery.Logs20140328DeleteDelivery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeliveryOperationRequest](src/AmazonCloudwatch/Requests/DeliveryApi/DeleteDeliveryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDeliveryError](src/AmazonCloudwatch/Errors/DeleteDeliveryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeliveryError&gt;&gt; DeleteDeliveryAsResult(DeleteDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDeliveries(DescribeDeliveriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the deliveries that have been created in the account. A delivery is a connection between a delivery source and a delivery destination . A delivery source represents an Amazon Web Services resource that sends logs to an logs delivery destination. The destination can be CloudWatch Logs, Amazon S3, Firehose or X-Ray. Only some Amazon Web Services services support being configured as a delivery source. These services are listed in Enable logging from Amazon Web Services services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryApi.DescribeDeliveries(new DescribeDeliveriesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDeliveries.Logs20140328DescribeDeliveries,
    });
}
catch (ApiException<DescribeDeliveriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryApi.DescribeDeliveriesAsResult(new DescribeDeliveriesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeDeliveries.Logs20140328DescribeDeliveries,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDeliveriesOperationRequest](src/AmazonCloudwatch/Requests/DeliveryApi/DescribeDeliveriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeDeliveriesError](src/AmazonCloudwatch/Errors/DescribeDeliveriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDeliveriesError&gt;&gt; DescribeDeliveriesAsResult(DescribeDeliveriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDelivery(GetDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns complete information about one logical delivery. A delivery is a connection between a delivery source and a delivery destination . A delivery source represents an Amazon Web Services resource that sends logs to an logs delivery destination. The destination can be CloudWatch Logs, Amazon S3, or Firehose. Only some Amazon Web Services services support being configured as a delivery source. These services are listed in Enable logging from Amazon Web Services services. You need to specify the delivery id in this operation. You can find the IDs of the deliveries in your account with the DescribeDeliveries operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryApi.GetDelivery(new GetDeliveryOperationRequest
    {
        XAmzTarget = XAmzTargetGetDelivery.Logs20140328GetDelivery,
    });
}
catch (ApiException<GetDeliveryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryApi.GetDeliveryAsResult(new GetDeliveryOperationRequest
{
    XAmzTarget = XAmzTargetGetDelivery.Logs20140328GetDelivery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeliveryOperationRequest](src/AmazonCloudwatch/Requests/DeliveryApi/GetDeliveryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDeliveryError](src/AmazonCloudwatch/Errors/GetDeliveryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeliveryError&gt;&gt; GetDeliveryAsResult(GetDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeliveryDestinationApi

> Source: [DeliveryDestinationApi](src/AmazonCloudwatch/Api/DeliveryDestinationApi.cs)

<details>
<summary><code>Task DeleteDeliveryDestination(DeleteDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a delivery destination. A delivery is a connection between a logical delivery source and a logical delivery destination. You can't delete a delivery destination if any current deliveries are associated with it. To find whether any deliveries are associated with this delivery destination, use the DescribeDeliveries operation and check the deliveryDestinationArn field in the results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationApi.DeleteDeliveryDestination(new DeleteDeliveryDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDeliveryDestinationApi.Logs20140328DeleteDeliveryDestination,
    });
}
catch (ApiException<DeleteDeliveryDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationApi.DeleteDeliveryDestinationAsResult(
    new DeleteDeliveryDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDeliveryDestinationApi.Logs20140328DeleteDeliveryDestination,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeliveryDestinationOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationApi/DeleteDeliveryDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDeliveryDestinationError](src/AmazonCloudwatch/Errors/DeleteDeliveryDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeliveryDestinationError&gt;&gt; DeleteDeliveryDestinationAsResult(DeleteDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDeliveryDestinations(DescribeDeliveryDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the delivery destinations that have been created in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationApi.DescribeDeliveryDestinations(new DescribeDeliveryDestinationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDeliveryDestinations.Logs20140328DescribeDeliveryDestinations,
    });
}
catch (ApiException<DescribeDeliveryDestinationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationApi.DescribeDeliveryDestinationsAsResult(
    new DescribeDeliveryDestinationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDeliveryDestinations.Logs20140328DescribeDeliveryDestinations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDeliveryDestinationsOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationApi/DescribeDeliveryDestinationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeDeliveryDestinationsError](src/AmazonCloudwatch/Errors/DescribeDeliveryDestinationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDeliveryDestinationsError&gt;&gt; DescribeDeliveryDestinationsAsResult(DescribeDeliveryDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeliveryDestination(GetDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves complete information about one delivery destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationApi.GetDeliveryDestination(new GetDeliveryDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetGetDeliveryDestination.Logs20140328GetDeliveryDestination,
    });
}
catch (ApiException<GetDeliveryDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationApi.GetDeliveryDestinationAsResult(
    new GetDeliveryDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetGetDeliveryDestination.Logs20140328GetDeliveryDestination,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeliveryDestinationOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationApi/GetDeliveryDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDeliveryDestinationError](src/AmazonCloudwatch/Errors/GetDeliveryDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeliveryDestinationError&gt;&gt; GetDeliveryDestinationAsResult(GetDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDeliveryDestination(PutDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a logical delivery destination. A delivery destination is an Amazon Web Services resource that represents an Amazon Web Services service that logs can be sent to. CloudWatch Logs, Amazon S3, and Firehose are supported as logs delivery destinations and X-Ray as the trace delivery destination. To configure logs delivery between a supported Amazon Web Services service and a destination, you must do the following: Create a delivery source, which is a logical object that represents the resource that is actually sending the logs. For more information, see PutDeliverySource. Use PutDeliveryDestination to create a delivery destination in the same account of the actual delivery destination. The delivery destination that you create is a logical object that represents the actual delivery destination. If you are delivering logs cross-account, you must use PutDeliveryDestinationPolicy in the destination account to assign an IAM policy to the destination. This policy allows delivery to that destination. Use CreateDelivery to create a delivery by pairing exactly one delivery source and one delivery destination. For more information, see CreateDelivery. You can configure a singl

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationApi.PutDeliveryDestination(new PutDeliveryDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetPutDeliveryDestination.Logs20140328PutDeliveryDestination,
    });
}
catch (ApiException<PutDeliveryDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationApi.PutDeliveryDestinationAsResult(
    new PutDeliveryDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetPutDeliveryDestination.Logs20140328PutDeliveryDestination,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDeliveryDestinationOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationApi/PutDeliveryDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDeliveryDestinationError](src/AmazonCloudwatch/Errors/PutDeliveryDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDeliveryDestinationError&gt;&gt; PutDeliveryDestinationAsResult(PutDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeliveryDestinationPolicy

> Source: [DeliveryDestinationPolicy](src/AmazonCloudwatch/Api/DeliveryDestinationPolicy.cs)

<details>
<summary><code>Task DeleteDeliveryDestinationPolicy(DeleteDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a delivery destination policy. For more information about these policies, see PutDeliveryDestinationPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationPolicy.DeleteDeliveryDestinationPolicy(
        new DeleteDeliveryDestinationPolicyOperationRequest
        {
            XAmzTarget = XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi.Logs20140328DeleteDeliveryDestinationPolicy,
        });
}
catch (ApiException<DeleteDeliveryDestinationPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationPolicy.DeleteDeliveryDestinationPolicyAsResult(
    new DeleteDeliveryDestinationPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi.Logs20140328DeleteDeliveryDestinationPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeliveryDestinationPolicyOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationPolicy/DeleteDeliveryDestinationPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDeliveryDestinationPolicyError](src/AmazonCloudwatch/Errors/DeleteDeliveryDestinationPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeliveryDestinationPolicyError&gt;&gt; DeleteDeliveryDestinationPolicyAsResult(DeleteDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeliveryDestinationPolicy(GetDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the delivery destination policy assigned to the delivery destination that you specify. For more information about delivery destinations and their policies, see PutDeliveryDestinationPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationPolicy.GetDeliveryDestinationPolicy(new GetDeliveryDestinationPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetDeliveryDestinationPolicy.Logs20140328GetDeliveryDestinationPolicy,
    });
}
catch (ApiException<GetDeliveryDestinationPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationPolicy.GetDeliveryDestinationPolicyAsResult(
    new GetDeliveryDestinationPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetDeliveryDestinationPolicy.Logs20140328GetDeliveryDestinationPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeliveryDestinationPolicyOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationPolicy/GetDeliveryDestinationPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDeliveryDestinationPolicyError](src/AmazonCloudwatch/Errors/GetDeliveryDestinationPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeliveryDestinationPolicyError&gt;&gt; GetDeliveryDestinationPolicyAsResult(GetDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDeliveryDestinationPolicy(PutDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and assigns an IAM policy that grants permissions to CloudWatch Logs to deliver logs cross-account to a specified destination in this account. To configure the delivery of logs from an Amazon Web Services service in another account to a logs delivery destination in the current account, you must do the following: Create a delivery source, which is a logical object that represents the resource that is actually sending the logs. For more information, see PutDeliverySource. Create a delivery destination, which is a logical object that represents the actual delivery destination. For more information, see PutDeliveryDestination. Use this operation in the destination account to assign an IAM policy to the destination. This policy allows delivery to that destination. Create a delivery by pairing exactly one delivery source and one delivery destination. For more information, see CreateDelivery. Only some Amazon Web Services services support being configured as a delivery source. These services are listed as Supported [V2 Permissions] in the table at Enabling logging from Amazon Web Services services. The contents of the policy must include two statements. One statement enables gener

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliveryDestinationPolicy.PutDeliveryDestinationPolicy(new PutDeliveryDestinationPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutDeliveryDestinationPolicy.Logs20140328PutDeliveryDestinationPolicy,
    });
}
catch (ApiException<PutDeliveryDestinationPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliveryDestinationPolicy.PutDeliveryDestinationPolicyAsResult(
    new PutDeliveryDestinationPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutDeliveryDestinationPolicy.Logs20140328PutDeliveryDestinationPolicy,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDeliveryDestinationPolicyOperationRequest](src/AmazonCloudwatch/Requests/DeliveryDestinationPolicy/PutDeliveryDestinationPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDeliveryDestinationPolicyError](src/AmazonCloudwatch/Errors/PutDeliveryDestinationPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDeliveryDestinationPolicyError&gt;&gt; PutDeliveryDestinationPolicyAsResult(PutDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DeliverySourceApi

> Source: [DeliverySourceApi](src/AmazonCloudwatch/Api/DeliverySourceApi.cs)

<details>
<summary><code>Task DeleteDeliverySource(DeleteDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a delivery source. A delivery is a connection between a logical delivery source and a logical delivery destination. You can't delete a delivery source if any current deliveries are associated with it. To find whether any deliveries are associated with this delivery source, use the DescribeDeliveries operation and check the deliverySourceName field in the results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliverySourceApi.DeleteDeliverySource(new DeleteDeliverySourceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDeliverySourceApi.Logs20140328DeleteDeliverySource,
    });
}
catch (ApiException<DeleteDeliverySourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliverySourceApi.DeleteDeliverySourceAsResult(new DeleteDeliverySourceOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchDeliverySourceApi.Logs20140328DeleteDeliverySource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDeliverySourceOperationRequest](src/AmazonCloudwatch/Requests/DeliverySourceApi/DeleteDeliverySourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDeliverySourceError](src/AmazonCloudwatch/Errors/DeleteDeliverySourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDeliverySourceError&gt;&gt; DeleteDeliverySourceAsResult(DeleteDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDeliverySources(DescribeDeliverySourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the delivery sources that have been created in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliverySourceApi.DescribeDeliverySources(new DescribeDeliverySourcesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDeliverySources.Logs20140328DescribeDeliverySources,
    });
}
catch (ApiException<DescribeDeliverySourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliverySourceApi.DescribeDeliverySourcesAsResult(new DescribeDeliverySourcesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeDeliverySources.Logs20140328DescribeDeliverySources,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDeliverySourcesOperationRequest](src/AmazonCloudwatch/Requests/DeliverySourceApi/DescribeDeliverySourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeDeliverySourcesError](src/AmazonCloudwatch/Errors/DescribeDeliverySourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDeliverySourcesError&gt;&gt; DescribeDeliverySourcesAsResult(DescribeDeliverySourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDeliverySource(GetDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves complete information about one delivery source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliverySourceApi.GetDeliverySource(new GetDeliverySourceOperationRequest
    {
        XAmzTarget = XAmzTargetGetDeliverySource.Logs20140328GetDeliverySource,
    });
}
catch (ApiException<GetDeliverySourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliverySourceApi.GetDeliverySourceAsResult(new GetDeliverySourceOperationRequest
{
    XAmzTarget = XAmzTargetGetDeliverySource.Logs20140328GetDeliverySource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeliverySourceOperationRequest](src/AmazonCloudwatch/Requests/DeliverySourceApi/GetDeliverySourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetDeliverySourceError](src/AmazonCloudwatch/Errors/GetDeliverySourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetDeliverySourceError&gt;&gt; GetDeliverySourceAsResult(GetDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDeliverySource(PutDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a logical delivery source. A delivery source represents an Amazon Web Services resource that sends logs to an logs delivery destination. The destination can be CloudWatch Logs, Amazon S3, Firehose or X-Ray for sending traces. To configure logs delivery between a delivery destination and an Amazon Web Services service that is supported as a delivery source, you must do the following: Use PutDeliverySource to create a delivery source, which is a logical object that represents the resource that is actually sending the logs. Use PutDeliveryDestination to create a delivery destination, which is a logical object that represents the actual delivery destination. For more information, see PutDeliveryDestination. If you are delivering logs cross-account, you must use PutDeliveryDestinationPolicy in the destination account to assign an IAM policy to the destination. This policy allows delivery to that destination. Use CreateDelivery to create a delivery by pairing exactly one delivery source and one delivery destination. For more information, see CreateDelivery. You can configure a single delivery source to send logs to multiple destinations by creating multiple deliveries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DeliverySourceApi.PutDeliverySource(new PutDeliverySourceOperationRequest
    {
        XAmzTarget = XAmzTargetPutDeliverySource.Logs20140328PutDeliverySource,
    });
}
catch (ApiException<PutDeliverySourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DeliverySourceApi.PutDeliverySourceAsResult(new PutDeliverySourceOperationRequest
{
    XAmzTarget = XAmzTargetPutDeliverySource.Logs20140328PutDeliverySource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDeliverySourceOperationRequest](src/AmazonCloudwatch/Requests/DeliverySourceApi/PutDeliverySourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDeliverySourceError](src/AmazonCloudwatch/Errors/PutDeliverySourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDeliverySourceError&gt;&gt; PutDeliverySourceAsResult(PutDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DestinationApi

> Source: [DestinationApi](src/AmazonCloudwatch/Api/DestinationApi.cs)

<details>
<summary><code>Task DeleteDestination(DeleteDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified destination, and eventually disables all the subscription filters that publish to it. This operation does not delete the physical resource encapsulated by the destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DestinationApi.DeleteDestination(new DeleteDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchDestinationApi.Logs20140328DeleteDestination,
    });
}
catch (ApiException<DeleteDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DestinationApi.DeleteDestinationAsResult(new DeleteDestinationOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchDestinationApi.Logs20140328DeleteDestination,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDestinationOperationRequest](src/AmazonCloudwatch/Requests/DestinationApi/DeleteDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteDestinationError](src/AmazonCloudwatch/Errors/DeleteDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDestinationError&gt;&gt; DeleteDestinationAsResult(DeleteDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDestinations(DescribeDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all your destinations. The results are ASCII-sorted by destination name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DestinationApi.DescribeDestinations(new DescribeDestinationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDestinations.Logs20140328DescribeDestinations,
    });
}
catch (ApiException<DescribeDestinationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DestinationApi.DescribeDestinationsAsResult(new DescribeDestinationsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeDestinations.Logs20140328DescribeDestinations,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDestinationsOperationRequest](src/AmazonCloudwatch/Requests/DestinationApi/DescribeDestinationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeDestinationsError](src/AmazonCloudwatch/Errors/DescribeDestinationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDestinationsError&gt;&gt; DescribeDestinationsAsResult(DescribeDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDestination(PutDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a destination. This operation is used only to create destinations for cross-account subscriptions. A destination encapsulates a physical resource (such as an Amazon Kinesis stream). With a destination, you can subscribe to a real-time stream of log events for a different account, ingested using PutLogEvents. Through an access policy, a destination controls what is written to it. By default, PutDestination does not set any access policy with the destination, which means a cross-account user cannot call PutSubscriptionFilter against this destination. To enable this, the destination owner must call PutDestinationPolicy after PutDestination. To perform a PutDestination operation, you must also have the iam:PassRole permission.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DestinationApi.PutDestination(new PutDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetPutDestination.Logs20140328PutDestination,
    });
}
catch (ApiException<PutDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DestinationApi.PutDestinationAsResult(new PutDestinationOperationRequest
{
    XAmzTarget = XAmzTargetPutDestination.Logs20140328PutDestination,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDestinationOperationRequest](src/AmazonCloudwatch/Requests/DestinationApi/PutDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDestinationError](src/AmazonCloudwatch/Errors/PutDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDestinationError&gt;&gt; PutDestinationAsResult(PutDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ExportTaskApi

> Source: [ExportTaskApi](src/AmazonCloudwatch/Api/ExportTaskApi.cs)

<details>
<summary><code>Task CancelExportTask(CancelExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the specified export task. The task must be in the PENDING or RUNNING state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportTaskApi.CancelExportTask(new CancelExportTaskOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchExportTaskApi.Logs20140328CancelExportTask,
    });
}
catch (ApiException<CancelExportTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExportTaskApi.CancelExportTaskAsResult(new CancelExportTaskOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchExportTaskApi.Logs20140328CancelExportTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelExportTaskOperationRequest](src/AmazonCloudwatch/Requests/ExportTaskApi/CancelExportTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CancelExportTaskError](src/AmazonCloudwatch/Errors/CancelExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelExportTaskError&gt;&gt; CancelExportTaskAsResult(CancelExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateExportTask(CreateExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an export task so that you can efficiently export data from a log group to an Amazon S3 bucket. When you perform a CreateExportTask operation, you must use credentials that have permission to write to the S3 bucket that you specify as the destination. Exporting log data to S3 buckets that are encrypted by KMS is supported. Exporting log data to Amazon S3 buckets that have S3 Object Lock enabled with a retention period is also supported. Exporting to S3 buckets that are encrypted with AES-256 is supported. This is an asynchronous call. If all the required information is provided, this operation initiates an export task and responds with the ID of the task. After the task has started, you can use DescribeExportTasks to get the status of the export task. Each account can only have one active (RUNNING or PENDING) export task at a time. To cancel an export task, use CancelExportTask. You can export logs from multiple log groups or multiple time ranges to the same S3 bucket. To separate log data for each export task, specify a prefix to be used as the Amazon S3 key prefix for all exported objects. We recommend that you don't regularly export to Amazon S3 as a way to continuously

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportTaskApi.CreateExportTask(new CreateExportTaskOperationRequest
    {
        XAmzTarget = XAmzTargetCreateExportTask.Logs20140328CreateExportTask,
    });
}
catch (ApiException<CreateExportTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExportTaskApi.CreateExportTaskAsResult(new CreateExportTaskOperationRequest
{
    XAmzTarget = XAmzTargetCreateExportTask.Logs20140328CreateExportTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateExportTaskOperationRequest](src/AmazonCloudwatch/Requests/ExportTaskApi/CreateExportTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateExportTaskError](src/AmazonCloudwatch/Errors/CreateExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateExportTaskError&gt;&gt; CreateExportTaskAsResult(CreateExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeExportTasks(DescribeExportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the specified export tasks. You can list all your export tasks or filter the results based on task ID or task status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExportTaskApi.DescribeExportTasks(new DescribeExportTasksOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeExportTasks.Logs20140328DescribeExportTasks,
    });
}
catch (ApiException<DescribeExportTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExportTaskApi.DescribeExportTasksAsResult(new DescribeExportTasksOperationRequest
{
    XAmzTarget = XAmzTargetDescribeExportTasks.Logs20140328DescribeExportTasks,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExportTasksOperationRequest](src/AmazonCloudwatch/Requests/ExportTaskApi/DescribeExportTasksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeExportTasksError](src/AmazonCloudwatch/Errors/DescribeExportTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeExportTasksError&gt;&gt; DescribeExportTasksAsResult(DescribeExportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GroupApi

> Source: [GroupApi](src/AmazonCloudwatch/Api/GroupApi.cs)

<details>
<summary><code>Task&lt;CreateGroupResponse&gt; CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a group which you can use to associate canaries with each other, including cross-Region canaries. Using groups can help you with managing and automating your canaries, and you can also view aggregated run results and statistics for all canaries in a group. Groups are global resources. When you create a group, it is replicated across Amazon Web Services Regions, and you can view it and add canaries to it from any Region. Although the group ARN format reflects the Region name where it was created, a group is not constrained to any Region. This means that you can put canaries from multiple Regions into the same group, and then use that group to view and manage all of those canaries in a single view. Groups are supported in all Regions except the Regions that are disabled by default. For more information about these Regions, see Enabling a Region. Each group can contain as many as 10 canaries. You can have as many as 20 groups in your account. Any single canary can be a member of up to 10 groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupApi.CreateGroup(new CreateGroupRequest());
    // TODO: Handle 'response' of type CreateGroupResponse
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupApi.CreateGroupAsResult(new CreateGroupRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupRequest](src/AmazonCloudwatch/Requests/GroupApi/CreateGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateGroupResponse](src/AmazonCloudwatch/Models/CreateGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/AmazonCloudwatch/Errors/CreateGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateGroupResponse, CreateGroupError&gt;&gt; CreateGroupAsResult(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGroup(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a group. The group doesn't need to be empty to be deleted. If there are canaries in the group, they are not deleted when you delete the group. Groups are a global resource that appear in all Regions, but the request to delete a group must be made from its home Region. You can find the home Region of a group within its ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupApi.DeleteGroup(new DeleteGroupRequest
    {
        GroupIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGroupError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupApi.DeleteGroupAsResult(new DeleteGroupRequest
{
    GroupIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupRequest](src/AmazonCloudwatch/Requests/GroupApi/DeleteGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupError](src/AmazonCloudwatch/Errors/DeleteGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteGroupError&gt;&gt; DeleteGroupAsResult(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetGroupResponse&gt; GetGroup(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one group. Groups are a global resource, so you can use this operation from any Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupApi.GetGroup(new GetGroupRequest { GroupIdentifier = "some example string" });
    // TODO: Handle 'response' of type GetGroupResponse
}
catch (ApiException<GetGroupError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupApi.GetGroupAsResult(new GetGroupRequest { GroupIdentifier = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetGroupResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupRequest](src/AmazonCloudwatch/Requests/GroupApi/GetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetGroupResponse](src/AmazonCloudwatch/Models/GetGroupResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetGroupError](src/AmazonCloudwatch/Errors/GetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetGroupResponse, GetGroupError&gt;&gt; GetGroupAsResult(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssociatedGroupsResponse&gt; ListAssociatedGroups(ListAssociatedGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the groups that the specified canary is associated with. The canary that you specify must be in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupApi.ListAssociatedGroups(new ListAssociatedGroupsRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListAssociatedGroupsResponse
}
catch (ApiException<ListAssociatedGroupsError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupApi.ListAssociatedGroupsAsResult(new ListAssociatedGroupsRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssociatedGroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssociatedGroupsRequest](src/AmazonCloudwatch/Requests/GroupApi/ListAssociatedGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssociatedGroupsResponse](src/AmazonCloudwatch/Models/ListAssociatedGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAssociatedGroupsError](src/AmazonCloudwatch/Errors/ListAssociatedGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssociatedGroupsResponse, ListAssociatedGroupsError&gt;&gt; ListAssociatedGroupsAsResult(ListAssociatedGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupsResponse&gt; ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all groups in the account, displaying their names, unique IDs, and ARNs. The groups from all Regions are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.GroupApi.ListGroups(new ListGroupsRequest());
    // TODO: Handle 'response' of type ListGroupsResponse
}
catch (ApiException<ListGroupsError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GroupApi.ListGroupsAsResult(new ListGroupsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsRequest](src/AmazonCloudwatch/Requests/GroupApi/ListGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupsResponse](src/AmazonCloudwatch/Models/ListGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListGroupsError](src/AmazonCloudwatch/Errors/ListGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupsResponse, ListGroupsError&gt;&gt; ListGroupsAsResult(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ImportTask

> Source: [ImportTask](src/AmazonCloudwatch/Api/ImportTask.cs)

<details>
<summary><code>Task CancelImportTask(CancelImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an active import task and stops importing data from the CloudTrail Lake Event Data Store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ImportTask.CancelImportTask(new CancelImportTaskOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchImportTaskApi.Logs20140328CancelImportTask,
    });
}
catch (ApiException<CancelImportTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ImportTask.CancelImportTaskAsResult(new CancelImportTaskOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchImportTaskApi.Logs20140328CancelImportTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelImportTaskOperationRequest](src/AmazonCloudwatch/Requests/ImportTask/CancelImportTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CancelImportTaskError](src/AmazonCloudwatch/Errors/CancelImportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CancelImportTaskError&gt;&gt; CancelImportTaskAsResult(CancelImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateImportTask(CreateImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an import from a data source to CloudWatch Log and creates a managed log group as the destination for the imported data. Currently, CloudTrail Event Data Store is the only supported data source. The import task must satisfy the following constraints: The specified source must be in an ACTIVE state. The API caller must have permissions to access the data in the provided source and to perform iam:PassRole on the provided import role which has the same permissions, as described below. The provided IAM role must trust the "cloudtrail.amazonaws.com" principal and have the following permissions: cloudtrail:GetEventDataStoreData logs:CreateLogGroup logs:CreateLogStream logs:PutResourcePolicy (If source has an associated Amazon Web Services KMS Key) kms:Decrypt (If source has an associated Amazon Web Services KMS Key) kms:GenerateDataKey Example IAM policy for provided import role: [ { "Effect": "Allow", "Action": "iam:PassRole", "Resource": "arn:aws:iam::123456789012:role/apiCallerCredentials", "Condition": { "StringLike": { "iam:AssociatedResourceARN": "arn:aws:logs:us-east-1:123456789012:log-group:aws/cloudtrail/f1d45bff-d0e3-4868-b5d9-2eb678aa32fb:*" } } }, { "Effect": "Allow",

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ImportTask.CreateImportTask(new CreateImportTaskOperationRequest
    {
        XAmzTarget = XAmzTargetCreateImportTask.Logs20140328CreateImportTask,
    });
}
catch (ApiException<CreateImportTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ImportTask.CreateImportTaskAsResult(new CreateImportTaskOperationRequest
{
    XAmzTarget = XAmzTargetCreateImportTask.Logs20140328CreateImportTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateImportTaskOperationRequest](src/AmazonCloudwatch/Requests/ImportTask/CreateImportTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateImportTaskError](src/AmazonCloudwatch/Errors/CreateImportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateImportTaskError&gt;&gt; CreateImportTaskAsResult(CreateImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeImportTasks(DescribeImportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists and describes import tasks, with optional filtering by import status and source ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ImportTask.DescribeImportTasks(new DescribeImportTasksOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeImportTasks.Logs20140328DescribeImportTasks,
    });
}
catch (ApiException<DescribeImportTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ImportTask.DescribeImportTasksAsResult(new DescribeImportTasksOperationRequest
{
    XAmzTarget = XAmzTargetDescribeImportTasks.Logs20140328DescribeImportTasks,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeImportTasksOperationRequest](src/AmazonCloudwatch/Requests/ImportTask/DescribeImportTasksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeImportTasksError](src/AmazonCloudwatch/Errors/DescribeImportTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeImportTasksError&gt;&gt; DescribeImportTasksAsResult(DescribeImportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IndexPolicyApi

> Source: [IndexPolicyApi](src/AmazonCloudwatch/Api/IndexPolicyApi.cs)

<details>
<summary><code>Task DeleteIndexPolicy(DeleteIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a log-group level field index policy that was applied to a single log group. The indexing of the log events that happened before you delete the policy will still be used for as many as 30 days to improve CloudWatch Logs Insights queries. If the deleted policy included facet configurations, those facets will no longer be available for interactive exploration in the CloudWatch Logs Insights console for this log group. However, facet data is retained for up to 30 days. You can't use this operation to delete an account-level index policy. Instead, use DeleteAccountPolicy. If you delete a log-group level field index policy and there is an account-level field index policy, in a few minutes the log group begins using that account-wide policy to index new incoming log events. This operation only affects log group-level policies, including any facet configurations, and preserves any data source-based account policies that may apply to the log group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexPolicyApi.DeleteIndexPolicy(new DeleteIndexPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchIndexPolicyApi.Logs20140328DeleteIndexPolicy,
    });
}
catch (ApiException<DeleteIndexPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IndexPolicyApi.DeleteIndexPolicyAsResult(new DeleteIndexPolicyOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchIndexPolicyApi.Logs20140328DeleteIndexPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIndexPolicyOperationRequest](src/AmazonCloudwatch/Requests/IndexPolicyApi/DeleteIndexPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteIndexPolicyError](src/AmazonCloudwatch/Errors/DeleteIndexPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteIndexPolicyError&gt;&gt; DeleteIndexPolicyAsResult(DeleteIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeIndexPolicies(DescribeIndexPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the field index policies of the specified log group. For more information about field index policies, see PutIndexPolicy. If a specified log group has a log-group level index policy, that policy is returned by this operation. If a specified log group doesn't have a log-group level index policy, but an account-wide index policy applies to it, that account-wide policy is returned by this operation. To find information about only account-level policies, use DescribeAccountPolicies instead.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexPolicyApi.DescribeIndexPolicies(new DescribeIndexPoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeIndexPolicies.Logs20140328DescribeIndexPolicies,
    });
}
catch (ApiException<DescribeIndexPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IndexPolicyApi.DescribeIndexPoliciesAsResult(new DescribeIndexPoliciesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeIndexPolicies.Logs20140328DescribeIndexPolicies,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIndexPoliciesOperationRequest](src/AmazonCloudwatch/Requests/IndexPolicyApi/DescribeIndexPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeIndexPoliciesError](src/AmazonCloudwatch/Errors/DescribeIndexPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeIndexPoliciesError&gt;&gt; DescribeIndexPoliciesAsResult(DescribeIndexPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutIndexPolicy(PutIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a field index policy for the specified log group. Only log groups in the Standard log class support field index policies. For more information about log classes, see Log classes. You can use field index policies to create field indexes on fields found in log events in the log group. Creating field indexes speeds up and lowers the costs for CloudWatch Logs Insights queries that reference those field indexes, because these queries attempt to skip the processing of log events that are known to not match the indexed field. Good fields to index are fields that you often need to query for and fields or values that match only a small fraction of the total log events. Common examples of indexes include request ID, session ID, userID, and instance IDs. For more information, see Create field indexes to improve query performance and reduce costs. You can configure indexed fields as facets to enable interactive exploration and filtering of your logs in the CloudWatch Logs Insights console. Facets allow you to view value distributions and counts for indexed fields without running queries. When you create a field index, you can optionally set it as a facet to enable this inter

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexPolicyApi.PutIndexPolicy(new PutIndexPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutIndexPolicy.Logs20140328PutIndexPolicy,
    });
}
catch (ApiException<PutIndexPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.IndexPolicyApi.PutIndexPolicyAsResult(new PutIndexPolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutIndexPolicy.Logs20140328PutIndexPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutIndexPolicyOperationRequest](src/AmazonCloudwatch/Requests/IndexPolicyApi/PutIndexPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutIndexPolicyError](src/AmazonCloudwatch/Errors/PutIndexPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutIndexPolicyError&gt;&gt; PutIndexPolicyAsResult(PutIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InsightRuleApi

> Source: [InsightRuleApi](src/AmazonCloudwatch/Api/InsightRuleApi.cs)

<details>
<summary><code>Task DeleteInsightRules(DeleteInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes the specified Contributor Insights rules. If you create a rule, delete it, and then re-create it with the same name, historical data from the first time the rule was created might not be available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InsightRuleApi.DeleteInsightRules(new DeleteInsightRulesRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchInsightRuleApi.GraniteServiceVersion20100801DeleteInsightRules,
    });
}
catch (ApiException<DeleteInsightRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InsightRuleApi.DeleteInsightRulesAsResult(new DeleteInsightRulesRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchInsightRuleApi.GraniteServiceVersion20100801DeleteInsightRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInsightRulesRequest](src/AmazonCloudwatch/Requests/InsightRuleApi/DeleteInsightRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteInsightRulesError](src/AmazonCloudwatch/Errors/DeleteInsightRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteInsightRulesError&gt;&gt; DeleteInsightRulesAsResult(DeleteInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeInsightRules(DescribeInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all the Contributor Insights rules in your account. For more information about Contributor Insights, see Using Contributor Insights to Analyze High-Cardinality Data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InsightRuleApi.DescribeInsightRules(new DescribeInsightRulesRequest
    {
        XAmzTarget = XAmzTargetDescribeInsightRules.GraniteServiceVersion20100801DescribeInsightRules,
    });
}
catch (ApiException<DescribeInsightRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InsightRuleApi.DescribeInsightRulesAsResult(new DescribeInsightRulesRequest
{
    XAmzTarget = XAmzTargetDescribeInsightRules.GraniteServiceVersion20100801DescribeInsightRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeInsightRulesRequest](src/AmazonCloudwatch/Requests/InsightRuleApi/DescribeInsightRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeInsightRulesError](src/AmazonCloudwatch/Errors/DescribeInsightRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeInsightRulesError&gt;&gt; DescribeInsightRulesAsResult(DescribeInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableInsightRules(DisableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the specified Contributor Insights rules. When rules are disabled, they do not analyze log groups and do not incur costs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InsightRuleApi.DisableInsightRules(new DisableInsightRulesRequest
    {
        XAmzTarget = XAmzTargetDisableInsightRules.GraniteServiceVersion20100801DisableInsightRules,
    });
}
catch (ApiException<DisableInsightRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InsightRuleApi.DisableInsightRulesAsResult(new DisableInsightRulesRequest
{
    XAmzTarget = XAmzTargetDisableInsightRules.GraniteServiceVersion20100801DisableInsightRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableInsightRulesRequest](src/AmazonCloudwatch/Requests/InsightRuleApi/DisableInsightRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DisableInsightRulesError](src/AmazonCloudwatch/Errors/DisableInsightRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableInsightRulesError&gt;&gt; DisableInsightRulesAsResult(DisableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableInsightRules(EnableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the specified Contributor Insights rules. When rules are enabled, they immediately begin analyzing log data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InsightRuleApi.EnableInsightRules(new EnableInsightRulesRequest
    {
        XAmzTarget = XAmzTargetEnableInsightRules.GraniteServiceVersion20100801EnableInsightRules,
    });
}
catch (ApiException<EnableInsightRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InsightRuleApi.EnableInsightRulesAsResult(new EnableInsightRulesRequest
{
    XAmzTarget = XAmzTargetEnableInsightRules.GraniteServiceVersion20100801EnableInsightRules,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableInsightRulesRequest](src/AmazonCloudwatch/Requests/InsightRuleApi/EnableInsightRulesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[EnableInsightRulesError](src/AmazonCloudwatch/Errors/EnableInsightRulesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableInsightRulesError&gt;&gt; EnableInsightRulesAsResult(EnableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutInsightRule(PutInsightRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Contributor Insights rule. Rules evaluate log events in a CloudWatch Logs log group, enabling you to find contributor data for the log events in that log group. For more information, see Using Contributor Insights to Analyze High-Cardinality Data. If you create a rule, delete it, and then re-create it with the same name, historical data from the first time the rule was created might not be available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.InsightRuleApi.PutInsightRule(new PutInsightRuleRequest
    {
        XAmzTarget = XAmzTargetPutInsightRule.GraniteServiceVersion20100801PutInsightRule,
    });
}
catch (ApiException<PutInsightRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InsightRuleApi.PutInsightRuleAsResult(new PutInsightRuleRequest
{
    XAmzTarget = XAmzTargetPutInsightRule.GraniteServiceVersion20100801PutInsightRule,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutInsightRuleRequest](src/AmazonCloudwatch/Requests/InsightRuleApi/PutInsightRuleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutInsightRuleError](src/AmazonCloudwatch/Errors/PutInsightRuleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutInsightRuleError&gt;&gt; PutInsightRuleAsResult(PutInsightRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Integration

> Source: [Integration](src/AmazonCloudwatch/Api/Integration.cs)

<details>
<summary><code>Task DeleteIntegration(DeleteIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the integration between CloudWatch Logs and OpenSearch Service. If your integration has active vended logs dashboards, you must specify true for the force parameter, otherwise the operation will fail. If you delete the integration by setting force to true, all your vended logs dashboards powered by OpenSearch Service will be deleted and the data that was on them will no longer be accessible.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integration.DeleteIntegration(new DeleteIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchIntegrationApi.Logs20140328DeleteIntegration,
    });
}
catch (ApiException<DeleteIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Integration.DeleteIntegrationAsResult(new DeleteIntegrationOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchIntegrationApi.Logs20140328DeleteIntegration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIntegrationOperationRequest](src/AmazonCloudwatch/Requests/Integration/DeleteIntegrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteIntegrationError](src/AmazonCloudwatch/Errors/DeleteIntegrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteIntegrationError&gt;&gt; DeleteIntegrationAsResult(DeleteIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIntegration(GetIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one integration between CloudWatch Logs and OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integration.GetIntegration(new GetIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetGetIntegration.Logs20140328GetIntegration,
    });
}
catch (ApiException<GetIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Integration.GetIntegrationAsResult(new GetIntegrationOperationRequest
{
    XAmzTarget = XAmzTargetGetIntegration.Logs20140328GetIntegration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIntegrationOperationRequest](src/AmazonCloudwatch/Requests/Integration/GetIntegrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetIntegrationError](src/AmazonCloudwatch/Errors/GetIntegrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetIntegrationError&gt;&gt; GetIntegrationAsResult(GetIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIntegrations(ListIntegrationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of integrations between CloudWatch Logs and other services in this account. Currently, only one integration can be created in an account, and this integration must be with OpenSearch Service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integration.ListIntegrations(new ListIntegrationsOperationRequest
    {
        XAmzTarget = XAmzTargetListIntegrations.Logs20140328ListIntegrations,
    });
}
catch (ApiException<ListIntegrationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Integration.ListIntegrationsAsResult(new ListIntegrationsOperationRequest
{
    XAmzTarget = XAmzTargetListIntegrations.Logs20140328ListIntegrations,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIntegrationsOperationRequest](src/AmazonCloudwatch/Requests/Integration/ListIntegrationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListIntegrationsError](src/AmazonCloudwatch/Errors/ListIntegrationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListIntegrationsError&gt;&gt; ListIntegrationsAsResult(ListIntegrationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutIntegration(PutIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an integration between CloudWatch Logs and another service in this account. Currently, only integrations with OpenSearch Service are supported, and currently you can have only one integration in your account. Integrating with OpenSearch Service makes it possible for you to create curated vended logs dashboards, powered by OpenSearch Service analytics. For more information, see Vended log dashboards powered by Amazon OpenSearch Service. You can use this operation only to create a new integration. You can't modify an existing integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Integration.PutIntegration(new PutIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetPutIntegration.Logs20140328PutIntegration,
    });
}
catch (ApiException<PutIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Integration.PutIntegrationAsResult(new PutIntegrationOperationRequest
{
    XAmzTarget = XAmzTargetPutIntegration.Logs20140328PutIntegration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutIntegrationOperationRequest](src/AmazonCloudwatch/Requests/Integration/PutIntegrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutIntegrationError](src/AmazonCloudwatch/Errors/PutIntegrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutIntegrationError&gt;&gt; PutIntegrationAsResult(PutIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LogAnomalyDetector

> Source: [LogAnomalyDetector](src/AmazonCloudwatch/Api/LogAnomalyDetector.cs)

<details>
<summary><code>Task CreateLogAnomalyDetector(CreateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an anomaly detector that regularly scans one or more log groups and look for patterns and anomalies in the logs. An anomaly detector can help surface issues by automatically discovering anomalies in your log event traffic. An anomaly detector uses machine learning algorithms to scan log events and find patterns. A pattern is a shared text structure that recurs among your log fields. Patterns provide a useful tool for analyzing large sets of logs because a large number of log events can often be compressed into a few patterns. The anomaly detector uses pattern recognition to find anomalies, which are unusual log events. It uses the evaluationFrequency to compare current log events and patterns with trained baselines. Fields within a pattern are called tokens. Fields that vary within a pattern, such as a request ID or timestamp, are referred to as dynamic tokens and represented by . The following is an example of a pattern: [INFO] Request time: ms This pattern represents log events like [INFO] Request time: 327 ms and other similar log events that differ only by the number, in this csse 327. When the pattern is displayed, the different numbers are replaced by Any parts of log

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogAnomalyDetector.CreateLogAnomalyDetector(new CreateLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi.Logs20140328CreateLogAnomalyDetector,
    });
}
catch (ApiException<CreateLogAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogAnomalyDetector.CreateLogAnomalyDetectorAsResult(
    new CreateLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi.Logs20140328CreateLogAnomalyDetector,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLogAnomalyDetectorOperationRequest](src/AmazonCloudwatch/Requests/LogAnomalyDetector/CreateLogAnomalyDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateLogAnomalyDetectorError](src/AmazonCloudwatch/Errors/CreateLogAnomalyDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLogAnomalyDetectorError&gt;&gt; CreateLogAnomalyDetectorAsResult(CreateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLogAnomalyDetector(DeleteLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified CloudWatch Logs anomaly detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogAnomalyDetector.DeleteLogAnomalyDetector(new DeleteLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLogAnomalyDetector.Logs20140328DeleteLogAnomalyDetector,
    });
}
catch (ApiException<DeleteLogAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogAnomalyDetector.DeleteLogAnomalyDetectorAsResult(
    new DeleteLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLogAnomalyDetector.Logs20140328DeleteLogAnomalyDetector,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLogAnomalyDetectorOperationRequest](src/AmazonCloudwatch/Requests/LogAnomalyDetector/DeleteLogAnomalyDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteLogAnomalyDetectorError](src/AmazonCloudwatch/Errors/DeleteLogAnomalyDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLogAnomalyDetectorError&gt;&gt; DeleteLogAnomalyDetectorAsResult(DeleteLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogAnomalyDetector(GetLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves information about the log anomaly detector that you specify. The KMS key ARN detected is valid.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogAnomalyDetector.GetLogAnomalyDetector(new GetLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetGetLogAnomalyDetector.Logs20140328GetLogAnomalyDetector,
    });
}
catch (ApiException<GetLogAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogAnomalyDetector.GetLogAnomalyDetectorAsResult(new GetLogAnomalyDetectorOperationRequest
{
    XAmzTarget = XAmzTargetGetLogAnomalyDetector.Logs20140328GetLogAnomalyDetector,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogAnomalyDetectorOperationRequest](src/AmazonCloudwatch/Requests/LogAnomalyDetector/GetLogAnomalyDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLogAnomalyDetectorError](src/AmazonCloudwatch/Errors/GetLogAnomalyDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLogAnomalyDetectorError&gt;&gt; GetLogAnomalyDetectorAsResult(GetLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLogAnomalyDetectors(ListLogAnomalyDetectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of the log anomaly detectors in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogAnomalyDetector.ListLogAnomalyDetectors(new ListLogAnomalyDetectorsOperationRequest
    {
        XAmzTarget = XAmzTargetListLogAnomalyDetectors.Logs20140328ListLogAnomalyDetectors,
    });
}
catch (ApiException<ListLogAnomalyDetectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogAnomalyDetector.ListLogAnomalyDetectorsAsResult(new ListLogAnomalyDetectorsOperationRequest
{
    XAmzTarget = XAmzTargetListLogAnomalyDetectors.Logs20140328ListLogAnomalyDetectors,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLogAnomalyDetectorsOperationRequest](src/AmazonCloudwatch/Requests/LogAnomalyDetector/ListLogAnomalyDetectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListLogAnomalyDetectorsError](src/AmazonCloudwatch/Errors/ListLogAnomalyDetectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListLogAnomalyDetectorsError&gt;&gt; ListLogAnomalyDetectorsAsResult(ListLogAnomalyDetectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLogAnomalyDetector(UpdateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing log anomaly detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogAnomalyDetector.UpdateLogAnomalyDetector(new UpdateLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLogAnomalyDetector.Logs20140328UpdateLogAnomalyDetector,
    });
}
catch (ApiException<UpdateLogAnomalyDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogAnomalyDetector.UpdateLogAnomalyDetectorAsResult(
    new UpdateLogAnomalyDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLogAnomalyDetector.Logs20140328UpdateLogAnomalyDetector,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLogAnomalyDetectorOperationRequest](src/AmazonCloudwatch/Requests/LogAnomalyDetector/UpdateLogAnomalyDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateLogAnomalyDetectorError](src/AmazonCloudwatch/Errors/UpdateLogAnomalyDetectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateLogAnomalyDetectorError&gt;&gt; UpdateLogAnomalyDetectorAsResult(UpdateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LogGroupApi

> Source: [LogGroupApi](src/AmazonCloudwatch/Api/LogGroupApi.cs)

<details>
<summary><code>Task CreateLogGroup(CreateLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a log group with the specified name. You can create up to 1,000,000 log groups per Region per account. You must use the following guidelines when naming a log group: Log group names must be unique within a Region for an Amazon Web Services account. Log group names can be between 1 and 512 characters long. Log group names consist of the following characters: a-z, A-Z, 0-9, '_' (underscore), '-' (hyphen), '/' (forward slash), '.' (period), and '#' (number sign) Log group names can't start with the string aws/ When you create a log group, by default the log events in the log group do not expire. To set a retention policy so that events expire and are deleted after a specified time, use PutRetentionPolicy. If you associate an KMS key with the log group, ingested data is encrypted using the KMS key. This association is stored as long as the data encrypted with the KMS key is still within CloudWatch Logs. This enables CloudWatch Logs to decrypt this data whenever it is requested. If you attempt to associate a KMS key with the log group but the KMS key does not exist or the KMS key is disabled, you receive an InvalidParameterException error. CloudWatch Logs supports only symmetric

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.CreateLogGroup(new CreateLogGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchLogGroupApi.Logs20140328CreateLogGroup,
    });
}
catch (ApiException<CreateLogGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.CreateLogGroupAsResult(new CreateLogGroupOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchLogGroupApi.Logs20140328CreateLogGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLogGroupOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/CreateLogGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateLogGroupError](src/AmazonCloudwatch/Errors/CreateLogGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLogGroupError&gt;&gt; CreateLogGroupAsResult(CreateLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLogGroup(DeleteLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified log group and permanently deletes all the archived log events associated with the log group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.DeleteLogGroup(new DeleteLogGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLogGroup.Logs20140328DeleteLogGroup,
    });
}
catch (ApiException<DeleteLogGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.DeleteLogGroupAsResult(new DeleteLogGroupOperationRequest
{
    XAmzTarget = XAmzTargetDeleteLogGroup.Logs20140328DeleteLogGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLogGroupOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/DeleteLogGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteLogGroupError](src/AmazonCloudwatch/Errors/DeleteLogGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLogGroupError&gt;&gt; DeleteLogGroupAsResult(DeleteLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLogGroups(DescribeLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about log groups, including data sources that ingest into each log group. You can return all your log groups or filter the results by prefix. The results are ASCII-sorted by log group name. If an account-level retention policy applies to a log group, retentionInDays shows the retention period from that policy, and retentionPolicyName shows the name of the policy. CloudWatch Logs doesn't support IAM policies that control access to the DescribeLogGroups action by using the aws:ResourceTag/key-name condition key. Other CloudWatch Logs actions do support the use of the aws:ResourceTag/key-name condition key to control access. For more information about using tags to control access, see Controlling access to Amazon Web Services resources using tags. If you are using CloudWatch cross-account observability, you can use this operation in a monitoring account and view data from the linked source accounts. For more information, see CloudWatch cross-account observability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.DescribeLogGroups(new DescribeLogGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLogGroups.Logs20140328DescribeLogGroups,
    });
}
catch (ApiException<DescribeLogGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.DescribeLogGroupsAsResult(new DescribeLogGroupsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLogGroups.Logs20140328DescribeLogGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLogGroupsOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/DescribeLogGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeLogGroupsError](src/AmazonCloudwatch/Errors/DescribeLogGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLogGroupsError&gt;&gt; DescribeLogGroupsAsResult(DescribeLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLogGroups(ListLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of log groups in the Region in your account. If you are performing this action in a monitoring account, you can choose to also return log groups from source accounts that are linked to the monitoring account. For more information about using cross-account observability to set up monitoring accounts and source accounts, see CloudWatch cross-account observability. You can optionally filter the results by log group class, log group name pattern, field indexes, data sources, field index names, or log group tags. If you specify more than one filter type, the results include log groups that satisfy all filters. This operation is paginated. By default, your first use of this operation returns 50 results, and includes a token to use in a subsequent operation to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.ListLogGroups(new ListLogGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetListLogGroups.Logs20140328ListLogGroups,
    });
}
catch (ApiException<ListLogGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.ListLogGroupsAsResult(new ListLogGroupsOperationRequest
{
    XAmzTarget = XAmzTargetListLogGroups.Logs20140328ListLogGroups,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLogGroupsOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/ListLogGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListLogGroupsError](src/AmazonCloudwatch/Errors/ListLogGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListLogGroupsError&gt;&gt; ListLogGroupsAsResult(ListLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLogGroupsForQuery(ListLogGroupsForQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the log groups that were analyzed during a single CloudWatch Logs Insights query. This can be useful for queries that use log group name prefixes or the filterIndex command, because the log groups are dynamically selected in these cases. For more information about field indexes, see Create field indexes to improve query performance and reduce costs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.ListLogGroupsForQuery(new ListLogGroupsForQueryOperationRequest
    {
        XAmzTarget = XAmzTargetListLogGroupsForQuery.Logs20140328ListLogGroupsForQuery,
    });
}
catch (ApiException<ListLogGroupsForQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.ListLogGroupsForQueryAsResult(new ListLogGroupsForQueryOperationRequest
{
    XAmzTarget = XAmzTargetListLogGroupsForQuery.Logs20140328ListLogGroupsForQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLogGroupsForQueryOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/ListLogGroupsForQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListLogGroupsForQueryError](src/AmazonCloudwatch/Errors/ListLogGroupsForQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListLogGroupsForQueryError&gt;&gt; ListLogGroupsForQueryAsResult(ListLogGroupsForQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagLogGroup(TagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The TagLogGroup operation is on the path to deprecation. We recommend that you use TagResource instead. Adds or updates the specified tags for the specified log group. To list the tags for a log group, use ListTagsForResource. To remove tags, use UntagResource. For more information about tags, see Tag Log Groups in Amazon CloudWatch Logs in the Amazon CloudWatch Logs User Guide. CloudWatch Logs doesn't support IAM policies that prevent users from assigning specified tags to log groups using the aws:Resource/key-name or aws:TagKeys condition keys. For more information about using tags to control access, see Controlling access to Amazon Web Services resources using tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.TagLogGroup(new TagLogGroupOperationRequest
    {
        XAmzTarget = XAmzTargetTagLogGroup.Logs20140328TagLogGroup,
    });
}
catch (ApiException<TagLogGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.TagLogGroupAsResult(new TagLogGroupOperationRequest
{
    XAmzTarget = XAmzTargetTagLogGroup.Logs20140328TagLogGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagLogGroupOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/TagLogGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TagLogGroupError](src/AmazonCloudwatch/Errors/TagLogGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagLogGroupError&gt;&gt; TagLogGroupAsResult(TagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagLogGroup(UntagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The UntagLogGroup operation is on the path to deprecation. We recommend that you use UntagResource instead. Removes the specified tags from the specified log group. To list the tags for a log group, use ListTagsForResource. To add tags, use TagResource. When using IAM policies to control tag management for CloudWatch Logs log groups, the condition keys aws:Resource/key-name and aws:TagKeys cannot be used to restrict which tags users can assign.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogGroupApi.UntagLogGroup(new UntagLogGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUntagLogGroup.Logs20140328UntagLogGroup,
    });
}
catch (ApiException<UntagLogGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogGroupApi.UntagLogGroupAsResult(new UntagLogGroupOperationRequest
{
    XAmzTarget = XAmzTargetUntagLogGroup.Logs20140328UntagLogGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagLogGroupOperationRequest](src/AmazonCloudwatch/Requests/LogGroupApi/UntagLogGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UntagLogGroupError](src/AmazonCloudwatch/Errors/UntagLogGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagLogGroupError&gt;&gt; UntagLogGroupAsResult(UntagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LogPatternApi

> Source: [LogPatternApi](src/AmazonCloudwatch/Api/LogPatternApi.cs)

<details>
<summary><code>Task CreateLogPattern(CreateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds an log pattern to a LogPatternSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogPatternApi.CreateLogPattern(new CreateLogPatternOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchLogPatternApi.Ec2WindowsBarleyServiceCreateLogPattern,
    });
}
catch (ApiException<CreateLogPatternError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogPatternApi.CreateLogPatternAsResult(new CreateLogPatternOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchLogPatternApi.Ec2WindowsBarleyServiceCreateLogPattern,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLogPatternOperationRequest](src/AmazonCloudwatch/Requests/LogPatternApi/CreateLogPatternOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateLogPatternError](src/AmazonCloudwatch/Errors/CreateLogPatternError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLogPatternError&gt;&gt; CreateLogPatternAsResult(CreateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLogPattern(DeleteLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified log pattern from a LogPatternSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogPatternApi.DeleteLogPattern(new DeleteLogPatternOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLogPattern.Ec2WindowsBarleyServiceDeleteLogPattern,
    });
}
catch (ApiException<DeleteLogPatternError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogPatternApi.DeleteLogPatternAsResult(new DeleteLogPatternOperationRequest
{
    XAmzTarget = XAmzTargetDeleteLogPattern.Ec2WindowsBarleyServiceDeleteLogPattern,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLogPatternOperationRequest](src/AmazonCloudwatch/Requests/LogPatternApi/DeleteLogPatternOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteLogPatternError](src/AmazonCloudwatch/Errors/DeleteLogPatternError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLogPatternError&gt;&gt; DeleteLogPatternAsResult(DeleteLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLogPattern(DescribeLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe a specific log pattern from a LogPatternSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogPatternApi.DescribeLogPattern(new DescribeLogPatternOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLogPattern.Ec2WindowsBarleyServiceDescribeLogPattern,
    });
}
catch (ApiException<DescribeLogPatternError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogPatternApi.DescribeLogPatternAsResult(new DescribeLogPatternOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLogPattern.Ec2WindowsBarleyServiceDescribeLogPattern,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLogPatternOperationRequest](src/AmazonCloudwatch/Requests/LogPatternApi/DescribeLogPatternOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeLogPatternError](src/AmazonCloudwatch/Errors/DescribeLogPatternError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLogPatternError&gt;&gt; DescribeLogPatternAsResult(DescribeLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLogPatterns(ListLogPatternsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the log patterns in the specific log LogPatternSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogPatternApi.ListLogPatterns(new ListLogPatternsOperationRequest
    {
        XAmzTarget = XAmzTargetListLogPatterns.Ec2WindowsBarleyServiceListLogPatterns,
    });
}
catch (ApiException<ListLogPatternsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogPatternApi.ListLogPatternsAsResult(new ListLogPatternsOperationRequest
{
    XAmzTarget = XAmzTargetListLogPatterns.Ec2WindowsBarleyServiceListLogPatterns,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLogPatternsOperationRequest](src/AmazonCloudwatch/Requests/LogPatternApi/ListLogPatternsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListLogPatternsError](src/AmazonCloudwatch/Errors/ListLogPatternsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListLogPatternsError&gt;&gt; ListLogPatternsAsResult(ListLogPatternsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLogPattern(UpdateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a log pattern to a LogPatternSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogPatternApi.UpdateLogPattern(new UpdateLogPatternOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLogPattern.Ec2WindowsBarleyServiceUpdateLogPattern,
    });
}
catch (ApiException<UpdateLogPatternError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogPatternApi.UpdateLogPatternAsResult(new UpdateLogPatternOperationRequest
{
    XAmzTarget = XAmzTargetUpdateLogPattern.Ec2WindowsBarleyServiceUpdateLogPattern,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLogPatternOperationRequest](src/AmazonCloudwatch/Requests/LogPatternApi/UpdateLogPatternOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateLogPatternError](src/AmazonCloudwatch/Errors/UpdateLogPatternError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateLogPatternError&gt;&gt; UpdateLogPatternAsResult(UpdateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LogStreamApi

> Source: [LogStreamApi](src/AmazonCloudwatch/Api/LogStreamApi.cs)

<details>
<summary><code>Task CreateLogStream(CreateLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a log stream for the specified log group. A log stream is a sequence of log events that originate from a single source, such as an application instance or a resource that is being monitored. There is no limit on the number of log streams that you can create for a log group. There is a limit of 50 TPS on CreateLogStream operations, after which transactions are throttled. You must use the following guidelines when naming a log stream: Log stream names must be unique within the log group. Log stream names can be between 1 and 512 characters long. Don't use ':' (colon) or '*' (asterisk) characters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogStreamApi.CreateLogStream(new CreateLogStreamOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchLogStreamApi.Logs20140328CreateLogStream,
    });
}
catch (ApiException<CreateLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogStreamApi.CreateLogStreamAsResult(new CreateLogStreamOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchLogStreamApi.Logs20140328CreateLogStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLogStreamOperationRequest](src/AmazonCloudwatch/Requests/LogStreamApi/CreateLogStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateLogStreamError](src/AmazonCloudwatch/Errors/CreateLogStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLogStreamError&gt;&gt; CreateLogStreamAsResult(CreateLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLogStream(DeleteLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified log stream and permanently deletes all the archived log events associated with the log stream.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogStreamApi.DeleteLogStream(new DeleteLogStreamOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLogStream.Logs20140328DeleteLogStream,
    });
}
catch (ApiException<DeleteLogStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogStreamApi.DeleteLogStreamAsResult(new DeleteLogStreamOperationRequest
{
    XAmzTarget = XAmzTargetDeleteLogStream.Logs20140328DeleteLogStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLogStreamOperationRequest](src/AmazonCloudwatch/Requests/LogStreamApi/DeleteLogStreamOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteLogStreamError](src/AmazonCloudwatch/Errors/DeleteLogStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLogStreamError&gt;&gt; DeleteLogStreamAsResult(DeleteLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLogStreams(DescribeLogStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the log streams for the specified log group. You can list all the log streams or filter the results by prefix. You can also control how the results are ordered. You can specify the log group to search by using either logGroupIdentifier or logGroupName. You must include one of these two parameters, but you can't include both. This operation has a limit of 25 transactions per second, after which transactions are throttled. If you are using CloudWatch cross-account observability, you can use this operation in a monitoring account and view data from the linked source accounts. For more information, see CloudWatch cross-account observability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LogStreamApi.DescribeLogStreams(new DescribeLogStreamsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLogStreams.Logs20140328DescribeLogStreams,
    });
}
catch (ApiException<DescribeLogStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LogStreamApi.DescribeLogStreamsAsResult(new DescribeLogStreamsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLogStreams.Logs20140328DescribeLogStreams,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLogStreamsOperationRequest](src/AmazonCloudwatch/Requests/LogStreamApi/DescribeLogStreamsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeLogStreamsError](src/AmazonCloudwatch/Errors/DescribeLogStreamsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLogStreamsError&gt;&gt; DescribeLogStreamsAsResult(DescribeLogStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## LookupTableApi

> Source: [LookupTableApi](src/AmazonCloudwatch/Api/LookupTableApi.cs)

<details>
<summary><code>Task CreateLookupTable(CreateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a lookup table by uploading CSV data or from CloudWatch Logs query results. You can use lookup tables to enrich log data in CloudWatch Logs queries with reference data such as user details, application names, or error descriptions. The table name must be unique within your account and Region. You must specify either tableBody or queryId, but not both. If you use tableBody, the CSV content must include a header row with column names, use UTF-8 encoding, and not exceed 10 MB.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LookupTableApi.CreateLookupTable(new CreateLookupTableOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchLookupTableApi.Logs20140328CreateLookupTable,
    });
}
catch (ApiException<CreateLookupTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LookupTableApi.CreateLookupTableAsResult(new CreateLookupTableOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchLookupTableApi.Logs20140328CreateLookupTable,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLookupTableOperationRequest](src/AmazonCloudwatch/Requests/LookupTableApi/CreateLookupTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateLookupTableError](src/AmazonCloudwatch/Errors/CreateLookupTableError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateLookupTableError&gt;&gt; CreateLookupTableAsResult(CreateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteLookupTable(DeleteLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a lookup table permanently. This operation cannot be undone. Queries that reference a deleted table will return an error. Before deleting a lookup table, review any saved queries or dashboards that may reference it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LookupTableApi.DeleteLookupTable(new DeleteLookupTableOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteLookupTable.Logs20140328DeleteLookupTable,
    });
}
catch (ApiException<DeleteLookupTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LookupTableApi.DeleteLookupTableAsResult(new DeleteLookupTableOperationRequest
{
    XAmzTarget = XAmzTargetDeleteLookupTable.Logs20140328DeleteLookupTable,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLookupTableOperationRequest](src/AmazonCloudwatch/Requests/LookupTableApi/DeleteLookupTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteLookupTableError](src/AmazonCloudwatch/Errors/DeleteLookupTableError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteLookupTableError&gt;&gt; DeleteLookupTableAsResult(DeleteLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeLookupTables(DescribeLookupTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves metadata about lookup tables in your account. You can optionally filter the results by table name prefix. Results are sorted by table name in ascending order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LookupTableApi.DescribeLookupTables(new DescribeLookupTablesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeLookupTables.Logs20140328DescribeLookupTables,
    });
}
catch (ApiException<DescribeLookupTablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LookupTableApi.DescribeLookupTablesAsResult(new DescribeLookupTablesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeLookupTables.Logs20140328DescribeLookupTables,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLookupTablesOperationRequest](src/AmazonCloudwatch/Requests/LookupTableApi/DescribeLookupTablesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeLookupTablesError](src/AmazonCloudwatch/Errors/DescribeLookupTablesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeLookupTablesError&gt;&gt; DescribeLookupTablesAsResult(DescribeLookupTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLookupTable(GetLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the full content of a lookup table, including the CSV data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LookupTableApi.GetLookupTable(new GetLookupTableOperationRequest
    {
        XAmzTarget = XAmzTargetGetLookupTable.Logs20140328GetLookupTable,
    });
}
catch (ApiException<GetLookupTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LookupTableApi.GetLookupTableAsResult(new GetLookupTableOperationRequest
{
    XAmzTarget = XAmzTargetGetLookupTable.Logs20140328GetLookupTable,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLookupTableOperationRequest](src/AmazonCloudwatch/Requests/LookupTableApi/GetLookupTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLookupTableError](src/AmazonCloudwatch/Errors/GetLookupTableError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLookupTableError&gt;&gt; GetLookupTableAsResult(GetLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateLookupTable(UpdateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing lookup table by replacing all of its content with new CSV data or CloudWatch Logs query results. After the update completes, queries that use this table use the new data. This is a full replacement operation. All existing content is replaced. You must specify either tableBody or queryId, but not both.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.LookupTableApi.UpdateLookupTable(new UpdateLookupTableOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateLookupTable.Logs20140328UpdateLookupTable,
    });
}
catch (ApiException<UpdateLookupTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.LookupTableApi.UpdateLookupTableAsResult(new UpdateLookupTableOperationRequest
{
    XAmzTarget = XAmzTargetUpdateLookupTable.Logs20140328UpdateLookupTable,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLookupTableOperationRequest](src/AmazonCloudwatch/Requests/LookupTableApi/UpdateLookupTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateLookupTableError](src/AmazonCloudwatch/Errors/UpdateLookupTableError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateLookupTableError&gt;&gt; UpdateLookupTableAsResult(UpdateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetricFilterApi

> Source: [MetricFilterApi](src/AmazonCloudwatch/Api/MetricFilterApi.cs)

<details>
<summary><code>Task DeleteMetricFilter(DeleteMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified metric filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricFilterApi.DeleteMetricFilter(new DeleteMetricFilterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchMetricFilterApi.Logs20140328DeleteMetricFilter,
    });
}
catch (ApiException<DeleteMetricFilterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricFilterApi.DeleteMetricFilterAsResult(new DeleteMetricFilterOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchMetricFilterApi.Logs20140328DeleteMetricFilter,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMetricFilterOperationRequest](src/AmazonCloudwatch/Requests/MetricFilterApi/DeleteMetricFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteMetricFilterError](src/AmazonCloudwatch/Errors/DeleteMetricFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteMetricFilterError&gt;&gt; DeleteMetricFilterAsResult(DeleteMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeMetricFilters(DescribeMetricFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the specified metric filters. You can list all of the metric filters or filter the results by log name, prefix, metric name, or metric namespace. The results are ASCII-sorted by filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricFilterApi.DescribeMetricFilters(new DescribeMetricFiltersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeMetricFilters.Logs20140328DescribeMetricFilters,
    });
}
catch (ApiException<DescribeMetricFiltersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricFilterApi.DescribeMetricFiltersAsResult(new DescribeMetricFiltersOperationRequest
{
    XAmzTarget = XAmzTargetDescribeMetricFilters.Logs20140328DescribeMetricFilters,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMetricFiltersOperationRequest](src/AmazonCloudwatch/Requests/MetricFilterApi/DescribeMetricFiltersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeMetricFiltersError](src/AmazonCloudwatch/Errors/DescribeMetricFiltersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeMetricFiltersError&gt;&gt; DescribeMetricFiltersAsResult(DescribeMetricFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutMetricFilter(PutMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a metric filter and associates it with the specified log group. With metric filters, you can configure rules to extract metric data from log events ingested through PutLogEvents. The maximum number of metric filters that can be associated with a log group is 100. Using regular expressions in filter patterns is supported. For these filters, there is a quota of two regular expression patterns within a single filter pattern. There is also a quota of five regular expression patterns per log group. For more information about using regular expressions in filter patterns, see Filter pattern syntax for metric filters, subscription filters, filter log events, and Live Tail. When you create a metric filter, you can also optionally assign a unit and dimensions to the metric that is created. Metrics extracted from log events are charged as custom metrics. To prevent unexpected high charges, do not specify high-cardinality fields such as IPAddress or requestID as dimensions. Each different value found for a dimension is treated as a separate metric and accrues charges as a separate custom metric. CloudWatch Logs might disable a metric filter if it generates 1,000 different na

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricFilterApi.PutMetricFilter(new PutMetricFilterOperationRequest
    {
        XAmzTarget = XAmzTargetPutMetricFilter.Logs20140328PutMetricFilter,
    });
}
catch (ApiException<PutMetricFilterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricFilterApi.PutMetricFilterAsResult(new PutMetricFilterOperationRequest
{
    XAmzTarget = XAmzTargetPutMetricFilter.Logs20140328PutMetricFilter,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetricFilterOperationRequest](src/AmazonCloudwatch/Requests/MetricFilterApi/PutMetricFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutMetricFilterError](src/AmazonCloudwatch/Errors/PutMetricFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutMetricFilterError&gt;&gt; PutMetricFilterAsResult(PutMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestMetricFilter(TestMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests the filter pattern of a metric filter against a sample of log event messages. You can use this operation to validate the correctness of a metric filter pattern.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricFilterApi.TestMetricFilter(new TestMetricFilterOperationRequest
    {
        XAmzTarget = XAmzTargetTestMetricFilter.Logs20140328TestMetricFilter,
    });
}
catch (ApiException<TestMetricFilterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricFilterApi.TestMetricFilterAsResult(new TestMetricFilterOperationRequest
{
    XAmzTarget = XAmzTargetTestMetricFilter.Logs20140328TestMetricFilter,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestMetricFilterOperationRequest](src/AmazonCloudwatch/Requests/MetricFilterApi/TestMetricFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TestMetricFilterError](src/AmazonCloudwatch/Errors/TestMetricFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestMetricFilterError&gt;&gt; TestMetricFilterAsResult(TestMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetricStream

> Source: [MetricStream](src/AmazonCloudwatch/Api/MetricStream.cs)

<details>
<summary><code>Task DeleteMetricStream(DeleteMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes the metric stream that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricStream.DeleteMetricStream(new DeleteMetricStreamRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchMetricStreamApi.GraniteServiceVersion20100801DeleteMetricStream,
    });
}
catch (ApiException<DeleteMetricStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricStream.DeleteMetricStreamAsResult(new DeleteMetricStreamRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchMetricStreamApi.GraniteServiceVersion20100801DeleteMetricStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMetricStreamRequest](src/AmazonCloudwatch/Requests/MetricStream/DeleteMetricStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteMetricStreamError](src/AmazonCloudwatch/Errors/DeleteMetricStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteMetricStreamError&gt;&gt; DeleteMetricStreamAsResult(DeleteMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMetricStream(GetMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the metric stream that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricStream.GetMetricStream(new GetMetricStreamRequest
    {
        XAmzTarget = XAmzTargetGetMetricStream.GraniteServiceVersion20100801GetMetricStream,
    });
}
catch (ApiException<GetMetricStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricStream.GetMetricStreamAsResult(new GetMetricStreamRequest
{
    XAmzTarget = XAmzTargetGetMetricStream.GraniteServiceVersion20100801GetMetricStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricStreamRequest](src/AmazonCloudwatch/Requests/MetricStream/GetMetricStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetMetricStreamError](src/AmazonCloudwatch/Errors/GetMetricStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMetricStreamError&gt;&gt; GetMetricStreamAsResult(GetMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListMetricStreams(ListMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of metric streams in this account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricStream.ListMetricStreams(new ListMetricStreamsRequest
    {
        XAmzTarget = XAmzTargetListMetricStreams.GraniteServiceVersion20100801ListMetricStreams,
    });
}
catch (ApiException<ListMetricStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricStream.ListMetricStreamsAsResult(new ListMetricStreamsRequest
{
    XAmzTarget = XAmzTargetListMetricStreams.GraniteServiceVersion20100801ListMetricStreams,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMetricStreamsRequest](src/AmazonCloudwatch/Requests/MetricStream/ListMetricStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListMetricStreamsError](src/AmazonCloudwatch/Errors/ListMetricStreamsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListMetricStreamsError&gt;&gt; ListMetricStreamsAsResult(ListMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutMetricStream(PutMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a metric stream. Metric streams can automatically stream CloudWatch metrics to Amazon Web Services destinations, including Amazon S3, and to many third-party solutions. For more information, see Using Metric Streams. To create a metric stream, you must be signed in to an account that has the iam:PassRole permission and either the CloudWatchFullAccess policy or the cloudwatch:PutMetricStream permission. When you create or update a metric stream, you choose one of the following: Stream metrics from all metric namespaces in the account. Stream metrics from all metric namespaces in the account, except for the namespaces that you list in ExcludeFilters. Stream metrics from only the metric namespaces that you list in IncludeFilters. By default, a metric stream always sends the MAX, MIN, SUM, and SAMPLECOUNT statistics for each metric that is streamed. You can use the StatisticsConfigurations parameter to have the metric stream send additional statistics in the stream. Streaming additional statistics incurs additional costs. For more information, see Amazon CloudWatch Pricing. When you use PutMetricStream to create a new metric stream, the stream is created in the runni

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricStream.PutMetricStream(new PutMetricStreamRequest
    {
        XAmzTarget = XAmzTargetPutMetricStream.GraniteServiceVersion20100801PutMetricStream,
    });
}
catch (ApiException<PutMetricStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricStream.PutMetricStreamAsResult(new PutMetricStreamRequest
{
    XAmzTarget = XAmzTargetPutMetricStream.GraniteServiceVersion20100801PutMetricStream,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetricStreamRequest](src/AmazonCloudwatch/Requests/MetricStream/PutMetricStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutMetricStreamError](src/AmazonCloudwatch/Errors/PutMetricStreamError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutMetricStreamError&gt;&gt; PutMetricStreamAsResult(PutMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartMetricStreams(StartMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the streaming of metrics for one or more of your metric streams.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricStream.StartMetricStreams(new StartMetricStreamsRequest
    {
        XAmzTarget = XAmzTargetStartMetricStreams.GraniteServiceVersion20100801StartMetricStreams,
    });
}
catch (ApiException<StartMetricStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricStream.StartMetricStreamsAsResult(new StartMetricStreamsRequest
{
    XAmzTarget = XAmzTargetStartMetricStreams.GraniteServiceVersion20100801StartMetricStreams,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMetricStreamsRequest](src/AmazonCloudwatch/Requests/MetricStream/StartMetricStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartMetricStreamsError](src/AmazonCloudwatch/Errors/StartMetricStreamsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMetricStreamsError&gt;&gt; StartMetricStreamsAsResult(StartMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopMetricStreams(StopMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the streaming of metrics for one or more of your metric streams.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetricStream.StopMetricStreams(new StopMetricStreamsRequest
    {
        XAmzTarget = XAmzTargetStopMetricStreams.GraniteServiceVersion20100801StopMetricStreams,
    });
}
catch (ApiException<StopMetricStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MetricStream.StopMetricStreamsAsResult(new StopMetricStreamsRequest
{
    XAmzTarget = XAmzTargetStopMetricStreams.GraniteServiceVersion20100801StopMetricStreams,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopMetricStreamsRequest](src/AmazonCloudwatch/Requests/MetricStream/StopMetricStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StopMetricStreamsError](src/AmazonCloudwatch/Errors/StopMetricStreamsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopMetricStreamsError&gt;&gt; StopMetricStreamsAsResult(StopMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Metrics

> Source: [Metrics](src/AmazonCloudwatch/Api/Metrics.cs)

<details>
<summary><code>Task&lt;BatchCreateRumMetricDefinitionsResponse&gt; BatchCreateRumMetricDefinitions(BatchCreateRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specifies the extended metrics and custom metrics that you want a CloudWatch RUM app monitor to send to a destination. Valid destinations include CloudWatch and Evidently. By default, RUM app monitors send some metrics to CloudWatch. These default metrics are listed in CloudWatch metrics that you can collect with CloudWatch RUM. In addition to these default metrics, you can choose to send extended metrics, custom metrics, or both. Extended metrics let you send metrics with additional dimensions that aren't included in the default metrics. You can also send extended metrics to both Evidently and CloudWatch. The valid dimension names for the additional dimensions for extended metrics are BrowserName, CountryCode, DeviceType, FileType, OSName, and PageId. For more information, see Extended metrics that you can send to CloudWatch and CloudWatch Evidently. Custom metrics are metrics that you define. You can send custom metrics to CloudWatch. CloudWatch Evidently, or both. With custom metrics, you can use any metric name and namespace. To derive the metrics, you can use any custom events, built-in events, custom attributes, or default attributes. You can't send custom metrics to the AWS/

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.BatchCreateRumMetricDefinitions(new BatchCreateRumMetricDefinitionsRequest
    {
        AppMonitorName = "some example string",
    });
    // TODO: Handle 'response' of type BatchCreateRumMetricDefinitionsResponse
}
catch (ApiException<BatchCreateRumMetricDefinitionsApiError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.BatchCreateRumMetricDefinitionsAsResult(new BatchCreateRumMetricDefinitionsRequest
{
    AppMonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchCreateRumMetricDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchCreateRumMetricDefinitionsRequest](src/AmazonCloudwatch/Requests/Metrics/BatchCreateRumMetricDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchCreateRumMetricDefinitionsResponse](src/AmazonCloudwatch/Models/BatchCreateRumMetricDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[BatchCreateRumMetricDefinitionsApiError](src/AmazonCloudwatch/Errors/BatchCreateRumMetricDefinitionsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchCreateRumMetricDefinitionsResponse, BatchCreateRumMetricDefinitionsApiError&gt;&gt; BatchCreateRumMetricDefinitionsAsResult(BatchCreateRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDeleteRumMetricDefinitionsResponse&gt; BatchDeleteRumMetricDefinitions(BatchDeleteRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified metrics from being sent to an extended metrics destination. If some metric definition IDs specified in a BatchDeleteRumMetricDefinitions operations are not valid, those metric definitions fail and return errors, but all valid metric definition IDs in the same operation are still deleted. The maximum number of metric definitions that you can specify in one BatchDeleteRumMetricDefinitions operation is 200.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.BatchDeleteRumMetricDefinitions(new BatchDeleteRumMetricDefinitionsRequest
    {
        AppMonitorName = "some example string",
        Destination = "some example string",
        MetricDefinitionIds = ["some example string"],
    });
    // TODO: Handle 'response' of type BatchDeleteRumMetricDefinitionsResponse
}
catch (ApiException<BatchDeleteRumMetricDefinitionsApiError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.BatchDeleteRumMetricDefinitionsAsResult(new BatchDeleteRumMetricDefinitionsRequest
{
    AppMonitorName = "some example string",
    Destination = "some example string",
    MetricDefinitionIds = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDeleteRumMetricDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteRumMetricDefinitionsRequest](src/AmazonCloudwatch/Requests/Metrics/BatchDeleteRumMetricDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteRumMetricDefinitionsResponse](src/AmazonCloudwatch/Models/BatchDeleteRumMetricDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteRumMetricDefinitionsApiError](src/AmazonCloudwatch/Errors/BatchDeleteRumMetricDefinitionsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDeleteRumMetricDefinitionsResponse, BatchDeleteRumMetricDefinitionsApiError&gt;&gt; BatchDeleteRumMetricDefinitionsAsResult(BatchDeleteRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetRumMetricDefinitionsResponse&gt; BatchGetRumMetricDefinitions(BatchGetRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of metrics and dimensions that a RUM app monitor is sending to a single destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.BatchGetRumMetricDefinitions(new BatchGetRumMetricDefinitionsRequest
    {
        AppMonitorName = "some example string",
        Destination = "some example string",
    });
    // TODO: Handle 'response' of type BatchGetRumMetricDefinitionsResponse
}
catch (ApiException<BatchGetRumMetricDefinitionsError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.BatchGetRumMetricDefinitionsAsResult(new BatchGetRumMetricDefinitionsRequest
{
    AppMonitorName = "some example string",
    Destination = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetRumMetricDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetRumMetricDefinitionsRequest](src/AmazonCloudwatch/Requests/Metrics/BatchGetRumMetricDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetRumMetricDefinitionsResponse](src/AmazonCloudwatch/Models/BatchGetRumMetricDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[BatchGetRumMetricDefinitionsError](src/AmazonCloudwatch/Errors/BatchGetRumMetricDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetRumMetricDefinitionsResponse, BatchGetRumMetricDefinitionsError&gt;&gt; BatchGetRumMetricDefinitionsAsResult(BatchGetRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMetricData2(GetMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use the GetMetricData API to retrieve CloudWatch metric values. The operation can also include a CloudWatch Metrics Insights query, and one or more metric math functions. A GetMetricData operation that does not include a query can retrieve as many as 500 different metrics in a single request, with a total of as many as 100,800 data points. You can also optionally perform metric math expressions on the values of the returned statistics, to create new time series that represent new insights into your data. For example, using Lambda metrics, you could divide the Errors metric by the Invocations metric to get an error rate time series. For more information about metric math expressions, see Metric Math Syntax and Functions in the Amazon CloudWatch User Guide. If you include a Metrics Insights query, each GetMetricData operation can include only one query. But the same GetMetricData operation can also retrieve other metrics. Metrics Insights queries can query the most recent two weeks of metric data. For alarm condition evaluations, Metrics Insights queries can query only the most recent three hours of metric data. For more information about Metrics Insights, see Query your metr

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Metrics.GetMetricData2(new GetMetricData2Request
    {
        XAmzTarget = XAmzTargetGetMetricData.GraniteServiceVersion20100801GetMetricData,
    });
}
catch (ApiException<GetMetricData2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.GetMetricData2AsResult(new GetMetricData2Request
{
    XAmzTarget = XAmzTargetGetMetricData.GraniteServiceVersion20100801GetMetricData,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricData2Request](src/AmazonCloudwatch/Requests/Metrics/GetMetricData2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetMetricData2Error](src/AmazonCloudwatch/Errors/GetMetricData2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMetricData2Error&gt;&gt; GetMetricData2AsResult(GetMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetMetricStatistics2(GetMetricStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets statistics for the specified metric. The maximum number of data points returned from a single call is 1,440. If you request more than 1,440 data points, CloudWatch returns an error. To reduce the number of data points, you can narrow the specified time range and make multiple requests across adjacent time ranges, or you can increase the specified period. Data points are not returned in chronological order. CloudWatch aggregates data points based on the length of the period that you specify. For example, if you request statistics with a one-hour period, CloudWatch aggregates all data points with time stamps that fall within each one-hour period. Therefore, the number of values aggregated by CloudWatch is larger than the number of data points returned. CloudWatch needs raw data points to calculate percentile statistics. If you publish data using a statistic set instead, you can only retrieve percentile statistics for this data if one of the following conditions is true: The SampleCount value of the statistic set is 1. The Min and the Max values of the statistic set are equal. Percentile statistics are not available for metrics when any of the metric values are negative numbers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Metrics.GetMetricStatistics2(new GetMetricStatistics2Request
    {
        XAmzTarget = XAmzTargetGetMetricStatistics.GraniteServiceVersion20100801GetMetricStatistics,
    });
}
catch (ApiException<GetMetricStatistics2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.GetMetricStatistics2AsResult(new GetMetricStatistics2Request
{
    XAmzTarget = XAmzTargetGetMetricStatistics.GraniteServiceVersion20100801GetMetricStatistics,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMetricStatistics2Request](src/AmazonCloudwatch/Requests/Metrics/GetMetricStatistics2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetMetricStatistics2Error](src/AmazonCloudwatch/Errors/GetMetricStatistics2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetMetricStatistics2Error&gt;&gt; GetMetricStatistics2AsResult(GetMetricStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListMetrics(ListMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the specified metrics. You can use the returned metrics with GetMetricData or GetMetricStatistics to get statistical data. Up to 500 results are returned for any one call. To retrieve additional results, use the returned token with subsequent calls. After you create a metric, allow up to 15 minutes for the metric to appear. To see metric statistics sooner, use GetMetricData or GetMetricStatistics. If you are using CloudWatch cross-account observability, you can use this operation in a monitoring account and view metrics from the linked source accounts. For more information, see CloudWatch cross-account observability. ListMetrics doesn't return information about metrics if those metrics haven't reported data in the past two weeks. To retrieve those metrics, use GetMetricData or GetMetricStatistics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Metrics.ListMetrics(new ListMetricsRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchMetricsApi.GraniteServiceVersion20100801ListMetrics,
    });
}
catch (ApiException<ListMetricsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.ListMetricsAsResult(new ListMetricsRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchMetricsApi.GraniteServiceVersion20100801ListMetrics,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMetricsRequest](src/AmazonCloudwatch/Requests/Metrics/ListMetricsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListMetricsError](src/AmazonCloudwatch/Errors/ListMetricsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListMetricsError&gt;&gt; ListMetricsAsResult(ListMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutMetricData2(PutMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Publishes metric data to Amazon CloudWatch. CloudWatch associates the data with the specified metric. If the specified metric does not exist, CloudWatch creates the metric. When CloudWatch creates a metric, it can take up to fifteen minutes for the metric to appear in calls to ListMetrics. You can publish metrics with associated entity data (so that related telemetry can be found and viewed together), or publish metric data by itself. To send entity data with your metrics, use the EntityMetricData parameter. To send metrics without entity data, use the MetricData parameter. The EntityMetricData structure includes MetricData structures for the metric data. You can publish either individual values in the Value field, or arrays of values and the number of times each value occurred during the period by using the Values and Counts fields in the MetricData structure. Using the Values and Counts method enables you to publish up to 150 values per metric with one PutMetricData request, and supports retrieving percentile statistics on this data. Each PutMetricData request is limited to 1 MB in size for HTTP POST requests. You can send a payload compressed by gzip. Each request is also limite

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Metrics.PutMetricData2(new PutMetricData2Request
    {
        XAmzTarget = XAmzTargetPutMetricData.GraniteServiceVersion20100801PutMetricData,
    });
}
catch (ApiException<PutMetricData2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.PutMetricData2AsResult(new PutMetricData2Request
{
    XAmzTarget = XAmzTargetPutMetricData.GraniteServiceVersion20100801PutMetricData,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutMetricData2Request](src/AmazonCloudwatch/Requests/Metrics/PutMetricData2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutMetricData2Error](src/AmazonCloudwatch/Errors/PutMetricData2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutMetricData2Error&gt;&gt; PutMetricData2AsResult(PutMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateRumMetricDefinition(UpdateRumMetricDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies one existing metric definition for CloudWatch RUM extended metrics. For more information about extended metrics, see BatchCreateRumMetricsDefinitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metrics.UpdateRumMetricDefinition(new UpdateRumMetricDefinitionRequest
    {
        AppMonitorName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateRumMetricDefinitionError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metrics.UpdateRumMetricDefinitionAsResult(new UpdateRumMetricDefinitionRequest
{
    AppMonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRumMetricDefinitionRequest](src/AmazonCloudwatch/Requests/Metrics/UpdateRumMetricDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateRumMetricDefinitionError](src/AmazonCloudwatch/Errors/UpdateRumMetricDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UpdateRumMetricDefinitionError&gt;&gt; UpdateRumMetricDefinitionAsResult(UpdateRumMetricDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Metricsdestination

> Source: [Metricsdestination](src/AmazonCloudwatch/Api/Metricsdestination.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteRumMetricsDestination(DeleteRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a destination for CloudWatch RUM extended metrics, so that the specified app monitor stops sending extended metrics to that destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metricsdestination.DeleteRumMetricsDestination(new DeleteRumMetricsDestinationRequest
    {
        AppMonitorName = "some example string",
        Destination = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteRumMetricsDestinationError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metricsdestination.DeleteRumMetricsDestinationAsResult(new DeleteRumMetricsDestinationRequest
{
    AppMonitorName = "some example string",
    Destination = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRumMetricsDestinationRequest](src/AmazonCloudwatch/Requests/Metricsdestination/DeleteRumMetricsDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteRumMetricsDestinationError](src/AmazonCloudwatch/Errors/DeleteRumMetricsDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteRumMetricsDestinationError&gt;&gt; DeleteRumMetricsDestinationAsResult(DeleteRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRumMetricsDestinationsResponse&gt; ListRumMetricsDestinations(ListRumMetricsDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of destinations that you have created to receive RUM extended metrics, for the specified app monitor. For more information about extended metrics, see AddRumMetrics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metricsdestination.ListRumMetricsDestinations(new ListRumMetricsDestinationsRequest
    {
        AppMonitorName = "some example string",
    });
    // TODO: Handle 'response' of type ListRumMetricsDestinationsResponse
}
catch (ApiException<ListRumMetricsDestinationsError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metricsdestination.ListRumMetricsDestinationsAsResult(new ListRumMetricsDestinationsRequest
{
    AppMonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRumMetricsDestinationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRumMetricsDestinationsRequest](src/AmazonCloudwatch/Requests/Metricsdestination/ListRumMetricsDestinationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRumMetricsDestinationsResponse](src/AmazonCloudwatch/Models/ListRumMetricsDestinationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListRumMetricsDestinationsError](src/AmazonCloudwatch/Errors/ListRumMetricsDestinationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRumMetricsDestinationsResponse, ListRumMetricsDestinationsError&gt;&gt; ListRumMetricsDestinationsAsResult(ListRumMetricsDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutRumMetricsDestination(PutRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a destination to receive extended metrics from CloudWatch RUM. You can send extended metrics to CloudWatch or to a CloudWatch Evidently experiment. For more information about extended metrics, see BatchCreateRumMetricDefinitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Metricsdestination.PutRumMetricsDestination(new PutRumMetricsDestinationRequest
    {
        AppMonitorName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutRumMetricsDestinationError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Metricsdestination.PutRumMetricsDestinationAsResult(new PutRumMetricsDestinationRequest
{
    AppMonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRumMetricsDestinationRequest](src/AmazonCloudwatch/Requests/Metricsdestination/PutRumMetricsDestinationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutRumMetricsDestinationError](src/AmazonCloudwatch/Errors/PutRumMetricsDestinationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, PutRumMetricsDestinationError&gt;&gt; PutRumMetricsDestinationAsResult(PutRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Monitors

> Source: [Monitors](src/AmazonCloudwatch/Api/Monitors.cs)

<details>
<summary><code>Task&lt;CreateMonitorOutput&gt; CreateMonitor(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a monitor in Amazon CloudWatch Internet Monitor. A monitor is built based on information from the application resources that you add: VPCs, Network Load Balancers (NLBs), Amazon CloudFront distributions, and Amazon WorkSpaces directories. Internet Monitor then publishes internet measurements from Amazon Web Services that are specific to the city-networks. That is, the locations and ASNs (typically internet service providers or ISPs), where clients access your application. For more information, see Using Amazon CloudWatch Internet Monitor in the Amazon CloudWatch User Guide. When you create a monitor, you choose the percentage of traffic that you want to monitor. You can also set a maximum limit for the number of city-networks where client traffic is monitored, that caps the total traffic that Internet Monitor monitors. A city-network maximum is the limit of city-networks, but you only pay for the number of city-networks that are actually monitored. You can update your monitor at any time to change the percentage of traffic to monitor or the city-networks maximum. For more information, see Choosing a city-network maximum value in the Amazon CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.CreateMonitor(new CreateMonitorRequest());
    // TODO: Handle 'response' of type CreateMonitorOutput
}
catch (ApiException<CreateMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.CreateMonitorAsResult(new CreateMonitorRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateMonitorOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMonitorRequest](src/AmazonCloudwatch/Requests/Monitors/CreateMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateMonitorOutput](src/AmazonCloudwatch/Models/CreateMonitorOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateMonitorError](src/AmazonCloudwatch/Errors/CreateMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateMonitorOutput, CreateMonitorError&gt;&gt; CreateMonitorAsResult(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteMonitor(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a monitor in Amazon CloudWatch Internet Monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.DeleteMonitor(new DeleteMonitorRequest
    {
        MonitorName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.DeleteMonitorAsResult(new DeleteMonitorRequest
{
    MonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMonitorRequest](src/AmazonCloudwatch/Requests/Monitors/DeleteMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteMonitorError](src/AmazonCloudwatch/Errors/DeleteMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteMonitorError&gt;&gt; DeleteMonitorAsResult(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetMonitorOutput&gt; GetMonitor(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a monitor in Amazon CloudWatch Internet Monitor based on a monitor name. The information returned includes the Amazon Resource Name (ARN), create time, modified time, resources included in the monitor, and status information.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.GetMonitor(new GetMonitorRequest { MonitorName = "some example string" });
    // TODO: Handle 'response' of type GetMonitorOutput
}
catch (ApiException<GetMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.GetMonitorAsResult(new GetMonitorRequest { MonitorName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetMonitorOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMonitorRequest](src/AmazonCloudwatch/Requests/Monitors/GetMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetMonitorOutput](src/AmazonCloudwatch/Models/GetMonitorOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetMonitorError](src/AmazonCloudwatch/Errors/GetMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetMonitorOutput, GetMonitorError&gt;&gt; GetMonitorAsResult(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListMonitorsOutput&gt; ListMonitors(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of your monitors for Amazon CloudWatch Internet Monitor and their statuses, along with the Amazon Resource Name (ARN) and name of each monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.ListMonitors(new ListMonitorsRequest());
    // TODO: Handle 'response' of type ListMonitorsOutput
}
catch (ApiException<ListMonitorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.ListMonitorsAsResult(new ListMonitorsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListMonitorsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMonitorsRequest](src/AmazonCloudwatch/Requests/Monitors/ListMonitorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListMonitorsOutput](src/AmazonCloudwatch/Models/ListMonitorsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListMonitorsError](src/AmazonCloudwatch/Errors/ListMonitorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListMonitorsOutput, ListMonitorsError&gt;&gt; ListMonitorsAsResult(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateMonitorOutput&gt; UpdateMonitor(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a monitor. You can update a monitor to change the percentage of traffic to monitor or the maximum number of city-networks (locations and ASNs), to add or remove resources, or to change the status of the monitor. Note that you can't change the name of a monitor. The city-network maximum that you choose is the limit, but you only pay for the number of city-networks that are actually monitored. For more information, see Choosing a city-network maximum value in the Amazon CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Monitors.UpdateMonitor(new UpdateMonitorRequest
    {
        MonitorName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateMonitorOutput
}
catch (ApiException<UpdateMonitorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Monitors.UpdateMonitorAsResult(new UpdateMonitorRequest
{
    MonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateMonitorOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMonitorRequest](src/AmazonCloudwatch/Requests/Monitors/UpdateMonitorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateMonitorOutput](src/AmazonCloudwatch/Models/UpdateMonitorOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateMonitorError](src/AmazonCloudwatch/Errors/UpdateMonitorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateMonitorOutput, UpdateMonitorError&gt;&gt; UpdateMonitorAsResult(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OTelEnrichment

> Source: [OTelEnrichment](src/AmazonCloudwatch/Api/OTelEnrichment.cs)

<details>
<summary><code>Task GetOTelEnrichment(GetOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status of vended metric enrichment for the account, including whether CloudWatch vended metrics are enriched with resource ARN and resource tag labels and queryable using PromQL. For the list of supported resources, see Supported Amazon Web Services infrastructure metrics.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OTelEnrichment.GetOTelEnrichment(new GetOTelEnrichmentRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchOTelEnrichmentApi.GraniteServiceVersion20100801GetOTelEnrichment,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OTelEnrichment.GetOTelEnrichmentAsResult(new GetOTelEnrichmentRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchOTelEnrichmentApi.GraniteServiceVersion20100801GetOTelEnrichment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOTelEnrichmentRequest](src/AmazonCloudwatch/Requests/OTelEnrichment/GetOTelEnrichmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; GetOTelEnrichmentAsResult(GetOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartOTelEnrichment(StartOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables enrichment and PromQL access for CloudWatch vended metrics for supported Amazon Web Services resources in the account. Once enabled, metrics that contain a resource identifier dimension (for example, EC2 CPUUtilization with an InstanceId dimension) are enriched with resource ARN and resource tag labels and become queryable using PromQL. Before calling this operation, you must enable resource tags on telemetry for your account. For more information, see Enable resource tags on telemetry. Optionally, IncludeFilters and ExcludeFilters limit enrichment to a subset of the account's metrics. These filters are stored only when this operation starts enrichment. Calling StartOTelEnrichment for an account where enrichment is already running has no effect and does not modify the filters that are applied. To change them, use UpdateOTelEnrichment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OTelEnrichment.StartOTelEnrichment(new StartOTelEnrichmentRequest
    {
        XAmzTarget = XAmzTargetStartOTelEnrichment.GraniteServiceVersion20100801StartOTelEnrichment,
    });
}
catch (ApiException<StartOTelEnrichmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OTelEnrichment.StartOTelEnrichmentAsResult(new StartOTelEnrichmentRequest
{
    XAmzTarget = XAmzTargetStartOTelEnrichment.GraniteServiceVersion20100801StartOTelEnrichment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartOTelEnrichmentRequest](src/AmazonCloudwatch/Requests/OTelEnrichment/StartOTelEnrichmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartOTelEnrichmentError](src/AmazonCloudwatch/Errors/StartOTelEnrichmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartOTelEnrichmentError&gt;&gt; StartOTelEnrichmentAsResult(StartOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopOTelEnrichment(StopOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables enrichment and PromQL access for CloudWatch vended metrics for supported Amazon Web Services resources in the account. After disabling, these metrics are no longer enriched with resource ARN and resource tag labels, and cannot be queried using PromQL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OTelEnrichment.StopOTelEnrichment(new StopOTelEnrichmentRequest
    {
        XAmzTarget = XAmzTargetStopOTelEnrichment.GraniteServiceVersion20100801StopOTelEnrichment,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OTelEnrichment.StopOTelEnrichmentAsResult(new StopOTelEnrichmentRequest
{
    XAmzTarget = XAmzTargetStopOTelEnrichment.GraniteServiceVersion20100801StopOTelEnrichment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopOTelEnrichmentRequest](src/AmazonCloudwatch/Requests/OTelEnrichment/StopOTelEnrichmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonCloudwatch/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; StopOTelEnrichmentAsResult(StopOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateOTelEnrichment(UpdateOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replaces the filters that determine which CloudWatch vended metrics are enriched with resource ARN and resource tag labels for the account. Enrichment must already be running for the account. If it is not, this operation returns a ResourceNotFoundException. To start enrichment, use StartOTelEnrichment. The filters in the request completely replace the stored filters; they are not merged with them. IncludeFilters and ExcludeFilters are replaced as a pair, so a request that specifies only IncludeFilters also clears the stored ExcludeFilters, and a request that specifies neither clears both.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OTelEnrichment.UpdateOTelEnrichment(new UpdateOTelEnrichmentRequest
    {
        XAmzTarget = XAmzTargetUpdateOTelEnrichment.GraniteServiceVersion20100801UpdateOTelEnrichment,
    });
}
catch (ApiException<UpdateOTelEnrichmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OTelEnrichment.UpdateOTelEnrichmentAsResult(new UpdateOTelEnrichmentRequest
{
    XAmzTarget = XAmzTargetUpdateOTelEnrichment.GraniteServiceVersion20100801UpdateOTelEnrichment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOTelEnrichmentRequest](src/AmazonCloudwatch/Requests/OTelEnrichment/UpdateOTelEnrichmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateOTelEnrichmentError](src/AmazonCloudwatch/Errors/UpdateOTelEnrichmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateOTelEnrichmentError&gt;&gt; UpdateOTelEnrichmentAsResult(UpdateOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudwatch/Api/Operations.cs)

<details>
<summary><code>Task AssociateKmsKey(AssociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified KMS key with either one log group in the account, or with all stored CloudWatch Logs query insights results in the account. When you use AssociateKmsKey, you specify either the logGroupName parameter or the resourceIdentifier parameter. You can't specify both of those parameters in the same operation. Specify the logGroupName parameter to cause log events ingested into that log group to be encrypted with that key. Only the log events ingested after the key is associated are encrypted with that key. Associating a KMS key with a log group overrides any existing associations between the log group and a KMS key. After a KMS key is associated with a log group, all newly ingested data for the log group is encrypted using the KMS key. This association is stored as long as the data encrypted with the KMS key is still within CloudWatch Logs. This enables CloudWatch Logs to decrypt this data whenever it is requested. Associating a key with a log group does not cause the results of queries of that log group to be encrypted with that key. To have query results encrypted with a KMS key, you must use an AssociateKmsKey operation with the resourceIdentifier parameter that

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssociateKmsKey(new AssociateKmsKeyOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateKmsKey.Logs20140328AssociateKmsKey,
    });
}
catch (ApiException<AssociateKmsKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssociateKmsKeyAsResult(new AssociateKmsKeyOperationRequest
{
    XAmzTarget = XAmzTargetAssociateKmsKey.Logs20140328AssociateKmsKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateKmsKeyOperationRequest](src/AmazonCloudwatch/Requests/Operations/AssociateKmsKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[AssociateKmsKeyError](src/AmazonCloudwatch/Errors/AssociateKmsKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateKmsKeyError&gt;&gt; AssociateKmsKeyAsResult(AssociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateResource(AssociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a canary with a group. Using groups can help you with managing and automating your canaries, and you can also view aggregated run results and statistics for all canaries in a group. You must run this operation in the Region where the canary exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateResource(new AssociateResourceRequest
    {
        GroupIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateResourceError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssociateResourceAsResult(new AssociateResourceRequest
{
    GroupIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateResourceRequest](src/AmazonCloudwatch/Requests/Operations/AssociateResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[AssociateResourceError](src/AmazonCloudwatch/Errors/AssociateResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AssociateResourceError&gt;&gt; AssociateResourceAsResult(AssociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDeleteInstrumentationConfigurationsResponse&gt; BatchDeleteInstrumentationConfigurations(BatchDeleteInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes multiple instrumentation configurations in a single request. Supports two mutually exclusive selection methods: - By scope: Delete all configurations matching a Service + Environment + InstrumentationType - By ARN list: Delete specific configurations by providing a list of resource ARNs

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchDeleteInstrumentationConfigurations(
        new BatchDeleteInstrumentationConfigurationsOperationRequest());
    // TODO: Handle 'response' of type BatchDeleteInstrumentationConfigurationsResponse
}
catch (ApiException<BatchDeleteInstrumentationConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchDeleteInstrumentationConfigurationsAsResult(
    new BatchDeleteInstrumentationConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDeleteInstrumentationConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDeleteInstrumentationConfigurationsOperationRequest](src/AmazonCloudwatch/Requests/Operations/BatchDeleteInstrumentationConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteInstrumentationConfigurationsResponse](src/AmazonCloudwatch/Models/BatchDeleteInstrumentationConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteInstrumentationConfigurationsError](src/AmazonCloudwatch/Errors/BatchDeleteInstrumentationConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDeleteInstrumentationConfigurationsResponse, BatchDeleteInstrumentationConfigurationsError&gt;&gt; BatchDeleteInstrumentationConfigurationsAsResult(BatchDeleteInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchGetServiceLevelObjectiveBudgetReportOutput&gt; BatchGetServiceLevelObjectiveBudgetReport(BatchGetServiceLevelObjectiveBudgetReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to retrieve one or more service level objective (SLO) budget reports. An error budget is the amount of time or requests in an unhealthy state that your service can accumulate during an interval before your overall SLO budget health is breached and the SLO is considered to be unmet. For example, an SLO with a threshold of 99.95% and a monthly interval translates to an error budget of 21.9 minutes of downtime in a 30-day month. Budget reports include a health indicator, the attainment value, and remaining budget. For more information about SLO error budgets, see SLO concepts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchGetServiceLevelObjectiveBudgetReport(
        new BatchGetServiceLevelObjectiveBudgetReportRequest());
    // TODO: Handle 'response' of type BatchGetServiceLevelObjectiveBudgetReportOutput
}
catch (ApiException<BatchGetServiceLevelObjectiveBudgetReportError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchGetServiceLevelObjectiveBudgetReportAsResult(
    new BatchGetServiceLevelObjectiveBudgetReportRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchGetServiceLevelObjectiveBudgetReportOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetServiceLevelObjectiveBudgetReportRequest](src/AmazonCloudwatch/Requests/Operations/BatchGetServiceLevelObjectiveBudgetReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchGetServiceLevelObjectiveBudgetReportOutput](src/AmazonCloudwatch/Models/BatchGetServiceLevelObjectiveBudgetReportOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[BatchGetServiceLevelObjectiveBudgetReportError](src/AmazonCloudwatch/Errors/BatchGetServiceLevelObjectiveBudgetReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchGetServiceLevelObjectiveBudgetReportOutput, BatchGetServiceLevelObjectiveBudgetReportError&gt;&gt; BatchGetServiceLevelObjectiveBudgetReportAsResult(BatchGetServiceLevelObjectiveBudgetReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchUpdateExclusionWindowsOutput&gt; BatchUpdateExclusionWindows(BatchUpdateExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add or remove time window exclusions for one or more Service Level Objectives (SLOs).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchUpdateExclusionWindows(new BatchUpdateExclusionWindowsRequest());
    // TODO: Handle 'response' of type BatchUpdateExclusionWindowsOutput
}
catch (ApiException<BatchUpdateExclusionWindowsApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.BatchUpdateExclusionWindowsAsResult(new BatchUpdateExclusionWindowsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchUpdateExclusionWindowsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchUpdateExclusionWindowsRequest](src/AmazonCloudwatch/Requests/Operations/BatchUpdateExclusionWindowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchUpdateExclusionWindowsOutput](src/AmazonCloudwatch/Models/BatchUpdateExclusionWindowsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[BatchUpdateExclusionWindowsApiError](src/AmazonCloudwatch/Errors/BatchUpdateExclusionWindowsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchUpdateExclusionWindowsOutput, BatchUpdateExclusionWindowsApiError&gt;&gt; BatchUpdateExclusionWindowsAsResult(BatchUpdateExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateInstrumentationConfigurationResponse&gt; CreateInstrumentationConfiguration(CreateInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a dynamic instrumentation configuration for a specific code or endpoint location within a service and environment. Configurations are immutable after creation. For BREAKPOINT type configurations, they expire after 24 hours unless a shorter expiration is provided. For PROBE type configurations, they persist until explicitly deleted; an expiration cannot be set for PROBE configurations. If a configuration already exists for the same service, environment, signal type, and location, this operation returns a conflict instead of overwriting it. Use attribute filters and capture settings to control where the instrumentation runs and which data is collected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateInstrumentationConfiguration(
        new CreateInstrumentationConfigurationOperationRequest());
    // TODO: Handle 'response' of type CreateInstrumentationConfigurationResponse
}
catch (ApiException<CreateInstrumentationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateInstrumentationConfigurationAsResult(
    new CreateInstrumentationConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateInstrumentationConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateInstrumentationConfigurationOperationRequest](src/AmazonCloudwatch/Requests/Operations/CreateInstrumentationConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateInstrumentationConfigurationResponse](src/AmazonCloudwatch/Models/CreateInstrumentationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateInstrumentationConfigurationError](src/AmazonCloudwatch/Errors/CreateInstrumentationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateInstrumentationConfigurationResponse, CreateInstrumentationConfigurationError&gt;&gt; CreateInstrumentationConfigurationAsResult(CreateInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateLinkOutput&gt; CreateLink(CreateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a link between a source account and a sink that you have created in a monitoring account. After the link is created, data is sent from the source account to the monitoring account. When you create a link, you can optionally specify filters that specify which metric namespaces and which log groups are shared from the source account to the monitoring account. Before you create a link, you must create a sink in the monitoring account and create a sink policy in that account. The sink policy must permit the source account to link to it. You can grant permission to source accounts by granting permission to an entire organization or to individual accounts. For more information, see CreateSink and PutSinkPolicy. Each monitoring account can be linked to as many as 100,000 source accounts. Each source account can be linked to as many as five monitoring accounts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateLink(new CreateLinkOperationRequest());
    // TODO: Handle 'response' of type CreateLinkOutput
}
catch (ApiException<CreateLinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateLinkAsResult(new CreateLinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateLinkOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateLinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/CreateLinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateLinkOutput](src/AmazonCloudwatch/Models/CreateLinkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateLinkError](src/AmazonCloudwatch/Errors/CreateLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateLinkOutput, CreateLinkError&gt;&gt; CreateLinkAsResult(CreateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSinkOutput&gt; CreateSink(CreateSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this to create a sink in the current account, so that it can be used as a monitoring account in CloudWatch cross-account observability. A sink is a resource that represents an attachment point in a monitoring account. Source accounts can link to the sink to send observability data. After you create a sink, you must create a sink policy that allows source accounts to attach to it. For more information, see PutSinkPolicy. Each account can contain one sink per Region. If you delete a sink, you can then create a new one in that Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateSink(new CreateSinkOperationRequest());
    // TODO: Handle 'response' of type CreateSinkOutput
}
catch (ApiException<CreateSinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateSinkAsResult(new CreateSinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSinkOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/CreateSinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSinkOutput](src/AmazonCloudwatch/Models/CreateSinkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateSinkError](src/AmazonCloudwatch/Errors/CreateSinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSinkOutput, CreateSinkError&gt;&gt; CreateSinkAsResult(CreateSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteGroupingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the grouping configuration for this account. This removes all custom grouping attribute definitions that were previously configured.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteGroupingConfiguration();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteGroupingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteGroupingConfigurationAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupingConfigurationError](src/AmazonCloudwatch/Errors/DeleteGroupingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteGroupingConfigurationError&gt;&gt; DeleteGroupingConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteInstrumentationConfigurationResponse&gt; DeleteInstrumentationConfiguration(DeleteInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified instrumentation configuration. SDKs remove the instrumentation during their next sync after the configuration is deleted or expires.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteInstrumentationConfiguration(
        new DeleteInstrumentationConfigurationOperationRequest());
    // TODO: Handle 'response' of type DeleteInstrumentationConfigurationResponse
}
catch (ApiException<DeleteInstrumentationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteInstrumentationConfigurationAsResult(
    new DeleteInstrumentationConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteInstrumentationConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteInstrumentationConfigurationOperationRequest](src/AmazonCloudwatch/Requests/Operations/DeleteInstrumentationConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteInstrumentationConfigurationResponse](src/AmazonCloudwatch/Models/DeleteInstrumentationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteInstrumentationConfigurationError](src/AmazonCloudwatch/Errors/DeleteInstrumentationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteInstrumentationConfigurationResponse, DeleteInstrumentationConfigurationError&gt;&gt; DeleteInstrumentationConfigurationAsResult(DeleteInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLink(DeleteLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a link between a monitoring account sink and a source account. You must run this operation in the source account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteLink(new DeleteLinkOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteLinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteLinkAsResult(new DeleteLinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/DeleteLinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteLinkError](src/AmazonCloudwatch/Errors/DeleteLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteLinkError&gt;&gt; DeleteLinkAsResult(DeleteLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRetentionPolicy(DeleteRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified retention policy. Log events do not expire if they belong to log groups without a retention policy. If an account-level retention policy applies to this log group, the log group uses the retention period from that policy. For more information about account-level retention policies, see PutAccountPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteRetentionPolicy(new DeleteRetentionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteRetentionPolicy.Logs20140328DeleteRetentionPolicy,
    });
}
catch (ApiException<DeleteRetentionPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteRetentionPolicyAsResult(new DeleteRetentionPolicyOperationRequest
{
    XAmzTarget = XAmzTargetDeleteRetentionPolicy.Logs20140328DeleteRetentionPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRetentionPolicyOperationRequest](src/AmazonCloudwatch/Requests/Operations/DeleteRetentionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteRetentionPolicyError](src/AmazonCloudwatch/Errors/DeleteRetentionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteRetentionPolicyError&gt;&gt; DeleteRetentionPolicyAsResult(DeleteRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSink(DeleteSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a sink. You must delete all links to a sink before you can delete that sink.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteSink(new DeleteSinkOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteSinkAsResult(new DeleteSinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/DeleteSinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteSinkError](src/AmazonCloudwatch/Errors/DeleteSinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteSinkError&gt;&gt; DeleteSinkAsResult(DeleteSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCanariesResponse&gt; DescribeCanaries2(DescribeCanaries2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns a list of the canaries in your account, along with full details about each canary. This operation supports resource-level authorization using an IAM policy and the Names parameter. If you specify the Names parameter, the operation is successful only if you have authorization to view all the canaries that you specify in your request. If you do not have permission to view any of the canaries, the request fails with a 403 response. You are required to use the Names parameter if you are logged on to a user or role that has an IAM policy that restricts which canaries that you are allowed to view. For more information, see Limiting a user to viewing specific canaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeCanaries2(new DescribeCanaries2Request());
    // TODO: Handle 'response' of type DescribeCanariesResponse
}
catch (ApiException<DescribeCanaries2Error> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeCanaries2AsResult(new DescribeCanaries2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCanariesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCanaries2Request](src/AmazonCloudwatch/Requests/Operations/DescribeCanaries2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCanariesResponse](src/AmazonCloudwatch/Models/DescribeCanariesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeCanaries2Error](src/AmazonCloudwatch/Errors/DescribeCanaries2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCanariesResponse, DescribeCanaries2Error&gt;&gt; DescribeCanaries2AsResult(DescribeCanaries2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeCanariesLastRunResponse&gt; DescribeCanariesLastRun2(DescribeCanariesLastRun2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to see information from the most recent run of each canary that you have created. This operation supports resource-level authorization using an IAM policy and the Names parameter. If you specify the Names parameter, the operation is successful only if you have authorization to view all the canaries that you specify in your request. If you do not have permission to view any of the canaries, the request fails with a 403 response. You are required to use the Names parameter if you are logged on to a user or role that has an IAM policy that restricts which canaries that you are allowed to view. For more information, see Limiting a user to viewing specific canaries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeCanariesLastRun2(new DescribeCanariesLastRun2Request());
    // TODO: Handle 'response' of type DescribeCanariesLastRunResponse
}
catch (ApiException<DescribeCanariesLastRun2Error> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeCanariesLastRun2AsResult(new DescribeCanariesLastRun2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeCanariesLastRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCanariesLastRun2Request](src/AmazonCloudwatch/Requests/Operations/DescribeCanariesLastRun2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeCanariesLastRunResponse](src/AmazonCloudwatch/Models/DescribeCanariesLastRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeCanariesLastRun2Error](src/AmazonCloudwatch/Errors/DescribeCanariesLastRun2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeCanariesLastRunResponse, DescribeCanariesLastRun2Error&gt;&gt; DescribeCanariesLastRun2AsResult(DescribeCanariesLastRun2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeComponentConfiguration(DescribeComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the monitoring configuration of the component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeComponentConfiguration(new DescribeComponentConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeComponentConfiguration.Ec2WindowsBarleyServiceDescribeComponentConfiguration,
    });
}
catch (ApiException<DescribeComponentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeComponentConfigurationAsResult(
    new DescribeComponentConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeComponentConfiguration.Ec2WindowsBarleyServiceDescribeComponentConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComponentConfigurationOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeComponentConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeComponentConfigurationError](src/AmazonCloudwatch/Errors/DescribeComponentConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeComponentConfigurationError&gt;&gt; DescribeComponentConfigurationAsResult(DescribeComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeComponentConfigurationRecommendation(DescribeComponentConfigurationRecommendationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the recommended monitoring configuration of the component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeComponentConfigurationRecommendation(
        new DescribeComponentConfigurationRecommendationOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeComponentConfigurationRecommendation.Ec2WindowsBarleyServiceDescribeComponentConfigurationRecommendation,
        });
}
catch (ApiException<DescribeComponentConfigurationRecommendationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeComponentConfigurationRecommendationAsResult(
    new DescribeComponentConfigurationRecommendationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeComponentConfigurationRecommendation.Ec2WindowsBarleyServiceDescribeComponentConfigurationRecommendation,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeComponentConfigurationRecommendationOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeComponentConfigurationRecommendationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeComponentConfigurationRecommendationError](src/AmazonCloudwatch/Errors/DescribeComponentConfigurationRecommendationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeComponentConfigurationRecommendationError&gt;&gt; DescribeComponentConfigurationRecommendationAsResult(DescribeComponentConfigurationRecommendationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConfigurationTemplates(DescribeConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to return the valid and default values that are used when creating delivery sources, delivery destinations, and deliveries. For more information about deliveries, see CreateDelivery.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeConfigurationTemplates(new DescribeConfigurationTemplatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConfigurationTemplates.Logs20140328DescribeConfigurationTemplates,
    });
}
catch (ApiException<DescribeConfigurationTemplatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeConfigurationTemplatesAsResult(
    new DescribeConfigurationTemplatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConfigurationTemplates.Logs20140328DescribeConfigurationTemplates,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConfigurationTemplatesOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeConfigurationTemplatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeConfigurationTemplatesError](src/AmazonCloudwatch/Errors/DescribeConfigurationTemplatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeConfigurationTemplatesError&gt;&gt; DescribeConfigurationTemplatesAsResult(DescribeConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeFieldIndexes(DescribeFieldIndexesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of field indexes discovered in log data. By default, the response includes the DEFAULT, CUSTOM, and INACTIVE index categories. To return indexes from other categories, use the indexCategories parameter. For more information about field index policies, see PutIndexPolicy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeFieldIndexes(new DescribeFieldIndexesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeFieldIndexes.Logs20140328DescribeFieldIndexes,
    });
}
catch (ApiException<DescribeFieldIndexesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeFieldIndexesAsResult(new DescribeFieldIndexesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeFieldIndexes.Logs20140328DescribeFieldIndexes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFieldIndexesOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeFieldIndexesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeFieldIndexesError](src/AmazonCloudwatch/Errors/DescribeFieldIndexesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeFieldIndexesError&gt;&gt; DescribeFieldIndexesAsResult(DescribeFieldIndexesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeImportTaskBatches(DescribeImportTaskBatchesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets detailed information about the individual batches within an import task, including their status and any error messages. For CloudTrail Event Data Store sources, a batch refers to a subset of stored events grouped by their eventTime.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeImportTaskBatches(new DescribeImportTaskBatchesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeImportTaskBatches.Logs20140328DescribeImportTaskBatches,
    });
}
catch (ApiException<DescribeImportTaskBatchesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeImportTaskBatchesAsResult(new DescribeImportTaskBatchesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeImportTaskBatches.Logs20140328DescribeImportTaskBatches,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeImportTaskBatchesOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeImportTaskBatchesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeImportTaskBatchesError](src/AmazonCloudwatch/Errors/DescribeImportTaskBatchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeImportTaskBatchesError&gt;&gt; DescribeImportTaskBatchesAsResult(DescribeImportTaskBatchesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeObservation(DescribeObservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an anomaly or error with the application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeObservation(new DescribeObservationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeObservation.Ec2WindowsBarleyServiceDescribeObservation,
    });
}
catch (ApiException<DescribeObservationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeObservationAsResult(new DescribeObservationOperationRequest
{
    XAmzTarget = XAmzTargetDescribeObservation.Ec2WindowsBarleyServiceDescribeObservation,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeObservationOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeObservationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeObservationError](src/AmazonCloudwatch/Errors/DescribeObservationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeObservationError&gt;&gt; DescribeObservationAsResult(DescribeObservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeProblemObservations(DescribeProblemObservationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the anomalies or errors associated with the problem.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeProblemObservations(new DescribeProblemObservationsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeProblemObservations.Ec2WindowsBarleyServiceDescribeProblemObservations,
    });
}
catch (ApiException<DescribeProblemObservationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeProblemObservationsAsResult(new DescribeProblemObservationsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeProblemObservations.Ec2WindowsBarleyServiceDescribeProblemObservations,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProblemObservationsOperationRequest](src/AmazonCloudwatch/Requests/Operations/DescribeProblemObservationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeProblemObservationsError](src/AmazonCloudwatch/Errors/DescribeProblemObservationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeProblemObservationsError&gt;&gt; DescribeProblemObservationsAsResult(DescribeProblemObservationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeRuntimeVersionsResponse&gt; DescribeRuntimeVersions(DescribeRuntimeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of Synthetics canary runtime versions. For more information, see Canary Runtime Versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeRuntimeVersions(new DescribeRuntimeVersionsRequest());
    // TODO: Handle 'response' of type DescribeRuntimeVersionsResponse
}
catch (ApiException<DescribeRuntimeVersionsError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeRuntimeVersionsAsResult(new DescribeRuntimeVersionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeRuntimeVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRuntimeVersionsRequest](src/AmazonCloudwatch/Requests/Operations/DescribeRuntimeVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeRuntimeVersionsResponse](src/AmazonCloudwatch/Models/DescribeRuntimeVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeRuntimeVersionsError](src/AmazonCloudwatch/Errors/DescribeRuntimeVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeRuntimeVersionsResponse, DescribeRuntimeVersionsError&gt;&gt; DescribeRuntimeVersionsAsResult(DescribeRuntimeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateKmsKey(DisassociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates the specified KMS key from the specified log group or from all CloudWatch Logs Insights query results in the account. When you use DisassociateKmsKey, you specify either the logGroupName parameter or the resourceIdentifier parameter. You can't specify both of those parameters in the same operation. Specify the logGroupName parameter to stop using the KMS key to encrypt future log events ingested and stored in the log group. Instead, they will be encrypted with the default CloudWatch Logs method. The log events that were ingested while the key was associated with the log group are still encrypted with that key. Therefore, CloudWatch Logs will need permissions for the key whenever that data is accessed. Specify the resourceIdentifier parameter with the query-result resource to stop using the KMS key to encrypt the results of all future StartQuery operations in the account. They will instead be encrypted with the default CloudWatch Logs method. The results from queries that ran while the key was associated with the account are still encrypted with that key. Therefore, CloudWatch Logs will need permissions for the key whenever that data is accessed. It can take up to 5 mi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisassociateKmsKey(new DisassociateKmsKeyOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateKmsKey.Logs20140328DisassociateKmsKey,
    });
}
catch (ApiException<DisassociateKmsKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisassociateKmsKeyAsResult(new DisassociateKmsKeyOperationRequest
{
    XAmzTarget = XAmzTargetDisassociateKmsKey.Logs20140328DisassociateKmsKey,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateKmsKeyOperationRequest](src/AmazonCloudwatch/Requests/Operations/DisassociateKmsKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DisassociateKmsKeyError](src/AmazonCloudwatch/Errors/DisassociateKmsKeyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateKmsKeyError&gt;&gt; DisassociateKmsKeyAsResult(DisassociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateResource(DisassociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a canary from a group. You must run this operation in the Region where the canary exists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateResource(new DisassociateResourceRequest
    {
        GroupIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateResourceError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisassociateResourceAsResult(new DisassociateResourceRequest
{
    GroupIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateResourceRequest](src/AmazonCloudwatch/Requests/Operations/DisassociateResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DisassociateResourceError](src/AmazonCloudwatch/Errors/DisassociateResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateResourceError&gt;&gt; DisassociateResourceAsResult(DisassociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FilterLogEvents(FilterLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists log events from the specified log group. You can list all the log events or filter the results using one or more of the following: A filter pattern A time range The log stream name, or a log stream name prefix that matches multiple log streams You must have the logs:FilterLogEvents permission to perform this operation. You can specify the log group to search by using either logGroupIdentifier or logGroupName. You must include one of these two parameters, but you can't include both. FilterLogEvents is a paginated operation. Each page returned can contain up to 1 MB of log events or up to 10,000 log events. A returned page might only be partially full, or even empty. For example, if the result of a query would return 15,000 log events, the first page isn't guaranteed to have 10,000 log events even if they all fit into 1 MB. Partially full or empty pages don't necessarily mean that pagination is finished. If the results include a nextToken, there might be more log events available. You can return these additional log events by providing the nextToken in a subsequent FilterLogEvents operation. If the results don't include a nextToken, then pagination is finished. Specifying the l

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.FilterLogEvents(new FilterLogEventsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchOperationsApi.Logs20140328FilterLogEvents,
    });
}
catch (ApiException<FilterLogEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.FilterLogEventsAsResult(new FilterLogEventsOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchOperationsApi.Logs20140328FilterLogEvents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FilterLogEventsOperationRequest](src/AmazonCloudwatch/Requests/Operations/FilterLogEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[FilterLogEventsError](src/AmazonCloudwatch/Errors/FilterLogEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, FilterLogEventsError&gt;&gt; FilterLogEventsAsResult(FilterLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAppMonitorDataResponse&gt; GetAppMonitorData(GetAppMonitorDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the raw performance events that RUM has collected from your web application, so that you can do your own processing or analysis of this data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAppMonitorData(new GetAppMonitorDataRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetAppMonitorDataResponse
}
catch (ApiException<GetAppMonitorDataError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAppMonitorDataAsResult(new GetAppMonitorDataRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAppMonitorDataResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAppMonitorDataRequest](src/AmazonCloudwatch/Requests/Operations/GetAppMonitorDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAppMonitorDataResponse](src/AmazonCloudwatch/Models/GetAppMonitorDataResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetAppMonitorDataError](src/AmazonCloudwatch/Errors/GetAppMonitorDataError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAppMonitorDataResponse, GetAppMonitorDataError&gt;&gt; GetAppMonitorDataAsResult(GetAppMonitorDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCanaryRunsResponse&gt; GetCanaryRuns(GetCanaryRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of runs for a specified canary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCanaryRuns(new GetCanaryRunsRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetCanaryRunsResponse
}
catch (ApiException<GetCanaryRunsError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetCanaryRunsAsResult(new GetCanaryRunsRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetCanaryRunsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCanaryRunsRequest](src/AmazonCloudwatch/Requests/Operations/GetCanaryRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCanaryRunsResponse](src/AmazonCloudwatch/Models/GetCanaryRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetCanaryRunsError](src/AmazonCloudwatch/Errors/GetCanaryRunsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetCanaryRunsResponse, GetCanaryRunsError&gt;&gt; GetCanaryRunsAsResult(GetCanaryRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetHealthEventOutput&gt; GetHealthEvent(GetHealthEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information that Amazon CloudWatch Internet Monitor has created and stored about a health event for a specified monitor. This information includes the impacted locations, and all the information related to the event, by location. The information returned includes the impact on performance, availability, and round-trip time, information about the network providers (ASNs), the event type, and so on. Information rolled up at the global traffic level is also returned, including the impact type and total traffic impact.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetHealthEvent(new GetHealthEventRequest
    {
        MonitorName = "some example string",
        EventId = "some example string",
    });
    // TODO: Handle 'response' of type GetHealthEventOutput
}
catch (ApiException<GetHealthEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetHealthEventAsResult(new GetHealthEventRequest
{
    MonitorName = "some example string",
    EventId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetHealthEventOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHealthEventRequest](src/AmazonCloudwatch/Requests/Operations/GetHealthEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetHealthEventOutput](src/AmazonCloudwatch/Models/GetHealthEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetHealthEventError](src/AmazonCloudwatch/Errors/GetHealthEventError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetHealthEventOutput, GetHealthEventError&gt;&gt; GetHealthEventAsResult(GetHealthEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInstrumentationConfigurationResponse&gt; GetInstrumentationConfiguration(GetInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the details of a single instrumentation configuration identified by service, environment, signal type, and location. Use this to audit or display configuration details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetInstrumentationConfiguration(
        new GetInstrumentationConfigurationOperationRequest());
    // TODO: Handle 'response' of type GetInstrumentationConfigurationResponse
}
catch (ApiException<GetInstrumentationConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetInstrumentationConfigurationAsResult(
    new GetInstrumentationConfigurationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInstrumentationConfigurationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstrumentationConfigurationOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetInstrumentationConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInstrumentationConfigurationResponse](src/AmazonCloudwatch/Models/GetInstrumentationConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetInstrumentationConfigurationError](src/AmazonCloudwatch/Errors/GetInstrumentationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInstrumentationConfigurationResponse, GetInstrumentationConfigurationError&gt;&gt; GetInstrumentationConfigurationAsResult(GetInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInstrumentationConfigurationStatusResponse&gt; GetInstrumentationConfigurationStatus(GetInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the status history for a single instrumentation configuration during a specified time range. The response lists when the configuration was ACTIVE, READY, ERROR, or DISABLED. If no status or time window is provided, the operation defaults to ACTIVE events from the last hour.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetInstrumentationConfigurationStatus(
        new GetInstrumentationConfigurationStatusOperationRequest());
    // TODO: Handle 'response' of type GetInstrumentationConfigurationStatusResponse
}
catch (ApiException<GetInstrumentationConfigurationStatusError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetInstrumentationConfigurationStatusAsResult(
    new GetInstrumentationConfigurationStatusOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInstrumentationConfigurationStatusResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInstrumentationConfigurationStatusOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetInstrumentationConfigurationStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInstrumentationConfigurationStatusResponse](src/AmazonCloudwatch/Models/GetInstrumentationConfigurationStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetInstrumentationConfigurationStatusError](src/AmazonCloudwatch/Errors/GetInstrumentationConfigurationStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInstrumentationConfigurationStatusResponse, GetInstrumentationConfigurationStatusError&gt;&gt; GetInstrumentationConfigurationStatusAsResult(GetInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInternetEventOutput&gt; GetInternetEvent(GetInternetEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information that Amazon CloudWatch Internet Monitor has generated about an internet event. Internet Monitor displays information about recent global health events, called internet events, on a global outages map that is available to all Amazon Web Services customers. The information returned here includes the impacted location, when the event started and (if the event is over) ended, the type of event (PERFORMANCE or AVAILABILITY), and the status (ACTIVE or RESOLVED).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetInternetEvent(new GetInternetEventRequest
    {
        EventId = "some example string",
    });
    // TODO: Handle 'response' of type GetInternetEventOutput
}
catch (ApiException<GetInternetEventError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetInternetEventAsResult(new GetInternetEventRequest
{
    EventId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInternetEventOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInternetEventRequest](src/AmazonCloudwatch/Requests/Operations/GetInternetEventRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInternetEventOutput](src/AmazonCloudwatch/Models/GetInternetEventOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetInternetEventError](src/AmazonCloudwatch/Errors/GetInternetEventError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInternetEventOutput, GetInternetEventError&gt;&gt; GetInternetEventAsResult(GetInternetEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetLinkOutput&gt; GetLink(GetLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns complete information about one link. To use this operation, provide the link ARN. To retrieve a list of link ARNs, use ListLinks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetLink(new GetLinkOperationRequest());
    // TODO: Handle 'response' of type GetLinkOutput
}
catch (ApiException<GetLinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLinkAsResult(new GetLinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetLinkOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetLinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetLinkOutput](src/AmazonCloudwatch/Models/GetLinkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLinkError](src/AmazonCloudwatch/Errors/GetLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetLinkOutput, GetLinkError&gt;&gt; GetLinkAsResult(GetLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogEvents(GetLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists log events from the specified log stream. You can list all of the log events or filter using a time range. GetLogEvents is a paginated operation. Each page returned can contain up to 1 MB of log events or up to 10,000 log events. A returned page might only be partially full, or even empty. For example, if the result of a query would return 15,000 log events, the first page isn't guaranteed to have 10,000 log events even if they all fit into 1 MB. Partially full or empty pages don't necessarily mean that pagination is finished. As long as the nextBackwardToken or nextForwardToken returned is NOT equal to the nextToken that you passed into the API call, there might be more log events available. The token that you use depends on the direction you want to move in along the log stream. The returned tokens are never null. If you set startFromHead to true and you don’t include endTime in your request, you can end up in a situation where the pagination doesn't terminate. This can happen when the new log events are being added to the target log streams faster than they are being read. This situation is a good use case for the CloudWatch Logs Live Tail feature. If you are using CloudWa

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetLogEvents(new GetLogEventsOperationRequest
    {
        XAmzTarget = XAmzTargetGetLogEvents.Logs20140328GetLogEvents,
    });
}
catch (ApiException<GetLogEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLogEventsAsResult(new GetLogEventsOperationRequest
{
    XAmzTarget = XAmzTargetGetLogEvents.Logs20140328GetLogEvents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogEventsOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetLogEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLogEventsError](src/AmazonCloudwatch/Errors/GetLogEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLogEventsError&gt;&gt; GetLogEventsAsResult(GetLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogFields(GetLogFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Discovers available fields for a specific data source and type. The response includes any field modifications introduced through pipelines, such as new fields or changed field types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetLogFields(new GetLogFieldsOperationRequest
    {
        XAmzTarget = XAmzTargetGetLogFields.Logs20140328GetLogFields,
    });
}
catch (ApiException<GetLogFieldsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLogFieldsAsResult(new GetLogFieldsOperationRequest
{
    XAmzTarget = XAmzTargetGetLogFields.Logs20140328GetLogFields,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogFieldsOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetLogFieldsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLogFieldsError](src/AmazonCloudwatch/Errors/GetLogFieldsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLogFieldsError&gt;&gt; GetLogFieldsAsResult(GetLogFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogGroupFields(GetLogGroupFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the fields that are included in log events in the specified log group. Includes the percentage of log events that contain each field. The search is limited to a time period that you specify. This operation is used for discovering fields within log group events. For discovering fields across data sources, use the GetLogFields operation. You can specify the log group to search by using either logGroupIdentifier or logGroupName. You must specify one of these parameters, but you can't specify both. In the results, fields that start with @ are fields generated by CloudWatch Logs. For example, @timestamp is the timestamp of each log event. For more information about the fields that are generated by CloudWatch logs, see Supported Logs and Discovered Fields. The response results are sorted by the frequency percentage, starting with the highest percentage. If you are using CloudWatch cross-account observability, you can use this operation in a monitoring account and view data from the linked source accounts. For more information, see CloudWatch cross-account observability.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetLogGroupFields(new GetLogGroupFieldsOperationRequest
    {
        XAmzTarget = XAmzTargetGetLogGroupFields.Logs20140328GetLogGroupFields,
    });
}
catch (ApiException<GetLogGroupFieldsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLogGroupFieldsAsResult(new GetLogGroupFieldsOperationRequest
{
    XAmzTarget = XAmzTargetGetLogGroupFields.Logs20140328GetLogGroupFields,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogGroupFieldsOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetLogGroupFieldsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLogGroupFieldsError](src/AmazonCloudwatch/Errors/GetLogGroupFieldsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLogGroupFieldsError&gt;&gt; GetLogGroupFieldsAsResult(GetLogGroupFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogObject(GetLogObjectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a large logging object (LLO) and streams it back. This API is used to fetch the content of large portions of log events that have been ingested through the PutOpenTelemetryLogs API. When log events contain fields that would cause the total event size to exceed 1MB, CloudWatch Logs automatically processes up to 10 fields, starting with the largest fields. Each field is truncated as needed to keep the total event size as close to 1MB as possible. The excess portions are stored as Large Log Objects (LLOs) and these fields are processed separately and LLO reference system fields (in the format @ptr.$[path.to.field]) are added. The path in the reference field reflects the original JSON structure where the large field was located. For example, this could be @ptr.$['input']['message'], @ptr.$['AAA']['BBB']['CCC']['DDD'], @ptr.$['AAA'], or any other path matching your log structure. The GetLogObject API routes requests using SDK host prefix injection. SDK versions released before April 1, 2026 route to streaming-logs.Region.amazonaws.com, which does not support VPC endpoints. SDK versions released on or after April 1, 2026 route to stream-logs.Region.amazonaws.com, which supports

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetLogObject(new GetLogObjectOperationRequest
    {
        XAmzTarget = XAmzTargetGetLogObject.Logs20140328GetLogObject,
    });
}
catch (ApiException<GetLogObjectError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLogObjectAsResult(new GetLogObjectOperationRequest
{
    XAmzTarget = XAmzTargetGetLogObject.Logs20140328GetLogObject,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogObjectOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetLogObjectOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLogObjectError](src/AmazonCloudwatch/Errors/GetLogObjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLogObjectError&gt;&gt; GetLogObjectAsResult(GetLogObjectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogRecord(GetLogRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all of the fields and values of a single log event. All fields are retrieved, even if the original query that produced the logRecordPointer retrieved only a subset of fields. Fields are returned as field name/field value pairs. The full unparsed log event is returned within @message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetLogRecord(new GetLogRecordOperationRequest
    {
        XAmzTarget = XAmzTargetGetLogRecord.Logs20140328GetLogRecord,
    });
}
catch (ApiException<GetLogRecordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetLogRecordAsResult(new GetLogRecordOperationRequest
{
    XAmzTarget = XAmzTargetGetLogRecord.Logs20140328GetLogRecord,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogRecordOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetLogRecordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetLogRecordError](src/AmazonCloudwatch/Errors/GetLogRecordError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetLogRecordError&gt;&gt; GetLogRecordAsResult(GetLogRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryResults(GetQueryResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the results from the specified query. Only the fields requested in the query are returned, along with a @ptr field, which is the identifier for the log record. You can use the value of @ptr in a GetLogRecord operation to get the full log record. GetQueryResults does not start running a query. To run a query, use StartQuery. For more information about how long results of previous queries are available, see CloudWatch Logs quotas. If the value of the Status field in the output is Running, this operation returns only partial results. If you see a value of Scheduled or Running for the status, you can retry the operation later to see the final results. This operation is used both for retrieving results from interactive queries and from automated scheduled query executions. Scheduled queries use GetQueryResults internally to retrieve query results for processing and delivery to configured destinations. You can retrieve up to 100,000 log event results from a query, if available, by using pagination. Use the nextToken returned in the response to request additional pages of results, with each page returning up to 10,000 log events. This is only supported for Logs Insights QL and is

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetQueryResults(new GetQueryResultsOperationRequest
    {
        XAmzTarget = XAmzTargetGetQueryResults.Logs20140328GetQueryResults,
    });
}
catch (ApiException<GetQueryResultsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryResultsAsResult(new GetQueryResultsOperationRequest
{
    XAmzTarget = XAmzTargetGetQueryResults.Logs20140328GetQueryResults,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryResultsOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetQueryResultsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetQueryResultsError](src/AmazonCloudwatch/Errors/GetQueryResultsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetQueryResultsError&gt;&gt; GetQueryResultsAsResult(GetQueryResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueryResultsOutput&gt; GetQueryResultsAmazonCloudWatchOperationsApi(GetQueryResultsAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the data for a query with the Amazon CloudWatch Internet Monitor query interface. Specify the query that you want to return results for by providing a QueryId and a monitor name. For more information about using the query interface, including examples, see Using the Amazon CloudWatch Internet Monitor query interface in the Amazon CloudWatch Internet Monitor User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetQueryResultsAmazonCloudWatchOperationsApi(
        new GetQueryResultsAmazonCloudWatchOperationsApiRequest
        {
            MonitorName = "some example string",
            QueryId = "some example string",
        });
    // TODO: Handle 'response' of type GetQueryResultsOutput
}
catch (ApiException<GetQueryResultsAmazonCloudWatchOperationsApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryResultsAmazonCloudWatchOperationsApiAsResult(
    new GetQueryResultsAmazonCloudWatchOperationsApiRequest
    {
        MonitorName = "some example string",
        QueryId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueryResultsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryResultsAmazonCloudWatchOperationsApiRequest](src/AmazonCloudwatch/Requests/Operations/GetQueryResultsAmazonCloudWatchOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueryResultsOutput](src/AmazonCloudwatch/Models/GetQueryResultsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetQueryResultsAmazonCloudWatchOperationsApiError](src/AmazonCloudwatch/Errors/GetQueryResultsAmazonCloudWatchOperationsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueryResultsOutput, GetQueryResultsAmazonCloudWatchOperationsApiError&gt;&gt; GetQueryResultsAmazonCloudWatchOperationsApiAsResult(GetQueryResultsAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetQueryStatusOutput&gt; GetQueryStatus(GetQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current status of a query for the Amazon CloudWatch Internet Monitor query interface, for a specified query ID and monitor. When you run a query, check the status to make sure that the query has SUCCEEDED before you review the results. QUEUED: The query is scheduled to run. RUNNING: The query is in progress but not complete. SUCCEEDED: The query completed sucessfully. FAILED: The query failed due to an error. CANCELED: The query was canceled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetQueryStatus(new GetQueryStatusRequest
    {
        MonitorName = "some example string",
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type GetQueryStatusOutput
}
catch (ApiException<GetQueryStatusError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetQueryStatusAsResult(new GetQueryStatusRequest
{
    MonitorName = "some example string",
    QueryId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetQueryStatusOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryStatusRequest](src/AmazonCloudwatch/Requests/Operations/GetQueryStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetQueryStatusOutput](src/AmazonCloudwatch/Models/GetQueryStatusOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetQueryStatusError](src/AmazonCloudwatch/Errors/GetQueryStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetQueryStatusOutput, GetQueryStatusError&gt;&gt; GetQueryStatusAsResult(GetQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetScheduledQueryHistory(GetScheduledQueryHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the execution history of a scheduled query within a specified time range, including query results and destination processing status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetScheduledQueryHistory(new GetScheduledQueryHistoryOperationRequest
    {
        XAmzTarget = XAmzTargetGetScheduledQueryHistory.Logs20140328GetScheduledQueryHistory,
    });
}
catch (ApiException<GetScheduledQueryHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetScheduledQueryHistoryAsResult(new GetScheduledQueryHistoryOperationRequest
{
    XAmzTarget = XAmzTargetGetScheduledQueryHistory.Logs20140328GetScheduledQueryHistory,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduledQueryHistoryOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetScheduledQueryHistoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetScheduledQueryHistoryError](src/AmazonCloudwatch/Errors/GetScheduledQueryHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetScheduledQueryHistoryError&gt;&gt; GetScheduledQueryHistoryAsResult(GetScheduledQueryHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServiceOutput&gt; GetService(GetServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a service discovered by Application Signals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetService(new GetServiceRequest
    {
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type GetServiceOutput
}
catch (ApiException<GetServiceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetServiceAsResult(new GetServiceRequest
{
    StartTime = "some example string",
    EndTime = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetServiceOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceRequest](src/AmazonCloudwatch/Requests/Operations/GetServiceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetServiceOutput](src/AmazonCloudwatch/Models/GetServiceOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetServiceError](src/AmazonCloudwatch/Errors/GetServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetServiceOutput, GetServiceError&gt;&gt; GetServiceAsResult(GetServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSinkOutput&gt; GetSink(GetSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns complete information about one monitoring account sink. To use this operation, provide the sink ARN. To retrieve a list of sink ARNs, use ListSinks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSink(new GetSinkOperationRequest());
    // TODO: Handle 'response' of type GetSinkOutput
}
catch (ApiException<GetSinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSinkAsResult(new GetSinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSinkOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetSinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSinkOutput](src/AmazonCloudwatch/Models/GetSinkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetSinkError](src/AmazonCloudwatch/Errors/GetSinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSinkOutput, GetSinkError&gt;&gt; GetSinkAsResult(GetSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSinkPolicyOutput&gt; GetSinkPolicy(GetSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current sink policy attached to this sink. The sink policy specifies what accounts can attach to this sink as source accounts, and what types of data they can share.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetSinkPolicy(new GetSinkPolicyOperationRequest());
    // TODO: Handle 'response' of type GetSinkPolicyOutput
}
catch (ApiException<GetSinkPolicyError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetSinkPolicyAsResult(new GetSinkPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSinkPolicyOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSinkPolicyOperationRequest](src/AmazonCloudwatch/Requests/Operations/GetSinkPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSinkPolicyOutput](src/AmazonCloudwatch/Models/GetSinkPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetSinkPolicyError](src/AmazonCloudwatch/Errors/GetSinkPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSinkPolicyOutput, GetSinkPolicyError&gt;&gt; GetSinkPolicyAsResult(GetSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetStorageTierPolicy(GetStorageTierPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the storage tier policy for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetStorageTierPolicy(new GetStorageTierPolicyRequest
    {
        XAmzTarget = XAmzTargetGetStorageTierPolicy.Logs20140328GetStorageTierPolicy,
    });
}
catch (ApiException<GetStorageTierPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetStorageTierPolicyAsResult(new GetStorageTierPolicyRequest
{
    XAmzTarget = XAmzTargetGetStorageTierPolicy.Logs20140328GetStorageTierPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStorageTierPolicyRequest](src/AmazonCloudwatch/Requests/Operations/GetStorageTierPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetStorageTierPolicyError](src/AmazonCloudwatch/Errors/GetStorageTierPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetStorageTierPolicyError&gt;&gt; GetStorageTierPolicyAsResult(GetStorageTierPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAggregateLogGroupSummaries(ListAggregateLogGroupSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an aggregate summary of all log groups in the Region grouped by specified data source characteristics. Supports optional filtering by log group class, name patterns, and data sources. If you perform this action in a monitoring account, you can also return aggregated summaries of log groups from source accounts that are linked to the monitoring account. For more information about using cross-account observability to set up monitoring accounts and source accounts, see CloudWatch cross-account observability. The operation aggregates log groups by data source name and type and optionally format, providing counts of log groups that share these characteristics. The operation paginates results. By default, it returns up to 50 results and includes a token to retrieve more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAggregateLogGroupSummaries(new ListAggregateLogGroupSummariesOperationRequest
    {
        XAmzTarget = XAmzTargetListAggregateLogGroupSummaries.Logs20140328ListAggregateLogGroupSummaries,
    });
}
catch (ApiException<ListAggregateLogGroupSummariesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAggregateLogGroupSummariesAsResult(
    new ListAggregateLogGroupSummariesOperationRequest
    {
        XAmzTarget = XAmzTargetListAggregateLogGroupSummaries.Logs20140328ListAggregateLogGroupSummaries,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAggregateLogGroupSummariesOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListAggregateLogGroupSummariesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAggregateLogGroupSummariesError](src/AmazonCloudwatch/Errors/ListAggregateLogGroupSummariesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAggregateLogGroupSummariesError&gt;&gt; ListAggregateLogGroupSummariesAsResult(ListAggregateLogGroupSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAnomalies(ListAnomaliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of anomalies that log anomaly detectors have found. For details about the structure format of each anomaly object that is returned, see the example in this section.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAnomalies(new ListAnomaliesOperationRequest
    {
        XAmzTarget = XAmzTargetListAnomalies.Logs20140328ListAnomalies,
    });
}
catch (ApiException<ListAnomaliesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAnomaliesAsResult(new ListAnomaliesOperationRequest
{
    XAmzTarget = XAmzTargetListAnomalies.Logs20140328ListAnomalies,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAnomaliesOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListAnomaliesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAnomaliesError](src/AmazonCloudwatch/Errors/ListAnomaliesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAnomaliesError&gt;&gt; ListAnomaliesAsResult(ListAnomaliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAppMonitorsResponse&gt; ListAppMonitors2(ListAppMonitors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the Amazon CloudWatch RUM app monitors in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAppMonitors2(new ListAppMonitors2Request());
    // TODO: Handle 'response' of type ListAppMonitorsResponse
}
catch (ApiException<ListAppMonitors2Error> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAppMonitors2AsResult(new ListAppMonitors2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAppMonitorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAppMonitors2Request](src/AmazonCloudwatch/Requests/Operations/ListAppMonitors2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAppMonitorsResponse](src/AmazonCloudwatch/Models/ListAppMonitorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAppMonitors2Error](src/AmazonCloudwatch/Errors/ListAppMonitors2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAppMonitorsResponse, ListAppMonitors2Error&gt;&gt; ListAppMonitors2AsResult(ListAppMonitors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssociatedGroupsResponse&gt; ListAssociatedGroups2(ListAssociatedGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the groups that the specified canary is associated with. The canary that you specify must be in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAssociatedGroups2(new ListAssociatedGroups2Request
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListAssociatedGroupsResponse
}
catch (ApiException<ListAssociatedGroups2Error> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAssociatedGroups2AsResult(new ListAssociatedGroups2Request
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssociatedGroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAssociatedGroups2Request](src/AmazonCloudwatch/Requests/Operations/ListAssociatedGroups2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssociatedGroupsResponse](src/AmazonCloudwatch/Models/ListAssociatedGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAssociatedGroups2Error](src/AmazonCloudwatch/Errors/ListAssociatedGroups2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssociatedGroupsResponse, ListAssociatedGroups2Error&gt;&gt; ListAssociatedGroups2AsResult(ListAssociatedGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAttachedLinksOutput&gt; ListAttachedLinks(ListAttachedLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of source account links that are linked to this monitoring account sink. To use this operation, provide the sink ARN. To retrieve a list of sink ARNs, use ListSinks. To find a list of links for one source account, use ListLinks.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAttachedLinks(new ListAttachedLinksOperationRequest());
    // TODO: Handle 'response' of type ListAttachedLinksOutput
}
catch (ApiException<ListAttachedLinksError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAttachedLinksAsResult(new ListAttachedLinksOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAttachedLinksOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttachedLinksOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListAttachedLinksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAttachedLinksOutput](src/AmazonCloudwatch/Models/ListAttachedLinksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAttachedLinksError](src/AmazonCloudwatch/Errors/ListAttachedLinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAttachedLinksOutput, ListAttachedLinksError&gt;&gt; ListAttachedLinksAsResult(ListAttachedLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAuditFindingsOutput&gt; ListAuditFindings(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of audit findings that provide automated analysis of service behavior and root cause analysis. These findings help identify the most significant observations about your services, including performance issues, anomalies, and potential problems. The findings are generated using heuristic algorithms based on established troubleshooting patterns.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListAuditFindings(new ListAuditFindingsRequest
    {
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type ListAuditFindingsOutput
}
catch (ApiException<ListAuditFindingsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAuditFindingsAsResult(new ListAuditFindingsRequest
{
    StartTime = "some example string",
    EndTime = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAuditFindingsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAuditFindingsRequest](src/AmazonCloudwatch/Requests/Operations/ListAuditFindingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAuditFindingsOutput](src/AmazonCloudwatch/Models/ListAuditFindingsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListAuditFindingsError](src/AmazonCloudwatch/Errors/ListAuditFindingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAuditFindingsOutput, ListAuditFindingsError&gt;&gt; ListAuditFindingsAsResult(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListConfigurationHistory(ListConfigurationHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the INFO, WARN, and ERROR events for periodic configuration updates performed by Application Insights. Examples of events represented are: INFO: creating a new alarm or updating an alarm threshold. WARN: alarm not created due to insufficient data points used to predict thresholds. ERROR: alarm not created due to permission errors or exceeding quotas.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListConfigurationHistory(new ListConfigurationHistoryOperationRequest
    {
        XAmzTarget = XAmzTargetListConfigurationHistory.Ec2WindowsBarleyServiceListConfigurationHistory,
    });
}
catch (ApiException<ListConfigurationHistoryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListConfigurationHistoryAsResult(new ListConfigurationHistoryOperationRequest
{
    XAmzTarget = XAmzTargetListConfigurationHistory.Ec2WindowsBarleyServiceListConfigurationHistory,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConfigurationHistoryOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListConfigurationHistoryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListConfigurationHistoryError](src/AmazonCloudwatch/Errors/ListConfigurationHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListConfigurationHistoryError&gt;&gt; ListConfigurationHistoryAsResult(ListConfigurationHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEntityEventsOutput&gt; ListEntityEvents(ListEntityEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of change events for a specific entity, such as deployments, configuration changes, or other state-changing activities. This operation helps track the history of changes that may have affected service performance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListEntityEvents(new ListEntityEventsRequest());
    // TODO: Handle 'response' of type ListEntityEventsOutput
}
catch (ApiException<ListEntityEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListEntityEventsAsResult(new ListEntityEventsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEntityEventsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEntityEventsRequest](src/AmazonCloudwatch/Requests/Operations/ListEntityEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEntityEventsOutput](src/AmazonCloudwatch/Models/ListEntityEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListEntityEventsError](src/AmazonCloudwatch/Errors/ListEntityEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEntityEventsOutput, ListEntityEventsError&gt;&gt; ListEntityEventsAsResult(ListEntityEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupResourcesResponse&gt; ListGroupResources(ListGroupResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns a list of the ARNs of the canaries that are associated with the specified group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListGroupResources(new ListGroupResourcesRequest
    {
        GroupIdentifier = "some example string",
    });
    // TODO: Handle 'response' of type ListGroupResourcesResponse
}
catch (ApiException<ListGroupResourcesError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListGroupResourcesAsResult(new ListGroupResourcesRequest
{
    GroupIdentifier = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupResourcesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupResourcesRequest](src/AmazonCloudwatch/Requests/Operations/ListGroupResourcesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupResourcesResponse](src/AmazonCloudwatch/Models/ListGroupResourcesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListGroupResourcesError](src/AmazonCloudwatch/Errors/ListGroupResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupResourcesResponse, ListGroupResourcesError&gt;&gt; ListGroupResourcesAsResult(ListGroupResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupingAttributeDefinitionsOutput&gt; ListGroupingAttributeDefinitions(ListGroupingAttributeDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current grouping configuration for this account, including all custom grouping attribute definitions that have been configured. These definitions determine how services are logically grouped based on telemetry attributes, Amazon Web Services tags, or predefined mappings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListGroupingAttributeDefinitions(
        new ListGroupingAttributeDefinitionsRequest());
    // TODO: Handle 'response' of type ListGroupingAttributeDefinitionsOutput
}
catch (ApiException<ListGroupingAttributeDefinitionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListGroupingAttributeDefinitionsAsResult(
    new ListGroupingAttributeDefinitionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupingAttributeDefinitionsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupingAttributeDefinitionsRequest](src/AmazonCloudwatch/Requests/Operations/ListGroupingAttributeDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupingAttributeDefinitionsOutput](src/AmazonCloudwatch/Models/ListGroupingAttributeDefinitionsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListGroupingAttributeDefinitionsError](src/AmazonCloudwatch/Errors/ListGroupingAttributeDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupingAttributeDefinitionsOutput, ListGroupingAttributeDefinitionsError&gt;&gt; ListGroupingAttributeDefinitionsAsResult(ListGroupingAttributeDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListGroupsResponse&gt; ListGroups2(ListGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all groups in the account, displaying their names, unique IDs, and ARNs. The groups from all Regions are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListGroups2(new ListGroups2Request());
    // TODO: Handle 'response' of type ListGroupsResponse
}
catch (ApiException<ListGroups2Error> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListGroups2AsResult(new ListGroups2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListGroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroups2Request](src/AmazonCloudwatch/Requests/Operations/ListGroups2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListGroupsResponse](src/AmazonCloudwatch/Models/ListGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListGroups2Error](src/AmazonCloudwatch/Errors/ListGroups2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListGroupsResponse, ListGroups2Error&gt;&gt; ListGroups2AsResult(ListGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListHealthEventsOutput&gt; ListHealthEvents(ListHealthEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all health events for a monitor in Amazon CloudWatch Internet Monitor. Returns information for health events including the event start and end times, and the status. Health events that have start times during the time frame that is requested are not included in the list of health events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListHealthEvents(new ListHealthEventsRequest
    {
        MonitorName = "some example string",
    });
    // TODO: Handle 'response' of type ListHealthEventsOutput
}
catch (ApiException<ListHealthEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListHealthEventsAsResult(new ListHealthEventsRequest
{
    MonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListHealthEventsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListHealthEventsRequest](src/AmazonCloudwatch/Requests/Operations/ListHealthEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListHealthEventsOutput](src/AmazonCloudwatch/Models/ListHealthEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListHealthEventsError](src/AmazonCloudwatch/Errors/ListHealthEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListHealthEventsOutput, ListHealthEventsError&gt;&gt; ListHealthEventsAsResult(ListHealthEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;InstrumentationConfigurationsPage&gt; ListInstrumentationConfigurations(ListInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all active instrumentation configurations for a service and environment. SDKs use this operation to sync configurations and apply client-side filters locally. Include the previous SyncedAt value to perform incremental syncs. When no changes are detected, the response sets Changed to false and omits configuration details.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListInstrumentationConfigurations(
        new ListInstrumentationConfigurationsOperationRequest());
    // TODO: Handle 'response' of type InstrumentationConfigurationsPage
}
catch (ApiException<ListInstrumentationConfigurationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListInstrumentationConfigurationsAsResult(
    new ListInstrumentationConfigurationsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type InstrumentationConfigurationsPage
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInstrumentationConfigurationsOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListInstrumentationConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[InstrumentationConfigurationsPage](src/AmazonCloudwatch/Models/InstrumentationConfigurationsPage.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListInstrumentationConfigurationsError](src/AmazonCloudwatch/Errors/ListInstrumentationConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;InstrumentationConfigurationsPage, ListInstrumentationConfigurationsError&gt;&gt; ListInstrumentationConfigurationsAsResult(ListInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListInternetEventsOutput&gt; ListInternetEvents(ListInternetEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists internet events that cause performance or availability issues for client locations. Amazon CloudWatch Internet Monitor displays information about recent global health events, called internet events, on a global outages map that is available to all Amazon Web Services customers. You can constrain the list of internet events returned by providing a start time and end time to define a total time frame for events you want to list. Both start time and end time specify the time when an event started. End time is optional. If you don't include it, the default end time is the current time. You can also limit the events returned to a specific status (ACTIVE or RESOLVED) or type (PERFORMANCE or AVAILABILITY).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListInternetEvents(new ListInternetEventsRequest());
    // TODO: Handle 'response' of type ListInternetEventsOutput
}
catch (ApiException<ListInternetEventsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListInternetEventsAsResult(new ListInternetEventsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListInternetEventsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInternetEventsRequest](src/AmazonCloudwatch/Requests/Operations/ListInternetEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListInternetEventsOutput](src/AmazonCloudwatch/Models/ListInternetEventsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListInternetEventsError](src/AmazonCloudwatch/Errors/ListInternetEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListInternetEventsOutput, ListInternetEventsError&gt;&gt; ListInternetEventsAsResult(ListInternetEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListLinksOutput&gt; ListLinks(ListLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation in a source account to return a list of links to monitoring account sinks that this source account has. To find a list of links for one monitoring account sink, use ListAttachedLinks from within the monitoring account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListLinks(new ListLinksOperationRequest());
    // TODO: Handle 'response' of type ListLinksOutput
}
catch (ApiException<ListLinksError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListLinksAsResult(new ListLinksOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListLinksOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLinksOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListLinksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListLinksOutput](src/AmazonCloudwatch/Models/ListLinksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListLinksError](src/AmazonCloudwatch/Errors/ListLinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListLinksOutput, ListLinksError&gt;&gt; ListLinksAsResult(ListLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListLogPatternSets(ListLogPatternSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the log pattern sets in the specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListLogPatternSets(new ListLogPatternSetsOperationRequest
    {
        XAmzTarget = XAmzTargetListLogPatternSets.Ec2WindowsBarleyServiceListLogPatternSets,
    });
}
catch (ApiException<ListLogPatternSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListLogPatternSetsAsResult(new ListLogPatternSetsOperationRequest
{
    XAmzTarget = XAmzTargetListLogPatternSets.Ec2WindowsBarleyServiceListLogPatternSets,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListLogPatternSetsOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListLogPatternSetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListLogPatternSetsError](src/AmazonCloudwatch/Errors/ListLogPatternSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListLogPatternSetsError&gt;&gt; ListLogPatternSetsAsResult(ListLogPatternSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceDependenciesOutput&gt; ListServiceDependencies(ListServiceDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of service dependencies of the service that you specify. A dependency is an infrastructure component that an operation of this service connects with. Dependencies can include Amazon Web Services services, Amazon Web Services resources, and third-party services.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServiceDependencies(new ListServiceDependenciesRequest
    {
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type ListServiceDependenciesOutput
}
catch (ApiException<ListServiceDependenciesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServiceDependenciesAsResult(new ListServiceDependenciesRequest
{
    StartTime = "some example string",
    EndTime = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceDependenciesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceDependenciesRequest](src/AmazonCloudwatch/Requests/Operations/ListServiceDependenciesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceDependenciesOutput](src/AmazonCloudwatch/Models/ListServiceDependenciesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceDependenciesError](src/AmazonCloudwatch/Errors/ListServiceDependenciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceDependenciesOutput, ListServiceDependenciesError&gt;&gt; ListServiceDependenciesAsResult(ListServiceDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceDependentsOutput&gt; ListServiceDependents(ListServiceDependentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of dependents that invoked the specified service during the provided time range. Dependents include other services, CloudWatch Synthetics canaries, and clients that are instrumented with CloudWatch RUM app monitors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServiceDependents(new ListServiceDependentsRequest
    {
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type ListServiceDependentsOutput
}
catch (ApiException<ListServiceDependentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServiceDependentsAsResult(new ListServiceDependentsRequest
{
    StartTime = "some example string",
    EndTime = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceDependentsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceDependentsRequest](src/AmazonCloudwatch/Requests/Operations/ListServiceDependentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceDependentsOutput](src/AmazonCloudwatch/Models/ListServiceDependentsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceDependentsError](src/AmazonCloudwatch/Errors/ListServiceDependentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceDependentsOutput, ListServiceDependentsError&gt;&gt; ListServiceDependentsAsResult(ListServiceDependentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceLevelObjectiveExclusionWindowsOutput&gt; ListServiceLevelObjectiveExclusionWindows(ListServiceLevelObjectiveExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves all exclusion windows configured for a specific SLO.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServiceLevelObjectiveExclusionWindows(
        new ListServiceLevelObjectiveExclusionWindowsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ListServiceLevelObjectiveExclusionWindowsOutput
}
catch (ApiException<ListServiceLevelObjectiveExclusionWindowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServiceLevelObjectiveExclusionWindowsAsResult(
    new ListServiceLevelObjectiveExclusionWindowsRequest { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceLevelObjectiveExclusionWindowsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceLevelObjectiveExclusionWindowsRequest](src/AmazonCloudwatch/Requests/Operations/ListServiceLevelObjectiveExclusionWindowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceLevelObjectiveExclusionWindowsOutput](src/AmazonCloudwatch/Models/ListServiceLevelObjectiveExclusionWindowsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceLevelObjectiveExclusionWindowsError](src/AmazonCloudwatch/Errors/ListServiceLevelObjectiveExclusionWindowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceLevelObjectiveExclusionWindowsOutput, ListServiceLevelObjectiveExclusionWindowsError&gt;&gt; ListServiceLevelObjectiveExclusionWindowsAsResult(ListServiceLevelObjectiveExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceLevelObjectivesOutput&gt; ListServiceLevelObjectives(ListServiceLevelObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of SLOs created in this account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServiceLevelObjectives(new ListServiceLevelObjectivesRequest());
    // TODO: Handle 'response' of type ListServiceLevelObjectivesOutput
}
catch (ApiException<ListServiceLevelObjectivesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServiceLevelObjectivesAsResult(new ListServiceLevelObjectivesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceLevelObjectivesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceLevelObjectivesRequest](src/AmazonCloudwatch/Requests/Operations/ListServiceLevelObjectivesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceLevelObjectivesOutput](src/AmazonCloudwatch/Models/ListServiceLevelObjectivesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceLevelObjectivesError](src/AmazonCloudwatch/Errors/ListServiceLevelObjectivesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceLevelObjectivesOutput, ListServiceLevelObjectivesError&gt;&gt; ListServiceLevelObjectivesAsResult(ListServiceLevelObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceOperationsOutput&gt; ListServiceOperations(ListServiceOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the operations of this service that have been discovered by Application Signals. Only the operations that were invoked during the specified time range are returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServiceOperations(new ListServiceOperationsRequest
    {
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type ListServiceOperationsOutput
}
catch (ApiException<ListServiceOperationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServiceOperationsAsResult(new ListServiceOperationsRequest
{
    StartTime = "some example string",
    EndTime = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceOperationsOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceOperationsRequest](src/AmazonCloudwatch/Requests/Operations/ListServiceOperationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceOperationsOutput](src/AmazonCloudwatch/Models/ListServiceOperationsOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceOperationsError](src/AmazonCloudwatch/Errors/ListServiceOperationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceOperationsOutput, ListServiceOperationsError&gt;&gt; ListServiceOperationsAsResult(ListServiceOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceStatesOutput&gt; ListServiceStates(ListServiceStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the last deployment and other change states of services. This API provides visibility into recent changes that may have affected service performance, helping with troubleshooting and change correlation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServiceStates(new ListServiceStatesRequest());
    // TODO: Handle 'response' of type ListServiceStatesOutput
}
catch (ApiException<ListServiceStatesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServiceStatesAsResult(new ListServiceStatesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceStatesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceStatesRequest](src/AmazonCloudwatch/Requests/Operations/ListServiceStatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceStatesOutput](src/AmazonCloudwatch/Models/ListServiceStatesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceStatesError](src/AmazonCloudwatch/Errors/ListServiceStatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceStatesOutput, ListServiceStatesError&gt;&gt; ListServiceStatesAsResult(ListServiceStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServicesOutput&gt; ListServices(ListServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of services that have been discovered by Application Signals. A service represents a minimum logical and transactional unit that completes a business function. Services are discovered through Application Signals instrumentation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListServices(new ListServicesRequest
    {
        StartTime = "some example string",
        EndTime = "some example string",
    });
    // TODO: Handle 'response' of type ListServicesOutput
}
catch (ApiException<ListServicesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServicesAsResult(new ListServicesRequest
{
    StartTime = "some example string",
    EndTime = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServicesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServicesRequest](src/AmazonCloudwatch/Requests/Operations/ListServicesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServicesOutput](src/AmazonCloudwatch/Models/ListServicesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServicesError](src/AmazonCloudwatch/Errors/ListServicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServicesOutput, ListServicesError&gt;&gt; ListServicesAsResult(ListServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSinksOutput&gt; ListSinks(ListSinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation in a monitoring account to return the list of sinks created in that account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListSinks(new ListSinksOperationRequest());
    // TODO: Handle 'response' of type ListSinksOutput
}
catch (ApiException<ListSinksError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListSinksAsResult(new ListSinksOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSinksOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSinksOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListSinksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSinksOutput](src/AmazonCloudwatch/Models/ListSinksOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListSinksError](src/AmazonCloudwatch/Errors/ListSinksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSinksOutput, ListSinksError&gt;&gt; ListSinksAsResult(ListSinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsLogGroup(ListTagsLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The ListTagsLogGroup operation is on the path to deprecation. We recommend that you use ListTagsForResource instead. Lists the tags for the specified log group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsLogGroup(new ListTagsLogGroupOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsLogGroup.Logs20140328ListTagsLogGroup,
    });
}
catch (ApiException<ListTagsLogGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTagsLogGroupAsResult(new ListTagsLogGroupOperationRequest
{
    XAmzTarget = XAmzTargetListTagsLogGroup.Logs20140328ListTagsLogGroup,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsLogGroupOperationRequest](src/AmazonCloudwatch/Requests/Operations/ListTagsLogGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListTagsLogGroupError](src/AmazonCloudwatch/Errors/ListTagsLogGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsLogGroupError&gt;&gt; ListTagsLogGroupAsResult(ListTagsLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutBearerTokenAuthentication(PutBearerTokenAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables or disables bearer token authentication for the specified log group. When enabled on a log group, bearer token authentication is enabled on operations until it is explicitly disabled. For information about the parameters that are common to all actions, see Common Parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutBearerTokenAuthentication(new PutBearerTokenAuthenticationOperationRequest
    {
        XAmzTarget = XAmzTargetPutBearerTokenAuthentication.Logs20140328PutBearerTokenAuthentication,
    });
}
catch (ApiException<PutBearerTokenAuthenticationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutBearerTokenAuthenticationAsResult(
    new PutBearerTokenAuthenticationOperationRequest
    {
        XAmzTarget = XAmzTargetPutBearerTokenAuthentication.Logs20140328PutBearerTokenAuthentication,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutBearerTokenAuthenticationOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutBearerTokenAuthenticationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutBearerTokenAuthenticationError](src/AmazonCloudwatch/Errors/PutBearerTokenAuthenticationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutBearerTokenAuthenticationError&gt;&gt; PutBearerTokenAuthenticationAsResult(PutBearerTokenAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDestinationPolicy(PutDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an access policy associated with an existing destination. An access policy is an IAM policy document that is used to authorize claims to register a subscription filter against a given destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutDestinationPolicy(new PutDestinationPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutDestinationPolicy.Logs20140328PutDestinationPolicy,
    });
}
catch (ApiException<PutDestinationPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutDestinationPolicyAsResult(new PutDestinationPolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutDestinationPolicy.Logs20140328PutDestinationPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDestinationPolicyOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutDestinationPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutDestinationPolicyError](src/AmazonCloudwatch/Errors/PutDestinationPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutDestinationPolicyError&gt;&gt; PutDestinationPolicyAsResult(PutDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutGroupingConfigurationOutput&gt; PutGroupingConfiguration(PutGroupingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates the grouping configuration for this account. This operation allows you to define custom grouping attributes that determine how services are logically grouped based on telemetry attributes, Amazon Web Services tags, or predefined mappings. These grouping attributes can then be used to organize and filter services in the Application Signals console and APIs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutGroupingConfiguration(new PutGroupingConfigurationRequest());
    // TODO: Handle 'response' of type PutGroupingConfigurationOutput
}
catch (ApiException<PutGroupingConfigurationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutGroupingConfigurationAsResult(new PutGroupingConfigurationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutGroupingConfigurationOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutGroupingConfigurationRequest](src/AmazonCloudwatch/Requests/Operations/PutGroupingConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutGroupingConfigurationOutput](src/AmazonCloudwatch/Models/PutGroupingConfigurationOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutGroupingConfigurationError](src/AmazonCloudwatch/Errors/PutGroupingConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutGroupingConfigurationOutput, PutGroupingConfigurationError&gt;&gt; PutGroupingConfigurationAsResult(PutGroupingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLogEvents(PutLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads a batch of log events to the specified log stream. The sequence token is now ignored in PutLogEvents actions. PutLogEvents actions are always accepted and never return InvalidSequenceTokenException or DataAlreadyAcceptedException even if the sequence token is not valid. You can use parallel PutLogEvents actions on the same log stream. The batch of events must satisfy the following constraints: The maximum batch size is 1,048,576 bytes. This size is calculated as the sum of all event messages in UTF-8, plus 26 bytes for each log event. Events more than 2 hours in the future are rejected while processing remaining valid events. Events older than 14 days or preceding the log group's retention period are rejected while processing remaining valid events. The log events in the batch must be in chronological order by their timestamp. The timestamp is the time that the event occurred, expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC. (In Amazon Web Services Tools for PowerShell and the Amazon Web Services SDK for .NET, the timestamp is specified in .NET format: yyyy-mm-ddThh:mm:ss. For example, 2017-09-15T13:45:30.) A batch of log events in a single request mu

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutLogEvents(new PutLogEventsOperationRequest
    {
        XAmzTarget = XAmzTargetPutLogEvents.Logs20140328PutLogEvents,
    });
}
catch (ApiException<PutLogEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutLogEventsAsResult(new PutLogEventsOperationRequest
{
    XAmzTarget = XAmzTargetPutLogEvents.Logs20140328PutLogEvents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLogEventsOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutLogEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutLogEventsError](src/AmazonCloudwatch/Errors/PutLogEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutLogEventsError&gt;&gt; PutLogEventsAsResult(PutLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLogGroupDeletionProtection(PutLogGroupDeletionProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables or disables deletion protection for the specified log group. When enabled on a log group, deletion protection blocks all deletion operations until it is explicitly disabled. For information about the parameters that are common to all actions, see Common Parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutLogGroupDeletionProtection(new PutLogGroupDeletionProtectionOperationRequest
    {
        XAmzTarget = XAmzTargetPutLogGroupDeletionProtection.Logs20140328PutLogGroupDeletionProtection,
    });
}
catch (ApiException<PutLogGroupDeletionProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutLogGroupDeletionProtectionAsResult(
    new PutLogGroupDeletionProtectionOperationRequest
    {
        XAmzTarget = XAmzTargetPutLogGroupDeletionProtection.Logs20140328PutLogGroupDeletionProtection,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLogGroupDeletionProtectionOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutLogGroupDeletionProtectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutLogGroupDeletionProtectionError](src/AmazonCloudwatch/Errors/PutLogGroupDeletionProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutLogGroupDeletionProtectionError&gt;&gt; PutLogGroupDeletionProtectionAsResult(PutLogGroupDeletionProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRetentionPolicy(PutRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the retention of the specified log group. With a retention policy, you can configure the number of days for which to retain log events in the specified log group. Account-level retention policies created with PutAccountPolicy override the retention that you set with PutRetentionPolicy. If an account-level retention policy applies to the log group, this operation succeeds and CloudWatch Logs saves the retention period that you specify, but the retention period from the account-level policy continues to determine when log events in the log group expire. DescribeLogGroups returns the retention period from the policy in retentionInDays and the name of the policy in retentionPolicyName. The retention period that you set with this operation takes effect if the account-level policy no longer applies to the log group. CloudWatch Logs doesn't immediately delete log events when they reach their retention setting. It typically takes up to 72 hours after that before log events are deleted, but in rare situations might take longer. To illustrate, imagine that you change a log group to have a longer retention setting when it contains log events that are past the expiration date, but haven't

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutRetentionPolicy(new PutRetentionPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutRetentionPolicy.Logs20140328PutRetentionPolicy,
    });
}
catch (ApiException<PutRetentionPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutRetentionPolicyAsResult(new PutRetentionPolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutRetentionPolicy.Logs20140328PutRetentionPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRetentionPolicyOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutRetentionPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutRetentionPolicyError](src/AmazonCloudwatch/Errors/PutRetentionPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutRetentionPolicyError&gt;&gt; PutRetentionPolicyAsResult(PutRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PutRumEvents2(PutRumEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends telemetry events about your application performance and user behavior to CloudWatch RUM. The code snippet that RUM generates for you to add to your application includes PutRumEvents operations to send this data to RUM. Each PutRumEvents operation can send a batch of events from one user session.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutRumEvents2(new PutRumEvents2Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PutRumEvents2Error> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutRumEvents2AsResult(new PutRumEvents2Request { Id = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRumEvents2Request](src/AmazonCloudwatch/Requests/Operations/PutRumEvents2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutRumEvents2Error](src/AmazonCloudwatch/Errors/PutRumEvents2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, PutRumEvents2Error&gt;&gt; PutRumEvents2AsResult(PutRumEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutSinkPolicyOutput&gt; PutSinkPolicy(PutSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates the resource policy that grants permissions to source accounts to link to the monitoring account sink. When you create a sink policy, you can grant permissions to all accounts in an organization or to individual accounts. You can also use a sink policy to limit the types of data that is shared. The six types of services with their respective resource types that you can allow or deny are: Metrics - Specify with AWS::CloudWatch::Metric Log groups - Specify with AWS::Logs::LogGroup Traces - Specify with AWS::XRay::Trace Application Insights - Applications - Specify with AWS::ApplicationInsights::Application Internet Monitor - Specify with AWS::InternetMonitor::Monitor Application Signals - Specify with AWS::ApplicationSignals::Service and AWS::ApplicationSignals::ServiceLevelObjective See the examples in this section to see how to specify permitted source accounts and data types.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutSinkPolicy(new PutSinkPolicyOperationRequest());
    // TODO: Handle 'response' of type PutSinkPolicyOutput
}
catch (ApiException<PutSinkPolicyError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutSinkPolicyAsResult(new PutSinkPolicyOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutSinkPolicyOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutSinkPolicyOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutSinkPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutSinkPolicyOutput](src/AmazonCloudwatch/Models/PutSinkPolicyOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutSinkPolicyError](src/AmazonCloudwatch/Errors/PutSinkPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutSinkPolicyOutput, PutSinkPolicyError&gt;&gt; PutSinkPolicyAsResult(PutSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutStorageTierPolicy(PutStorageTierPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the storage tier policy for the account. When you set the storage tier to INTELLIGENT_TIERING, the service automatically moves log data to the most cost-effective storage tier based on access frequency.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutStorageTierPolicy(new PutStorageTierPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutStorageTierPolicy.Logs20140328PutStorageTierPolicy,
    });
}
catch (ApiException<PutStorageTierPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutStorageTierPolicyAsResult(new PutStorageTierPolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutStorageTierPolicy.Logs20140328PutStorageTierPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutStorageTierPolicyOperationRequest](src/AmazonCloudwatch/Requests/Operations/PutStorageTierPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutStorageTierPolicyError](src/AmazonCloudwatch/Errors/PutStorageTierPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutStorageTierPolicyError&gt;&gt; PutStorageTierPolicyAsResult(PutStorageTierPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ReportInstrumentationConfigurationStatusResponse&gt; ReportInstrumentationConfigurationStatus(ReportInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reports the status of one or more instrumentation configurations from SDK instances. Use this to record when configurations become ready, hit errors, become active, or are disabled by limits. Report READY, ERROR, and DISABLED when the status changes. Report ACTIVE periodically (for example, every minute) while instrumentation is running.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ReportInstrumentationConfigurationStatus(
        new ReportInstrumentationConfigurationStatusOperationRequest());
    // TODO: Handle 'response' of type ReportInstrumentationConfigurationStatusResponse
}
catch (ApiException<ReportInstrumentationConfigurationStatusError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ReportInstrumentationConfigurationStatusAsResult(
    new ReportInstrumentationConfigurationStatusOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ReportInstrumentationConfigurationStatusResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ReportInstrumentationConfigurationStatusOperationRequest](src/AmazonCloudwatch/Requests/Operations/ReportInstrumentationConfigurationStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReportInstrumentationConfigurationStatusResponse](src/AmazonCloudwatch/Models/ReportInstrumentationConfigurationStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ReportInstrumentationConfigurationStatusError](src/AmazonCloudwatch/Errors/ReportInstrumentationConfigurationStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ReportInstrumentationConfigurationStatusResponse, ReportInstrumentationConfigurationStatusError&gt;&gt; ReportInstrumentationConfigurationStatusAsResult(ReportInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartCanary(StartCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to run a canary that has already been created. The frequency of the canary runs is determined by the value of the canary's Schedule. To see a canary's schedule, use GetCanary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartCanary(new StartCanaryRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartCanaryError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartCanaryAsResult(new StartCanaryRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCanaryRequest](src/AmazonCloudwatch/Requests/Operations/StartCanaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartCanaryError](src/AmazonCloudwatch/Errors/StartCanaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StartCanaryError&gt;&gt; StartCanaryAsResult(StartCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartCanaryDryRunResponse&gt; StartCanaryDryRun(StartCanaryDryRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to start a dry run for a canary that has already been created

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartCanaryDryRun(new StartCanaryDryRunRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type StartCanaryDryRunResponse
}
catch (ApiException<StartCanaryDryRunError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartCanaryDryRunAsResult(new StartCanaryDryRunRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartCanaryDryRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartCanaryDryRunRequest](src/AmazonCloudwatch/Requests/Operations/StartCanaryDryRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartCanaryDryRunResponse](src/AmazonCloudwatch/Models/StartCanaryDryRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartCanaryDryRunError](src/AmazonCloudwatch/Errors/StartCanaryDryRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartCanaryDryRunResponse, StartCanaryDryRunError&gt;&gt; StartCanaryDryRunAsResult(StartCanaryDryRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartDiscovery(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables this Amazon Web Services account to be able to use CloudWatch Application Signals by creating the AWSServiceRoleForCloudWatchApplicationSignals service-linked role. This service- linked role has the following permissions: xray:GetServiceGraph logs:StartQuery logs:GetQueryResults cloudwatch:GetMetricData cloudwatch:ListMetrics tag:GetResources autoscaling:DescribeAutoScalingGroups A service-linked CloudTrail event channel is created to process CloudTrail events and return change event information. This includes last deployment time, userName, eventName, and other event metadata. After completing this step, you still need to instrument your Java and Python applications to send data to Application Signals. For more information, see Enabling Application Signals.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartDiscovery();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartDiscoveryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartDiscoveryAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartDiscoveryError](src/AmazonCloudwatch/Errors/StartDiscoveryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StartDiscoveryError&gt;&gt; StartDiscoveryAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartLiveTail(StartLiveTailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a Live Tail streaming session for one or more log groups. A Live Tail session returns a stream of log events that have been recently ingested in the log groups. For more information, see Use Live Tail to view logs in near real time. The response to this operation is a response stream, over which the server sends live log events and the client receives them. The following objects are sent over the stream: A single LiveTailSessionStart object is sent at the start of the session. Every second, a LiveTailSessionUpdate object is sent. Each of these objects contains an array of the actual log events. If no new log events were ingested in the past second, the LiveTailSessionUpdate object will contain an empty array. The array of log events contained in a LiveTailSessionUpdate can include as many as 500 log events. If the number of log events matching the request exceeds 500 per second, the log events are sampled down to 500 log events to be included in each LiveTailSessionUpdate object. If your client consumes the log events slower than the server produces them, CloudWatch Logs buffers up to 10 LiveTailSessionUpdate events or 5000 log events, after which it starts dropping the olde

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartLiveTail(new StartLiveTailOperationRequest
    {
        XAmzTarget = XAmzTargetStartLiveTail.Logs20140328StartLiveTail,
    });
}
catch (ApiException<StartLiveTailError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartLiveTailAsResult(new StartLiveTailOperationRequest
{
    XAmzTarget = XAmzTargetStartLiveTail.Logs20140328StartLiveTail,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartLiveTailOperationRequest](src/AmazonCloudwatch/Requests/Operations/StartLiveTailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartLiveTailError](src/AmazonCloudwatch/Errors/StartLiveTailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartLiveTailError&gt;&gt; StartLiveTailAsResult(StartLiveTailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartQuery(StartQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a query of one or more log groups or data sources using CloudWatch Logs Insights. You specify the log groups or data sources and time range to query and the query string to use. You can query up to 10 data sources in a single query. For more information, see CloudWatch Logs Insights Query Syntax. After you run a query using StartQuery, the query results are stored by CloudWatch Logs. You can use GetQueryResults to retrieve the results of a query, using the queryId that StartQuery returns. Interactive queries started with StartQuery share concurrency limits with automated scheduled query executions. Both types of queries count toward the same regional concurrent query quota, so high scheduled query activity may affect the availability of concurrent slots for interactive queries. To specify the log groups to query, a StartQuery operation must include one of the following: Either exactly one of the following parameters: logGroupName, logGroupNames, or logGroupIdentifiers Or the queryString must include a SOURCE command to select log groups for the query. The SOURCE command can select log groups based on log group name prefix, account ID, and log class, or select data sources us

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartQuery(new StartQueryOperationRequest
    {
        XAmzTarget = XAmzTargetStartQuery.Logs20140328StartQuery,
    });
}
catch (ApiException<StartQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartQueryAsResult(new StartQueryOperationRequest
{
    XAmzTarget = XAmzTargetStartQuery.Logs20140328StartQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryOperationRequest](src/AmazonCloudwatch/Requests/Operations/StartQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartQueryError](src/AmazonCloudwatch/Errors/StartQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartQueryError&gt;&gt; StartQueryAsResult(StartQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartQueryOutput&gt; StartQueryAmazonCloudWatchOperationsApi(StartQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start a query to return data for a specific query type for the Amazon CloudWatch Internet Monitor query interface. Specify a time period for the data that you want returned by using StartTime and EndTime. You filter the query results to return by providing parameters that you specify with FilterParameters. For more information about using the query interface, including examples, see Using the Amazon CloudWatch Internet Monitor query interface in the Amazon CloudWatch Internet Monitor User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartQueryAmazonCloudWatchOperationsApi(
        new StartQueryAmazonCloudWatchOperationsApiRequest { MonitorName = "some example string" });
    // TODO: Handle 'response' of type StartQueryOutput
}
catch (ApiException<StartQueryAmazonCloudWatchOperationsApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StartQueryAmazonCloudWatchOperationsApiAsResult(
    new StartQueryAmazonCloudWatchOperationsApiRequest { MonitorName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartQueryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryAmazonCloudWatchOperationsApiRequest](src/AmazonCloudwatch/Requests/Operations/StartQueryAmazonCloudWatchOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartQueryOutput](src/AmazonCloudwatch/Models/StartQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartQueryAmazonCloudWatchOperationsApiError](src/AmazonCloudwatch/Errors/StartQueryAmazonCloudWatchOperationsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartQueryOutput, StartQueryAmazonCloudWatchOperationsApiError&gt;&gt; StartQueryAmazonCloudWatchOperationsApiAsResult(StartQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopCanary(StopCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the canary to prevent all future runs. If the canary is currently running,the run that is in progress completes on its own, publishes metrics, and uploads artifacts, but it is not recorded in Synthetics as a completed run. You can use StartCanary to start it running again with the canary’s current schedule at any point in the future.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopCanary(new StopCanaryRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopCanaryError> ex)
{
    if (ex.Error.TryGetSyntheticsValidationException(out var error))
    {
        // TODO: Handle 'error' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopCanaryAsResult(new StopCanaryRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetSyntheticsValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type SyntheticsValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopCanaryRequest](src/AmazonCloudwatch/Requests/Operations/StopCanaryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StopCanaryError](src/AmazonCloudwatch/Errors/StopCanaryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopCanaryError&gt;&gt; StopCanaryAsResult(StopCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopQuery(StopQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a CloudWatch Logs Insights query that is in progress. If the query has already ended, the operation returns an error indicating that the specified query is not running. This operation can be used to cancel both interactive queries and individual scheduled query executions. When used with scheduled queries, StopQuery cancels only the specific execution identified by the query ID, not the scheduled query configuration itself.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StopQuery(new StopQueryOperationRequest
    {
        XAmzTarget = XAmzTargetStopQuery.Logs20140328StopQuery,
    });
}
catch (ApiException<StopQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopQueryAsResult(new StopQueryOperationRequest
{
    XAmzTarget = XAmzTargetStopQuery.Logs20140328StopQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopQueryOperationRequest](src/AmazonCloudwatch/Requests/Operations/StopQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StopQueryError](src/AmazonCloudwatch/Errors/StopQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopQueryError&gt;&gt; StopQueryAsResult(StopQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopQueryAmazonCloudWatchOperationsApi(StopQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stop a query that is progress for a specific monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StopQueryAmazonCloudWatchOperationsApi(
        new StopQueryAmazonCloudWatchOperationsApiRequest
        {
            MonitorName = "some example string",
            QueryId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopQueryAmazonCloudWatchOperationsApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.StopQueryAmazonCloudWatchOperationsApiAsResult(
    new StopQueryAmazonCloudWatchOperationsApiRequest
    {
        MonitorName = "some example string",
        QueryId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopQueryAmazonCloudWatchOperationsApiRequest](src/AmazonCloudwatch/Requests/Operations/StopQueryAmazonCloudWatchOperationsApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StopQueryAmazonCloudWatchOperationsApiError](src/AmazonCloudwatch/Errors/StopQueryAmazonCloudWatchOperationsApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopQueryAmazonCloudWatchOperationsApiError&gt;&gt; StopQueryAmazonCloudWatchOperationsApiAsResult(StopQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAnomaly(UpdateAnomalyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to suppress anomaly detection for a specified anomaly or pattern. If you suppress an anomaly, CloudWatch Logs won't report new occurrences of that anomaly and won't update that anomaly with new data. If you suppress a pattern, CloudWatch Logs won't report any anomalies related to that pattern. You must specify either anomalyId or patternId, but you can't specify both parameters in the same operation. If you have previously used this operation to suppress detection of a pattern or anomaly, you can use it again to cause CloudWatch Logs to end the suppression. To do this, use this operation and specify the anomaly or pattern to stop suppressing, and omit the suppressionType and suppressionPeriod parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateAnomaly(new UpdateAnomalyOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAnomaly.Logs20140328UpdateAnomaly,
    });
}
catch (ApiException<UpdateAnomalyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateAnomalyAsResult(new UpdateAnomalyOperationRequest
{
    XAmzTarget = XAmzTargetUpdateAnomaly.Logs20140328UpdateAnomaly,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnomalyOperationRequest](src/AmazonCloudwatch/Requests/Operations/UpdateAnomalyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateAnomalyError](src/AmazonCloudwatch/Errors/UpdateAnomalyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateAnomalyError&gt;&gt; UpdateAnomalyAsResult(UpdateAnomalyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateComponentConfiguration(UpdateComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the monitoring configurations for the component. The configuration input parameter is an escaped JSON of the configuration and should match the schema of what is returned by DescribeComponentConfigurationRecommendation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateComponentConfiguration(new UpdateComponentConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateComponentConfiguration.Ec2WindowsBarleyServiceUpdateComponentConfiguration,
    });
}
catch (ApiException<UpdateComponentConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateComponentConfigurationAsResult(
    new UpdateComponentConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateComponentConfiguration.Ec2WindowsBarleyServiceUpdateComponentConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateComponentConfigurationOperationRequest](src/AmazonCloudwatch/Requests/Operations/UpdateComponentConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateComponentConfigurationError](src/AmazonCloudwatch/Errors/UpdateComponentConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateComponentConfigurationError&gt;&gt; UpdateComponentConfigurationAsResult(UpdateComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDeliveryConfiguration(UpdateDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to update the configuration of a delivery to change either the S3 path pattern or the format of the delivered logs. You can't use this operation to change the source or destination of the delivery.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateDeliveryConfiguration(new UpdateDeliveryConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDeliveryConfiguration.Logs20140328UpdateDeliveryConfiguration,
    });
}
catch (ApiException<UpdateDeliveryConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateDeliveryConfigurationAsResult(new UpdateDeliveryConfigurationOperationRequest
{
    XAmzTarget = XAmzTargetUpdateDeliveryConfiguration.Logs20140328UpdateDeliveryConfiguration,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDeliveryConfigurationOperationRequest](src/AmazonCloudwatch/Requests/Operations/UpdateDeliveryConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateDeliveryConfigurationError](src/AmazonCloudwatch/Errors/UpdateDeliveryConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDeliveryConfigurationError&gt;&gt; UpdateDeliveryConfigurationAsResult(UpdateDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateLinkOutput&gt; UpdateLink(UpdateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to change what types of data are shared from a source account to its linked monitoring account sink. You can't change the sink or change the monitoring account with this operation. When you update a link, you can optionally specify filters that specify which metric namespaces and which log groups are shared from the source account to the monitoring account. To update the list of tags associated with the sink, use TagResource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateLink(new UpdateLinkOperationRequest());
    // TODO: Handle 'response' of type UpdateLinkOutput
}
catch (ApiException<UpdateLinkError> ex)
{
    if (ex.Error.TryGetOamInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateLinkAsResult(new UpdateLinkOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateLinkOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetOamInvalidParameterException(out var payload))
    {
        // TODO: Handle 'payload' of type OamInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateLinkOperationRequest](src/AmazonCloudwatch/Requests/Operations/UpdateLinkOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateLinkOutput](src/AmazonCloudwatch/Models/UpdateLinkOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateLinkError](src/AmazonCloudwatch/Errors/UpdateLinkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateLinkOutput, UpdateLinkError&gt;&gt; UpdateLinkAsResult(UpdateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolicyApi

> Source: [PolicyApi](src/AmazonCloudwatch/Api/PolicyApi.cs)

<details>
<summary><code>Task&lt;DeleteResourcePolicyResponse&gt; DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association of a resource-based policy from an app monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyApi.DeleteResourcePolicy(new DeleteResourcePolicyOperationRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteResourcePolicyResponse
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetInvalidPolicyRevisionIdException(out var error))
    {
        // TODO: Handle 'error' of type InvalidPolicyRevisionIdException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyApi.DeleteResourcePolicyAsResult(new DeleteResourcePolicyOperationRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteResourcePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidPolicyRevisionIdException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidPolicyRevisionIdException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyOperationRequest](src/AmazonCloudwatch/Requests/PolicyApi/DeleteResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteResourcePolicyResponse](src/AmazonCloudwatch/Models/DeleteResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonCloudwatch/Errors/DeleteResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteResourcePolicyResponse, DeleteResourcePolicyError&gt;&gt; DeleteResourcePolicyAsResult(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetResourcePolicyResponse&gt; GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to retrieve information about a resource-based policy that is attached to an app monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyApi.GetResourcePolicy(new GetResourcePolicyRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetResourcePolicyResponse
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetRumValidationException(out var error))
    {
        // TODO: Handle 'error' of type RumValidationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyApi.GetResourcePolicyAsResult(new GetResourcePolicyRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetResourcePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetRumValidationException(out var payload))
    {
        // TODO: Handle 'payload' of type RumValidationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyRequest](src/AmazonCloudwatch/Requests/PolicyApi/GetResourcePolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetResourcePolicyResponse](src/AmazonCloudwatch/Models/GetResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonCloudwatch/Errors/GetResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetResourcePolicyResponse, GetResourcePolicyError&gt;&gt; GetResourcePolicyAsResult(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RumPutResourcePolicyResponse&gt; PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to assign a resource-based policy to a CloudWatch RUM app monitor to control access to it. Each app monitor can have one resource-based policy. The maximum size of the policy is 4 KB. To learn more about using resource policies with RUM, see Using resource-based policies with CloudWatch RUM.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolicyApi.PutResourcePolicy(new PutResourcePolicyOperationRequest
    {
        Name = "some example string",
    });
    // TODO: Handle 'response' of type RumPutResourcePolicyResponse
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetInvalidPolicyRevisionIdException(out var error))
    {
        // TODO: Handle 'error' of type InvalidPolicyRevisionIdException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.PolicyApi.PutResourcePolicyAsResult(new PutResourcePolicyOperationRequest
{
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RumPutResourcePolicyResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInvalidPolicyRevisionIdException(out var payload))
    {
        // TODO: Handle 'payload' of type InvalidPolicyRevisionIdException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyOperationRequest](src/AmazonCloudwatch/Requests/PolicyApi/PutResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RumPutResourcePolicyResponse](src/AmazonCloudwatch/Models/RumPutResourcePolicyResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonCloudwatch/Errors/PutResourcePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RumPutResourcePolicyResponse, PutResourcePolicyError&gt;&gt; PutResourcePolicyAsResult(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProblemApi

> Source: [ProblemApi](src/AmazonCloudwatch/Api/ProblemApi.cs)

<details>
<summary><code>Task DescribeProblem(DescribeProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes an application problem.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProblemApi.DescribeProblem(new DescribeProblemOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchProblemApi.Ec2WindowsBarleyServiceDescribeProblem,
    });
}
catch (ApiException<DescribeProblemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProblemApi.DescribeProblemAsResult(new DescribeProblemOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchProblemApi.Ec2WindowsBarleyServiceDescribeProblem,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeProblemOperationRequest](src/AmazonCloudwatch/Requests/ProblemApi/DescribeProblemOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeProblemError](src/AmazonCloudwatch/Errors/DescribeProblemError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeProblemError&gt;&gt; DescribeProblemAsResult(DescribeProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListProblems(ListProblemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the problems with your application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProblemApi.ListProblems(new ListProblemsOperationRequest
    {
        XAmzTarget = XAmzTargetListProblems.Ec2WindowsBarleyServiceListProblems,
    });
}
catch (ApiException<ListProblemsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProblemApi.ListProblemsAsResult(new ListProblemsOperationRequest
{
    XAmzTarget = XAmzTargetListProblems.Ec2WindowsBarleyServiceListProblems,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProblemsOperationRequest](src/AmazonCloudwatch/Requests/ProblemApi/ListProblemsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListProblemsError](src/AmazonCloudwatch/Errors/ListProblemsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListProblemsError&gt;&gt; ListProblemsAsResult(ListProblemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateProblem(UpdateProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the visibility of the problem or specifies the problem as RESOLVED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProblemApi.UpdateProblem(new UpdateProblemOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateProblem.Ec2WindowsBarleyServiceUpdateProblem,
    });
}
catch (ApiException<UpdateProblemError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProblemApi.UpdateProblemAsResult(new UpdateProblemOperationRequest
{
    XAmzTarget = XAmzTargetUpdateProblem.Ec2WindowsBarleyServiceUpdateProblem,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProblemOperationRequest](src/AmazonCloudwatch/Requests/ProblemApi/UpdateProblemOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateProblemError](src/AmazonCloudwatch/Errors/UpdateProblemError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateProblemError&gt;&gt; UpdateProblemAsResult(UpdateProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Query

> Source: [Query](src/AmazonCloudwatch/Api/Query.cs)

<details>
<summary><code>Task DescribeQueries(DescribeQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of CloudWatch Logs Insights queries that are scheduled, running, or have been run recently in this account. You can request all queries or limit it to queries of a specific log group or queries with a certain status. This operation includes both interactive queries started directly by users and automated queries executed by scheduled query configurations. Scheduled query executions appear in the results alongside manually initiated queries, providing visibility into all query activity in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Query.DescribeQueries(new DescribeQueriesOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchQueryApi.Logs20140328DescribeQueries,
    });
}
catch (ApiException<DescribeQueriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Query.DescribeQueriesAsResult(new DescribeQueriesOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchQueryApi.Logs20140328DescribeQueries,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQueriesOperationRequest](src/AmazonCloudwatch/Requests/Query/DescribeQueriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeQueriesError](src/AmazonCloudwatch/Errors/DescribeQueriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeQueriesError&gt;&gt; DescribeQueriesAsResult(DescribeQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartQuery2(StartQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a query of one or more log groups or data sources using CloudWatch Logs Insights. You specify the log groups or data sources and time range to query and the query string to use. You can query up to 10 data sources in a single query. For more information, see CloudWatch Logs Insights Query Syntax. After you run a query using StartQuery, the query results are stored by CloudWatch Logs. You can use GetQueryResults to retrieve the results of a query, using the queryId that StartQuery returns. Interactive queries started with StartQuery share concurrency limits with automated scheduled query executions. Both types of queries count toward the same regional concurrent query quota, so high scheduled query activity may affect the availability of concurrent slots for interactive queries. To specify the log groups to query, a StartQuery operation must include one of the following: Either exactly one of the following parameters: logGroupName, logGroupNames, or logGroupIdentifiers Or the queryString must include a SOURCE command to select log groups for the query. The SOURCE command can select log groups based on log group name prefix, account ID, and log class, or select data sources us

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Query.StartQuery2(new StartQuery2Request { XAmzTarget = XAmzTargetStartQuery.Logs20140328StartQuery });
}
catch (ApiException<StartQuery2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Query.StartQuery2AsResult(new StartQuery2Request
{
    XAmzTarget = XAmzTargetStartQuery.Logs20140328StartQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQuery2Request](src/AmazonCloudwatch/Requests/Query/StartQuery2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartQuery2Error](src/AmazonCloudwatch/Errors/StartQuery2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartQuery2Error&gt;&gt; StartQuery2AsResult(StartQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartQueryOutput&gt; StartQueryAmazonCloudWatchQueryApi(StartQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Start a query to return data for a specific query type for the Amazon CloudWatch Internet Monitor query interface. Specify a time period for the data that you want returned by using StartTime and EndTime. You filter the query results to return by providing parameters that you specify with FilterParameters. For more information about using the query interface, including examples, see Using the Amazon CloudWatch Internet Monitor query interface in the Amazon CloudWatch Internet Monitor User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Query.StartQueryAmazonCloudWatchQueryApi(new StartQueryAmazonCloudWatchQueryApiRequest
    {
        MonitorName = "some example string",
    });
    // TODO: Handle 'response' of type StartQueryOutput
}
catch (ApiException<StartQueryAmazonCloudWatchQueryApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Query.StartQueryAmazonCloudWatchQueryApiAsResult(new StartQueryAmazonCloudWatchQueryApiRequest
{
    MonitorName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartQueryOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryAmazonCloudWatchQueryApiRequest](src/AmazonCloudwatch/Requests/Query/StartQueryAmazonCloudWatchQueryApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartQueryOutput](src/AmazonCloudwatch/Models/StartQueryOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StartQueryAmazonCloudWatchQueryApiError](src/AmazonCloudwatch/Errors/StartQueryAmazonCloudWatchQueryApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartQueryOutput, StartQueryAmazonCloudWatchQueryApiError&gt;&gt; StartQueryAmazonCloudWatchQueryApiAsResult(StartQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopQuery2(StopQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a CloudWatch Logs Insights query that is in progress. If the query has already ended, the operation returns an error indicating that the specified query is not running. This operation can be used to cancel both interactive queries and individual scheduled query executions. When used with scheduled queries, StopQuery cancels only the specific execution identified by the query ID, not the scheduled query configuration itself.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Query.StopQuery2(new StopQuery2Request { XAmzTarget = XAmzTargetStopQuery.Logs20140328StopQuery });
}
catch (ApiException<StopQuery2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Query.StopQuery2AsResult(new StopQuery2Request
{
    XAmzTarget = XAmzTargetStopQuery.Logs20140328StopQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopQuery2Request](src/AmazonCloudwatch/Requests/Query/StopQuery2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StopQuery2Error](src/AmazonCloudwatch/Errors/StopQuery2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopQuery2Error&gt;&gt; StopQuery2AsResult(StopQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopQueryAmazonCloudWatchQueryApi(StopQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stop a query that is progress for a specific monitor.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Query.StopQueryAmazonCloudWatchQueryApi(new StopQueryAmazonCloudWatchQueryApiRequest
    {
        MonitorName = "some example string",
        QueryId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopQueryAmazonCloudWatchQueryApiError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Query.StopQueryAmazonCloudWatchQueryApiAsResult(new StopQueryAmazonCloudWatchQueryApiRequest
{
    MonitorName = "some example string",
    QueryId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopQueryAmazonCloudWatchQueryApiRequest](src/AmazonCloudwatch/Requests/Query/StopQueryAmazonCloudWatchQueryApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[StopQueryAmazonCloudWatchQueryApiError](src/AmazonCloudwatch/Errors/StopQueryAmazonCloudWatchQueryApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopQueryAmazonCloudWatchQueryApiError&gt;&gt; StopQueryAmazonCloudWatchQueryApiAsResult(StopQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QueryDefinitionApi

> Source: [QueryDefinitionApi](src/AmazonCloudwatch/Api/QueryDefinitionApi.cs)

<details>
<summary><code>Task DeleteQueryDefinition(DeleteQueryDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a saved CloudWatch Logs Insights query definition. A query definition contains details about a saved CloudWatch Logs Insights query. Each DeleteQueryDefinition operation can delete one query definition. You must have the logs:DeleteQueryDefinition permission to be able to perform this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryDefinitionApi.DeleteQueryDefinition(new DeleteQueryDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchQueryDefinitionApi.Logs20140328DeleteQueryDefinition,
    });
}
catch (ApiException<DeleteQueryDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryDefinitionApi.DeleteQueryDefinitionAsResult(new DeleteQueryDefinitionOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchQueryDefinitionApi.Logs20140328DeleteQueryDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteQueryDefinitionOperationRequest](src/AmazonCloudwatch/Requests/QueryDefinitionApi/DeleteQueryDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteQueryDefinitionError](src/AmazonCloudwatch/Errors/DeleteQueryDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteQueryDefinitionError&gt;&gt; DeleteQueryDefinitionAsResult(DeleteQueryDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeQueryDefinitions(DescribeQueryDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns a paginated list of your saved CloudWatch Logs Insights query definitions. You can retrieve query definitions from the current account or from a source account that is linked to the current account. You can use the queryDefinitionNamePrefix parameter to limit the results to only the query definitions that have names that start with a certain string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryDefinitionApi.DescribeQueryDefinitions(new DescribeQueryDefinitionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeQueryDefinitions.Logs20140328DescribeQueryDefinitions,
    });
}
catch (ApiException<DescribeQueryDefinitionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryDefinitionApi.DescribeQueryDefinitionsAsResult(
    new DescribeQueryDefinitionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeQueryDefinitions.Logs20140328DescribeQueryDefinitions,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQueryDefinitionsOperationRequest](src/AmazonCloudwatch/Requests/QueryDefinitionApi/DescribeQueryDefinitionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeQueryDefinitionsError](src/AmazonCloudwatch/Errors/DescribeQueryDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeQueryDefinitionsError&gt;&gt; DescribeQueryDefinitionsAsResult(DescribeQueryDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutQueryDefinition(PutQueryDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a query definition for CloudWatch Logs Insights. For more information, see Analyzing Log Data with CloudWatch Logs Insights. To update a query definition, specify its queryDefinitionId in your request. The values of name, queryString, and logGroupNames are changed to the values that you specify in your update operation. No current values are retained from the current query definition. For example, imagine updating a current query definition that includes log groups. If you don't specify the logGroupNames parameter in your update operation, the query definition changes to contain no log groups. You must have the logs:PutQueryDefinition permission to be able to perform this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryDefinitionApi.PutQueryDefinition(new PutQueryDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetPutQueryDefinition.Logs20140328PutQueryDefinition,
    });
}
catch (ApiException<PutQueryDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.QueryDefinitionApi.PutQueryDefinitionAsResult(new PutQueryDefinitionOperationRequest
{
    XAmzTarget = XAmzTargetPutQueryDefinition.Logs20140328PutQueryDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutQueryDefinitionOperationRequest](src/AmazonCloudwatch/Requests/QueryDefinitionApi/PutQueryDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutQueryDefinitionError](src/AmazonCloudwatch/Errors/PutQueryDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutQueryDefinitionError&gt;&gt; PutQueryDefinitionAsResult(PutQueryDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourceMetricsConfigurationApi

> Source: [ResourceMetricsConfigurationApi](src/AmazonCloudwatch/Api/ResourceMetricsConfigurationApi.cs)

<details>
<summary><code>Task CreateResourceMetricsConfiguration(CreateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a resource metrics configuration for an Amazon Web Services resource. After you create a configuration, Amazon CloudWatch collects detailed metrics for that resource. Each Amazon Web Services resource can have only one resource metrics configuration. If a configuration already exists for the specified resource ARN, this operation returns a ConflictException. To modify an existing configuration, use UpdateResourceMetricsConfiguration. If the Amazon Web Services resource that you specify in ResourceArn does not exist, this operation returns a ResourceNotFoundException. Verify that the resource ARN is correct and that the resource exists before you retry the request. To create a resource metrics configuration, you must have the cloudwatch:CreateResourceMetricsConfiguration permission. For information about scoping this permission to specific resources, see Condition keys for resource metrics configuration access in the Amazon CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceMetricsConfigurationApi.CreateResourceMetricsConfiguration(
        new CreateResourceMetricsConfigurationRequest
        {
            XAmzTarget = XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi.GraniteServiceVersion20100801CreateResourceMetricsConfiguration,
        });
}
catch (ApiException<CreateResourceMetricsConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceMetricsConfigurationApi.CreateResourceMetricsConfigurationAsResult(
    new CreateResourceMetricsConfigurationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi.GraniteServiceVersion20100801CreateResourceMetricsConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResourceMetricsConfigurationRequest](src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/CreateResourceMetricsConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateResourceMetricsConfigurationError](src/AmazonCloudwatch/Errors/CreateResourceMetricsConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateResourceMetricsConfigurationError&gt;&gt; CreateResourceMetricsConfigurationAsResult(CreateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteResourceMetricsConfiguration(DeleteResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the resource metrics configuration for an Amazon Web Services resource. After you delete the configuration, Amazon CloudWatch stops collecting detailed metrics for the resource. Metric data that Amazon CloudWatch already collected for the resource is not deleted. This operation returns a ResourceNotFoundException if no resource metrics configuration exists for the specified resource ARN. Verify that the resource ARN is correct. To delete a resource metrics configuration, you must have the cloudwatch:DeleteResourceMetricsConfiguration permission. For information about scoping this permission to specific resources, see Condition keys for resource metrics configuration access in the Amazon CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceMetricsConfigurationApi.DeleteResourceMetricsConfiguration(
        new DeleteResourceMetricsConfigurationRequest
        {
            XAmzTarget = XAmzTargetDeleteResourceMetricsConfiguration.GraniteServiceVersion20100801DeleteResourceMetricsConfiguration,
        });
}
catch (ApiException<DeleteResourceMetricsConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceMetricsConfigurationApi.DeleteResourceMetricsConfigurationAsResult(
    new DeleteResourceMetricsConfigurationRequest
    {
        XAmzTarget = XAmzTargetDeleteResourceMetricsConfiguration.GraniteServiceVersion20100801DeleteResourceMetricsConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourceMetricsConfigurationRequest](src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/DeleteResourceMetricsConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteResourceMetricsConfigurationError](src/AmazonCloudwatch/Errors/DeleteResourceMetricsConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteResourceMetricsConfigurationError&gt;&gt; DeleteResourceMetricsConfigurationAsResult(DeleteResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResourceMetricsConfiguration(GetResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current resource metrics configuration for an Amazon Web Services resource. The response includes the resource ARN, any metric selections, and the times at which the configuration was created and last updated. This operation returns a ResourceNotFoundException if no resource metrics configuration exists for the specified resource ARN. To create a configuration, use CreateResourceMetricsConfiguration. To retrieve a resource metrics configuration, you must have the cloudwatch:GetResourceMetricsConfiguration permission. For information about scoping this permission to specific resources, see Condition keys for resource metrics configuration access in the Amazon CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceMetricsConfigurationApi.GetResourceMetricsConfiguration(
        new GetResourceMetricsConfigurationRequest
        {
            XAmzTarget = XAmzTargetGetResourceMetricsConfiguration.GraniteServiceVersion20100801GetResourceMetricsConfiguration,
        });
}
catch (ApiException<GetResourceMetricsConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceMetricsConfigurationApi.GetResourceMetricsConfigurationAsResult(
    new GetResourceMetricsConfigurationRequest
    {
        XAmzTarget = XAmzTargetGetResourceMetricsConfiguration.GraniteServiceVersion20100801GetResourceMetricsConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceMetricsConfigurationRequest](src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/GetResourceMetricsConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetResourceMetricsConfigurationError](src/AmazonCloudwatch/Errors/GetResourceMetricsConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetResourceMetricsConfigurationError&gt;&gt; GetResourceMetricsConfigurationAsResult(GetResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateResourceMetricsConfiguration(UpdateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the resource metrics configuration for an Amazon Web Services resource. The MetricSelections value that you provide replaces any existing metric selections for the resource; it is not merged with them. If you omit MetricSelections, Amazon CloudWatch removes any existing metric selection filter and collects all available detailed metrics for the resource. This operation returns a ResourceNotFoundException if no resource metrics configuration exists for the specified resource ARN. To create a configuration, use CreateResourceMetricsConfiguration. To update a resource metrics configuration, you must have the cloudwatch:UpdateResourceMetricsConfiguration permission. For information about scoping this permission to specific resources, see Condition keys for resource metrics configuration access in the Amazon CloudWatch User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourceMetricsConfigurationApi.UpdateResourceMetricsConfiguration(
        new UpdateResourceMetricsConfigurationRequest
        {
            XAmzTarget = XAmzTargetUpdateResourceMetricsConfiguration.GraniteServiceVersion20100801UpdateResourceMetricsConfiguration,
        });
}
catch (ApiException<UpdateResourceMetricsConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceMetricsConfigurationApi.UpdateResourceMetricsConfigurationAsResult(
    new UpdateResourceMetricsConfigurationRequest
    {
        XAmzTarget = XAmzTargetUpdateResourceMetricsConfiguration.GraniteServiceVersion20100801UpdateResourceMetricsConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResourceMetricsConfigurationRequest](src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/UpdateResourceMetricsConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateResourceMetricsConfigurationError](src/AmazonCloudwatch/Errors/UpdateResourceMetricsConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateResourceMetricsConfigurationError&gt;&gt; UpdateResourceMetricsConfigurationAsResult(UpdateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourcePolicyApi

> Source: [ResourcePolicyApi](src/AmazonCloudwatch/Api/ResourcePolicyApi.cs)

<details>
<summary><code>Task DeleteResourcePolicy2(DeleteResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a resource policy from this account. This revokes the access of the identities in that policy to put log events to this account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicyApi.DeleteResourcePolicy2(new DeleteResourcePolicy2Request
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchResourcePolicyApi.Logs20140328DeleteResourcePolicy,
    });
}
catch (ApiException<DeleteResourcePolicy2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicyApi.DeleteResourcePolicy2AsResult(new DeleteResourcePolicy2Request
{
    XAmzTarget = XAmzTargetAmazonCloudWatchResourcePolicyApi.Logs20140328DeleteResourcePolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicy2Request](src/AmazonCloudwatch/Requests/ResourcePolicyApi/DeleteResourcePolicy2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicy2Error](src/AmazonCloudwatch/Errors/DeleteResourcePolicy2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteResourcePolicy2Error&gt;&gt; DeleteResourcePolicy2AsResult(DeleteResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeResourcePolicies(DescribeResourcePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the resource policies in this account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicyApi.DescribeResourcePolicies(new DescribeResourcePoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeResourcePolicies.Logs20140328DescribeResourcePolicies,
    });
}
catch (ApiException<DescribeResourcePoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicyApi.DescribeResourcePoliciesAsResult(
    new DescribeResourcePoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeResourcePolicies.Logs20140328DescribeResourcePolicies,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeResourcePoliciesOperationRequest](src/AmazonCloudwatch/Requests/ResourcePolicyApi/DescribeResourcePoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeResourcePoliciesError](src/AmazonCloudwatch/Errors/DescribeResourcePoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeResourcePoliciesError&gt;&gt; DescribeResourcePoliciesAsResult(DescribeResourcePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutResourcePolicy2(PutResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a resource policy allowing other Amazon Web Services services to put log events to this account, such as Amazon Route 53. This API has the following restrictions: Supported actions - Policy only supports logs:PutLogEvents and logs:CreateLogStream actions Supported principals - Policy only applies when operations are invoked by Amazon Web Services service principals (not IAM users, roles, or cross-account principals) Policy limits - An account can have a maximum of 10 policies without resourceARN and one per LogGroup resourceARN Resource policies with actions invoked by non-Amazon Web Services service principals (such as IAM users, roles, or other Amazon Web Services accounts) will not be enforced. For access control involving these principals, use the IAM policies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicyApi.PutResourcePolicy2(new PutResourcePolicy2Request
    {
        XAmzTarget = XAmzTargetPutResourcePolicy.Logs20140328PutResourcePolicy,
    });
}
catch (ApiException<PutResourcePolicy2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourcePolicyApi.PutResourcePolicy2AsResult(new PutResourcePolicy2Request
{
    XAmzTarget = XAmzTargetPutResourcePolicy.Logs20140328PutResourcePolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicy2Request](src/AmazonCloudwatch/Requests/ResourcePolicyApi/PutResourcePolicy2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicy2Error](src/AmazonCloudwatch/Errors/PutResourcePolicy2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutResourcePolicy2Error&gt;&gt; PutResourcePolicy2AsResult(PutResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ScheduledQuery

> Source: [ScheduledQuery](src/AmazonCloudwatch/Api/ScheduledQuery.cs)

<details>
<summary><code>Task CreateScheduledQuery(CreateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a scheduled query that runs CloudWatch Logs Insights queries at regular intervals. Scheduled queries enable proactive monitoring by automatically executing queries to detect patterns and anomalies in your log data. Query results can be delivered to Amazon S3 for analysis or further processing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledQuery.CreateScheduledQuery(new CreateScheduledQueryOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchScheduledQueryApi.Logs20140328CreateScheduledQuery,
    });
}
catch (ApiException<CreateScheduledQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledQuery.CreateScheduledQueryAsResult(new CreateScheduledQueryOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchScheduledQueryApi.Logs20140328CreateScheduledQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateScheduledQueryOperationRequest](src/AmazonCloudwatch/Requests/ScheduledQuery/CreateScheduledQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateScheduledQueryError](src/AmazonCloudwatch/Errors/CreateScheduledQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateScheduledQueryError&gt;&gt; CreateScheduledQueryAsResult(CreateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteScheduledQuery(DeleteScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a scheduled query and stops all future executions. This operation also removes any configured actions and associated resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledQuery.DeleteScheduledQuery(new DeleteScheduledQueryOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteScheduledQuery.Logs20140328DeleteScheduledQuery,
    });
}
catch (ApiException<DeleteScheduledQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledQuery.DeleteScheduledQueryAsResult(new DeleteScheduledQueryOperationRequest
{
    XAmzTarget = XAmzTargetDeleteScheduledQuery.Logs20140328DeleteScheduledQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteScheduledQueryOperationRequest](src/AmazonCloudwatch/Requests/ScheduledQuery/DeleteScheduledQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteScheduledQueryError](src/AmazonCloudwatch/Errors/DeleteScheduledQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteScheduledQueryError&gt;&gt; DeleteScheduledQueryAsResult(DeleteScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetScheduledQuery(GetScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a specific scheduled query, including its configuration, execution status, and metadata.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledQuery.GetScheduledQuery(new GetScheduledQueryOperationRequest
    {
        XAmzTarget = XAmzTargetGetScheduledQuery.Logs20140328GetScheduledQuery,
    });
}
catch (ApiException<GetScheduledQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledQuery.GetScheduledQueryAsResult(new GetScheduledQueryOperationRequest
{
    XAmzTarget = XAmzTargetGetScheduledQuery.Logs20140328GetScheduledQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetScheduledQueryOperationRequest](src/AmazonCloudwatch/Requests/ScheduledQuery/GetScheduledQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetScheduledQueryError](src/AmazonCloudwatch/Errors/GetScheduledQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetScheduledQueryError&gt;&gt; GetScheduledQueryAsResult(GetScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListScheduledQueries(ListScheduledQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all scheduled queries in your account and region. You can filter results by state to show only enabled or disabled queries.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledQuery.ListScheduledQueries(new ListScheduledQueriesOperationRequest
    {
        XAmzTarget = XAmzTargetListScheduledQueries.Logs20140328ListScheduledQueries,
    });
}
catch (ApiException<ListScheduledQueriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledQuery.ListScheduledQueriesAsResult(new ListScheduledQueriesOperationRequest
{
    XAmzTarget = XAmzTargetListScheduledQueries.Logs20140328ListScheduledQueries,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListScheduledQueriesOperationRequest](src/AmazonCloudwatch/Requests/ScheduledQuery/ListScheduledQueriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListScheduledQueriesError](src/AmazonCloudwatch/Errors/ListScheduledQueriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListScheduledQueriesError&gt;&gt; ListScheduledQueriesAsResult(ListScheduledQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateScheduledQuery(UpdateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing scheduled query with new configuration. This operation uses PUT semantics, allowing modification of query parameters, schedule, and destinations.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ScheduledQuery.UpdateScheduledQuery(new UpdateScheduledQueryOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateScheduledQuery.Logs20140328UpdateScheduledQuery,
    });
}
catch (ApiException<UpdateScheduledQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ScheduledQuery.UpdateScheduledQueryAsResult(new UpdateScheduledQueryOperationRequest
{
    XAmzTarget = XAmzTargetUpdateScheduledQuery.Logs20140328UpdateScheduledQuery,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScheduledQueryOperationRequest](src/AmazonCloudwatch/Requests/ScheduledQuery/UpdateScheduledQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateScheduledQueryError](src/AmazonCloudwatch/Errors/UpdateScheduledQueryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateScheduledQueryError&gt;&gt; UpdateScheduledQueryAsResult(UpdateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Slo

> Source: [Slo](src/AmazonCloudwatch/Api/Slo.cs)

<details>
<summary><code>Task&lt;CreateServiceLevelObjectiveOutput&gt; CreateServiceLevelObjective(CreateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a service level objective (SLO), which can help you ensure that your critical business operations are meeting customer expectations. Use SLOs to set and track specific target levels for the reliability and availability of your applications and services. SLOs use service level indicators (SLIs) to calculate whether the application is performing at the level that you want. Create an SLO to set a target for a service or operation’s availability or latency. CloudWatch measures this target frequently you can find whether it has been breached. The target performance quality that is defined for an SLO is the attainment goal. You can set SLO targets for your applications that are discovered by Application Signals, using critical metrics such as latency and availability. You can also set SLOs against any CloudWatch metric or math expression that produces a time series. You can't create an SLO for a service operation that was discovered by Application Signals until after that operation has reported standard metrics to Application Signals. When you create an SLO, you specify whether it is a period-based SLO or a request-based SLO. Each type of SLO has a different way of evaluating you

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Slo.CreateServiceLevelObjective(new CreateServiceLevelObjectiveRequest());
    // TODO: Handle 'response' of type CreateServiceLevelObjectiveOutput
}
catch (ApiException<CreateServiceLevelObjectiveError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Slo.CreateServiceLevelObjectiveAsResult(new CreateServiceLevelObjectiveRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateServiceLevelObjectiveOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceLevelObjectiveRequest](src/AmazonCloudwatch/Requests/Slo/CreateServiceLevelObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateServiceLevelObjectiveOutput](src/AmazonCloudwatch/Models/CreateServiceLevelObjectiveOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[CreateServiceLevelObjectiveError](src/AmazonCloudwatch/Errors/CreateServiceLevelObjectiveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateServiceLevelObjectiveOutput, CreateServiceLevelObjectiveError&gt;&gt; CreateServiceLevelObjectiveAsResult(CreateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteServiceLevelObjective(DeleteServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified service level objective.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Slo.DeleteServiceLevelObjective(new DeleteServiceLevelObjectiveRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteServiceLevelObjectiveError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Slo.DeleteServiceLevelObjectiveAsResult(new DeleteServiceLevelObjectiveRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceLevelObjectiveRequest](src/AmazonCloudwatch/Requests/Slo/DeleteServiceLevelObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceLevelObjectiveError](src/AmazonCloudwatch/Errors/DeleteServiceLevelObjectiveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteServiceLevelObjectiveError&gt;&gt; DeleteServiceLevelObjectiveAsResult(DeleteServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServiceLevelObjectiveOutput&gt; GetServiceLevelObjective(GetServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about one SLO created in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Slo.GetServiceLevelObjective(new GetServiceLevelObjectiveRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetServiceLevelObjectiveOutput
}
catch (ApiException<GetServiceLevelObjectiveError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Slo.GetServiceLevelObjectiveAsResult(new GetServiceLevelObjectiveRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetServiceLevelObjectiveOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetServiceLevelObjectiveRequest](src/AmazonCloudwatch/Requests/Slo/GetServiceLevelObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetServiceLevelObjectiveOutput](src/AmazonCloudwatch/Models/GetServiceLevelObjectiveOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetServiceLevelObjectiveError](src/AmazonCloudwatch/Errors/GetServiceLevelObjectiveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetServiceLevelObjectiveOutput, GetServiceLevelObjectiveError&gt;&gt; GetServiceLevelObjectiveAsResult(GetServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListServiceLevelObjectivesOutput&gt; ListServiceLevelObjectives2(ListServiceLevelObjectives2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of SLOs created in this account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Slo.ListServiceLevelObjectives2(new ListServiceLevelObjectives2Request());
    // TODO: Handle 'response' of type ListServiceLevelObjectivesOutput
}
catch (ApiException<ListServiceLevelObjectives2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Slo.ListServiceLevelObjectives2AsResult(new ListServiceLevelObjectives2Request());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListServiceLevelObjectivesOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceLevelObjectives2Request](src/AmazonCloudwatch/Requests/Slo/ListServiceLevelObjectives2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListServiceLevelObjectivesOutput](src/AmazonCloudwatch/Models/ListServiceLevelObjectivesOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListServiceLevelObjectives2Error](src/AmazonCloudwatch/Errors/ListServiceLevelObjectives2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListServiceLevelObjectivesOutput, ListServiceLevelObjectives2Error&gt;&gt; ListServiceLevelObjectives2AsResult(ListServiceLevelObjectives2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateServiceLevelObjectiveOutput&gt; UpdateServiceLevelObjective(UpdateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing service level objective (SLO). If you omit parameters, the previous values of those parameters are retained. You cannot change from a period-based SLO to a request-based SLO, or change from a request-based SLO to a period-based SLO.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Slo.UpdateServiceLevelObjective(new UpdateServiceLevelObjectiveRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type UpdateServiceLevelObjectiveOutput
}
catch (ApiException<UpdateServiceLevelObjectiveError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Slo.UpdateServiceLevelObjectiveAsResult(new UpdateServiceLevelObjectiveRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateServiceLevelObjectiveOutput
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceLevelObjectiveRequest](src/AmazonCloudwatch/Requests/Slo/UpdateServiceLevelObjectiveRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateServiceLevelObjectiveOutput](src/AmazonCloudwatch/Models/UpdateServiceLevelObjectiveOutput.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceLevelObjectiveError](src/AmazonCloudwatch/Errors/UpdateServiceLevelObjectiveError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateServiceLevelObjectiveOutput, UpdateServiceLevelObjectiveError&gt;&gt; UpdateServiceLevelObjectiveAsResult(UpdateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SourceApi

> Source: [SourceApi](src/AmazonCloudwatch/Api/SourceApi.cs)

<details>
<summary><code>Task AssociateSourceToS3TableIntegration(AssociateSourceToS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a data source with an S3 Table Integration for query access in the 'logs' namespace. This enables querying log data using analytics engines that support Iceberg such as Amazon Athena, Amazon Redshift, and Apache Spark.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SourceApi.AssociateSourceToS3TableIntegration(new AssociateSourceToS3TableIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchSourceApi.Logs20140328AssociateSourceToS3TableIntegration,
    });
}
catch (ApiException<AssociateSourceToS3TableIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SourceApi.AssociateSourceToS3TableIntegrationAsResult(
    new AssociateSourceToS3TableIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchSourceApi.Logs20140328AssociateSourceToS3TableIntegration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateSourceToS3TableIntegrationOperationRequest](src/AmazonCloudwatch/Requests/SourceApi/AssociateSourceToS3TableIntegrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[AssociateSourceToS3TableIntegrationError](src/AmazonCloudwatch/Errors/AssociateSourceToS3TableIntegrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateSourceToS3TableIntegrationError&gt;&gt; AssociateSourceToS3TableIntegrationAsResult(AssociateSourceToS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateSourceFromS3TableIntegration(DisassociateSourceFromS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a data source from an S3 Table Integration, removing query access and deleting all associated data from the integration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SourceApi.DisassociateSourceFromS3TableIntegration(
        new DisassociateSourceFromS3TableIntegrationOperationRequest
        {
            XAmzTarget = XAmzTargetDisassociateSourceFromS3TableIntegration.Logs20140328DisassociateSourceFromS3TableIntegration,
        });
}
catch (ApiException<DisassociateSourceFromS3TableIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SourceApi.DisassociateSourceFromS3TableIntegrationAsResult(
    new DisassociateSourceFromS3TableIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateSourceFromS3TableIntegration.Logs20140328DisassociateSourceFromS3TableIntegration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateSourceFromS3TableIntegrationOperationRequest](src/AmazonCloudwatch/Requests/SourceApi/DisassociateSourceFromS3TableIntegrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DisassociateSourceFromS3TableIntegrationError](src/AmazonCloudwatch/Errors/DisassociateSourceFromS3TableIntegrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateSourceFromS3TableIntegrationError&gt;&gt; DisassociateSourceFromS3TableIntegrationAsResult(DisassociateSourceFromS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSourcesForS3TableIntegration(ListSourcesForS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of data source associations for a specified S3 Table Integration, showing which data sources are currently associated for query access.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SourceApi.ListSourcesForS3TableIntegration(new ListSourcesForS3TableIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetListSourcesForS3TableIntegration.Logs20140328ListSourcesForS3TableIntegration,
    });
}
catch (ApiException<ListSourcesForS3TableIntegrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SourceApi.ListSourcesForS3TableIntegrationAsResult(
    new ListSourcesForS3TableIntegrationOperationRequest
    {
        XAmzTarget = XAmzTargetListSourcesForS3TableIntegration.Logs20140328ListSourcesForS3TableIntegration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSourcesForS3TableIntegrationOperationRequest](src/AmazonCloudwatch/Requests/SourceApi/ListSourcesForS3TableIntegrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListSourcesForS3TableIntegrationError](src/AmazonCloudwatch/Errors/ListSourcesForS3TableIntegrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSourcesForS3TableIntegrationError&gt;&gt; ListSourcesForS3TableIntegrationAsResult(ListSourcesForS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SubscriptionFilterApi

> Source: [SubscriptionFilterApi](src/AmazonCloudwatch/Api/SubscriptionFilterApi.cs)

<details>
<summary><code>Task DeleteSubscriptionFilter(DeleteSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified subscription filter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubscriptionFilterApi.DeleteSubscriptionFilter(new DeleteSubscriptionFilterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchSubscriptionFilterApi.Logs20140328DeleteSubscriptionFilter,
    });
}
catch (ApiException<DeleteSubscriptionFilterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SubscriptionFilterApi.DeleteSubscriptionFilterAsResult(
    new DeleteSubscriptionFilterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchSubscriptionFilterApi.Logs20140328DeleteSubscriptionFilter,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSubscriptionFilterOperationRequest](src/AmazonCloudwatch/Requests/SubscriptionFilterApi/DeleteSubscriptionFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteSubscriptionFilterError](src/AmazonCloudwatch/Errors/DeleteSubscriptionFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSubscriptionFilterError&gt;&gt; DeleteSubscriptionFilterAsResult(DeleteSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSubscriptionFilters(DescribeSubscriptionFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the subscription filters for the specified log group. You can list all the subscription filters or filter the results by prefix. The results are ASCII-sorted by filter name.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubscriptionFilterApi.DescribeSubscriptionFilters(new DescribeSubscriptionFiltersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSubscriptionFilters.Logs20140328DescribeSubscriptionFilters,
    });
}
catch (ApiException<DescribeSubscriptionFiltersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SubscriptionFilterApi.DescribeSubscriptionFiltersAsResult(
    new DescribeSubscriptionFiltersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeSubscriptionFilters.Logs20140328DescribeSubscriptionFilters,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSubscriptionFiltersOperationRequest](src/AmazonCloudwatch/Requests/SubscriptionFilterApi/DescribeSubscriptionFiltersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeSubscriptionFiltersError](src/AmazonCloudwatch/Errors/DescribeSubscriptionFiltersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeSubscriptionFiltersError&gt;&gt; DescribeSubscriptionFiltersAsResult(DescribeSubscriptionFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutSubscriptionFilter(PutSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a subscription filter and associates it with the specified log group. With subscription filters, you can subscribe to a real-time stream of log events ingested through PutLogEvents and have them delivered to a specific destination. When log events are sent to the receiving service, they are Base64 encoded and compressed with the GZIP format. The following destinations are supported for subscription filters: An Amazon Kinesis data stream belonging to the same account as the subscription filter, for same-account delivery. A logical destination created with PutDestination that belongs to a different account, for cross-account delivery. We currently support Kinesis Data Streams and Firehose as logical destinations. An Amazon Kinesis Data Firehose delivery stream that belongs to the same account as the subscription filter, for same-account delivery. An Lambda function that belongs to the same account as the subscription filter, for same-account delivery. Each log group can have up to two subscription filters associated with it. If you are updating an existing filter, you must specify the correct name in filterName. Using regular expressions in filter patterns is suppo

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SubscriptionFilterApi.PutSubscriptionFilter(new PutSubscriptionFilterOperationRequest
    {
        XAmzTarget = XAmzTargetPutSubscriptionFilter.Logs20140328PutSubscriptionFilter,
    });
}
catch (ApiException<PutSubscriptionFilterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SubscriptionFilterApi.PutSubscriptionFilterAsResult(new PutSubscriptionFilterOperationRequest
{
    XAmzTarget = XAmzTargetPutSubscriptionFilter.Logs20140328PutSubscriptionFilter,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutSubscriptionFilterOperationRequest](src/AmazonCloudwatch/Requests/SubscriptionFilterApi/PutSubscriptionFilterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutSubscriptionFilterError](src/AmazonCloudwatch/Errors/PutSubscriptionFilterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutSubscriptionFilterError&gt;&gt; PutSubscriptionFilterAsResult(PutSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SyslogConfigurationApi

> Source: [SyslogConfigurationApi](src/AmazonCloudwatch/Api/SyslogConfigurationApi.cs)

<details>
<summary><code>Task DeleteSyslogConfiguration(DeleteSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a syslog configuration for a log group. After deletion, syslog data is no longer ingested through the specified VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SyslogConfigurationApi.DeleteSyslogConfiguration(new DeleteSyslogConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchSyslogConfigurationApi.Logs20140328DeleteSyslogConfiguration,
    });
}
catch (ApiException<DeleteSyslogConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SyslogConfigurationApi.DeleteSyslogConfigurationAsResult(
    new DeleteSyslogConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchSyslogConfigurationApi.Logs20140328DeleteSyslogConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSyslogConfigurationOperationRequest](src/AmazonCloudwatch/Requests/SyslogConfigurationApi/DeleteSyslogConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteSyslogConfigurationError](src/AmazonCloudwatch/Errors/DeleteSyslogConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSyslogConfigurationError&gt;&gt; DeleteSyslogConfigurationAsResult(DeleteSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListSyslogConfigurations(ListSyslogConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of syslog configurations. You can optionally filter the results by log group or VPC endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SyslogConfigurationApi.ListSyslogConfigurations(new ListSyslogConfigurationsOperationRequest
    {
        XAmzTarget = XAmzTargetListSyslogConfigurations.Logs20140328ListSyslogConfigurations,
    });
}
catch (ApiException<ListSyslogConfigurationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SyslogConfigurationApi.ListSyslogConfigurationsAsResult(
    new ListSyslogConfigurationsOperationRequest
    {
        XAmzTarget = XAmzTargetListSyslogConfigurations.Logs20140328ListSyslogConfigurations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSyslogConfigurationsOperationRequest](src/AmazonCloudwatch/Requests/SyslogConfigurationApi/ListSyslogConfigurationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListSyslogConfigurationsError](src/AmazonCloudwatch/Errors/ListSyslogConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListSyslogConfigurationsError&gt;&gt; ListSyslogConfigurationsAsResult(ListSyslogConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutSyslogConfiguration(PutSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a syslog configuration for a log group. This enables ingestion of syslog data through the specified VPC endpoint into the log group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SyslogConfigurationApi.PutSyslogConfiguration(new PutSyslogConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetPutSyslogConfiguration.Logs20140328PutSyslogConfiguration,
    });
}
catch (ApiException<PutSyslogConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SyslogConfigurationApi.PutSyslogConfigurationAsResult(
    new PutSyslogConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetPutSyslogConfiguration.Logs20140328PutSyslogConfiguration,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutSyslogConfigurationOperationRequest](src/AmazonCloudwatch/Requests/SyslogConfigurationApi/PutSyslogConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutSyslogConfigurationError](src/AmazonCloudwatch/Errors/PutSyslogConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutSyslogConfigurationError&gt;&gt; PutSyslogConfigurationAsResult(PutSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Transformer

> Source: [Transformer](src/AmazonCloudwatch/Api/Transformer.cs)

<details>
<summary><code>Task DeleteTransformer(DeleteTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the log transformer for the specified log group. As soon as you do this, the transformation of incoming log events according to that transformer stops. If this account has an account-level transformer that applies to this log group, the log group begins using that account-level transformer when this log-group level transformer is deleted. After you delete a transformer, be sure to edit any metric filters or subscription filters that relied on the transformed versions of the log events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transformer.DeleteTransformer(new DeleteTransformerOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchTransformerApi.Logs20140328DeleteTransformer,
    });
}
catch (ApiException<DeleteTransformerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Transformer.DeleteTransformerAsResult(new DeleteTransformerOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchTransformerApi.Logs20140328DeleteTransformer,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTransformerOperationRequest](src/AmazonCloudwatch/Requests/Transformer/DeleteTransformerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DeleteTransformerError](src/AmazonCloudwatch/Errors/DeleteTransformerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteTransformerError&gt;&gt; DeleteTransformerAsResult(DeleteTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTransformer(GetTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the information about the log transformer associated with this log group. This operation returns data only for transformers created at the log group level. To get information for an account-level transformer, use DescribeAccountPolicies.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transformer.GetTransformer(new GetTransformerOperationRequest
    {
        XAmzTarget = XAmzTargetGetTransformer.Logs20140328GetTransformer,
    });
}
catch (ApiException<GetTransformerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Transformer.GetTransformerAsResult(new GetTransformerOperationRequest
{
    XAmzTarget = XAmzTargetGetTransformer.Logs20140328GetTransformer,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTransformerOperationRequest](src/AmazonCloudwatch/Requests/Transformer/GetTransformerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[GetTransformerError](src/AmazonCloudwatch/Errors/GetTransformerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetTransformerError&gt;&gt; GetTransformerAsResult(GetTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutTransformer(PutTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a log transformer for a single log group. You use log transformers to transform log events into a different format, making them easier for you to process and analyze. You can also transform logs from different sources into standardized formats that contains relevant, source-specific information. After you have created a transformer, CloudWatch Logs performs the transformations at the time of log ingestion. You can then refer to the transformed versions of the logs during operations such as querying with CloudWatch Logs Insights or creating metric filters or subscription filers. You can also use a transformer to copy metadata from metadata keys into the log events themselves. This metadata can include log group name, log stream name, account ID and Region. A transformer for a log group is a series of processors, where each processor applies one type of transformation to the log events ingested into this log group. The processors work one after another, in the order that you list them, like a pipeline. For more information about the available processors to use in a transformer, see Processors that you can use. Having log events in standardized format enables visibi

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transformer.PutTransformer(new PutTransformerOperationRequest
    {
        XAmzTarget = XAmzTargetPutTransformer.Logs20140328PutTransformer,
    });
}
catch (ApiException<PutTransformerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Transformer.PutTransformerAsResult(new PutTransformerOperationRequest
{
    XAmzTarget = XAmzTargetPutTransformer.Logs20140328PutTransformer,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutTransformerOperationRequest](src/AmazonCloudwatch/Requests/Transformer/PutTransformerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[PutTransformerError](src/AmazonCloudwatch/Errors/PutTransformerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutTransformerError&gt;&gt; PutTransformerAsResult(PutTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestTransformer(TestTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to test a log transformer. You enter the transformer configuration and a set of log events to test with. The operation responds with an array that includes the original log events and the transformed versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Transformer.TestTransformer(new TestTransformerOperationRequest
    {
        XAmzTarget = XAmzTargetTestTransformer.Logs20140328TestTransformer,
    });
}
catch (ApiException<TestTransformerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Transformer.TestTransformerAsResult(new TestTransformerOperationRequest
{
    XAmzTarget = XAmzTargetTestTransformer.Logs20140328TestTransformer,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestTransformerOperationRequest](src/AmazonCloudwatch/Requests/Transformer/TestTransformerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[TestTransformerError](src/AmazonCloudwatch/Errors/TestTransformerError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestTransformerError&gt;&gt; TestTransformerAsResult(TestTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WorkloadApi

> Source: [WorkloadApi](src/AmazonCloudwatch/Api/WorkloadApi.cs)

<details>
<summary><code>Task AddWorkload(AddWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a workload to a component. Each component can have at most five workloads.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkloadApi.AddWorkload(new AddWorkloadOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCloudWatchWorkloadApi.Ec2WindowsBarleyServiceAddWorkload,
    });
}
catch (ApiException<AddWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkloadApi.AddWorkloadAsResult(new AddWorkloadOperationRequest
{
    XAmzTarget = XAmzTargetAmazonCloudWatchWorkloadApi.Ec2WindowsBarleyServiceAddWorkload,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddWorkloadOperationRequest](src/AmazonCloudwatch/Requests/WorkloadApi/AddWorkloadOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[AddWorkloadError](src/AmazonCloudwatch/Errors/AddWorkloadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddWorkloadError&gt;&gt; AddWorkloadAsResult(AddWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeWorkload(DescribeWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a workload and its configuration.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkloadApi.DescribeWorkload(new DescribeWorkloadOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeWorkload.Ec2WindowsBarleyServiceDescribeWorkload,
    });
}
catch (ApiException<DescribeWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkloadApi.DescribeWorkloadAsResult(new DescribeWorkloadOperationRequest
{
    XAmzTarget = XAmzTargetDescribeWorkload.Ec2WindowsBarleyServiceDescribeWorkload,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeWorkloadOperationRequest](src/AmazonCloudwatch/Requests/WorkloadApi/DescribeWorkloadOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[DescribeWorkloadError](src/AmazonCloudwatch/Errors/DescribeWorkloadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeWorkloadError&gt;&gt; DescribeWorkloadAsResult(DescribeWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListWorkloads(ListWorkloadsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the workloads that are configured on a given component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkloadApi.ListWorkloads(new ListWorkloadsOperationRequest
    {
        XAmzTarget = XAmzTargetListWorkloads.Ec2WindowsBarleyServiceListWorkloads,
    });
}
catch (ApiException<ListWorkloadsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkloadApi.ListWorkloadsAsResult(new ListWorkloadsOperationRequest
{
    XAmzTarget = XAmzTargetListWorkloads.Ec2WindowsBarleyServiceListWorkloads,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkloadsOperationRequest](src/AmazonCloudwatch/Requests/WorkloadApi/ListWorkloadsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[ListWorkloadsError](src/AmazonCloudwatch/Errors/ListWorkloadsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListWorkloadsError&gt;&gt; ListWorkloadsAsResult(ListWorkloadsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveWorkload(RemoveWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove workload from a component.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkloadApi.RemoveWorkload(new RemoveWorkloadOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveWorkload.Ec2WindowsBarleyServiceRemoveWorkload,
    });
}
catch (ApiException<RemoveWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkloadApi.RemoveWorkloadAsResult(new RemoveWorkloadOperationRequest
{
    XAmzTarget = XAmzTargetRemoveWorkload.Ec2WindowsBarleyServiceRemoveWorkload,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveWorkloadOperationRequest](src/AmazonCloudwatch/Requests/WorkloadApi/RemoveWorkloadOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[RemoveWorkloadError](src/AmazonCloudwatch/Errors/RemoveWorkloadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveWorkloadError&gt;&gt; RemoveWorkloadAsResult(RemoveWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateWorkload(UpdateWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a workload to a component. Each component can have at most five workloads.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WorkloadApi.UpdateWorkload(new UpdateWorkloadOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateWorkload.Ec2WindowsBarleyServiceUpdateWorkload,
    });
}
catch (ApiException<UpdateWorkloadError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.WorkloadApi.UpdateWorkloadAsResult(new UpdateWorkloadOperationRequest
{
    XAmzTarget = XAmzTargetUpdateWorkload.Ec2WindowsBarleyServiceUpdateWorkload,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateWorkloadOperationRequest](src/AmazonCloudwatch/Requests/WorkloadApi/UpdateWorkloadOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudwatch/Core/Exceptions/ApiException.cs)&lt;[UpdateWorkloadError](src/AmazonCloudwatch/Errors/UpdateWorkloadError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateWorkloadError&gt;&gt; UpdateWorkloadAsResult(UpdateWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

