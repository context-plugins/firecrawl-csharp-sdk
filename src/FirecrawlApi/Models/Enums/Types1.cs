using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Types1>))]
public sealed record Types1 : OpenStringEnum<Types1>
{
    private Types1(string value) : base(value)
    {
    }

    public static readonly Types1 Doc = new("doc");

    public static readonly Types1 Issue = new("issue");

    public static readonly Types1 PullRequest = new("pull_request");

    public static readonly Types1 Readme = new("readme");

    public TResult Match<TResult>(Func<TResult> onDoc,
        Func<TResult> onIssue,
        Func<TResult> onPullRequest,
        Func<TResult> onReadme,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Doc => onDoc(),
            _ when this == Issue => onIssue(),
            _ when this == PullRequest => onPullRequest(),
            _ when this == Readme => onReadme(),
            _ => otherwise(Value)
        };

    public void Match(Action onDoc, Action onIssue, Action onPullRequest, Action onReadme, Action<string> otherwise)
    {
        if (this == Doc) onDoc();
        else if (this == Issue) onIssue();
        else if (this == PullRequest) onPullRequest();
        else if (this == Readme) onReadme();
        else otherwise(Value);
    }
}
