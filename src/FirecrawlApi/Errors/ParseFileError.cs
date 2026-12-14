using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ParseFileError : ApiError
{
    private readonly Optional<Parse400ErrorParseFile> _parse400ErrorParseFileValue;

    private readonly Optional<Parse402ErrorParseFile> _parse402ErrorParseFileValue;

    private readonly Optional<Parse429ErrorParseFile> _parse429ErrorParseFileValue;

    private readonly Optional<Parse500ErrorParseFile> _parse500ErrorParseFileValue;

    private ParseFileError(Optional<Parse400ErrorParseFile> parse400ErrorParseFileValue,
        Optional<Parse402ErrorParseFile> parse402ErrorParseFileValue,
        Optional<Parse429ErrorParseFile> parse429ErrorParseFileValue,
        Optional<Parse500ErrorParseFile> parse500ErrorParseFileValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _parse400ErrorParseFileValue = parse400ErrorParseFileValue;
        _parse402ErrorParseFileValue = parse402ErrorParseFileValue;
        _parse429ErrorParseFileValue = parse429ErrorParseFileValue;
        _parse500ErrorParseFileValue = parse500ErrorParseFileValue;
    }

    private static ParseFileError AsParse400ErrorParseFile(Parse400ErrorParseFile value) =>
        new(Optional<Parse400ErrorParseFile>.Some(value), default, default, default, default);

    private static ParseFileError AsParse402ErrorParseFile(Parse402ErrorParseFile value) =>
        new(default, Optional<Parse402ErrorParseFile>.Some(value), default, default, default);

    private static ParseFileError AsParse429ErrorParseFile(Parse429ErrorParseFile value) =>
        new(default, default, Optional<Parse429ErrorParseFile>.Some(value), default, default);

    private static ParseFileError AsParse500ErrorParseFile(Parse500ErrorParseFile value) =>
        new(default, default, default, Optional<Parse500ErrorParseFile>.Some(value), default);

    private static ParseFileError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetParse400ErrorParseFile([NotNullWhen(true)] out Parse400ErrorParseFile? value) =>
        _parse400ErrorParseFileValue.TryGetValue(out value);

    public bool TryGetParse402ErrorParseFile([NotNullWhen(true)] out Parse402ErrorParseFile? value) =>
        _parse402ErrorParseFileValue.TryGetValue(out value);

    public bool TryGetParse429ErrorParseFile([NotNullWhen(true)] out Parse429ErrorParseFile? value) =>
        _parse429ErrorParseFileValue.TryGetValue(out value);

    public bool TryGetParse500ErrorParseFile([NotNullWhen(true)] out Parse500ErrorParseFile? value) =>
        _parse500ErrorParseFileValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Parse400ErrorParseFile, TResult> onParse400ErrorParseFile,
        Func<Parse402ErrorParseFile, TResult> onParse402ErrorParseFile,
        Func<Parse429ErrorParseFile, TResult> onParse429ErrorParseFile,
        Func<Parse500ErrorParseFile, TResult> onParse500ErrorParseFile,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetParse400ErrorParseFile(out var parse400ErrorParseFileValue) => onParse400ErrorParseFile(
                parse400ErrorParseFileValue),
            _ when TryGetParse402ErrorParseFile(out var parse402ErrorParseFileValue) => onParse402ErrorParseFile(
                parse402ErrorParseFileValue),
            _ when TryGetParse429ErrorParseFile(out var parse429ErrorParseFileValue) => onParse429ErrorParseFile(
                parse429ErrorParseFileValue),
            _ when TryGetParse500ErrorParseFile(out var parse500ErrorParseFileValue) => onParse500ErrorParseFile(
                parse500ErrorParseFileValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ParseFileError)} holds no value.")
        };

    public void Match(Action<Parse400ErrorParseFile> onParse400ErrorParseFile,
        Action<Parse402ErrorParseFile> onParse402ErrorParseFile,
        Action<Parse429ErrorParseFile> onParse429ErrorParseFile,
        Action<Parse500ErrorParseFile> onParse500ErrorParseFile,
        Action<RawError> otherwise)
    {
        if (TryGetParse400ErrorParseFile(out var parse400ErrorParseFileValue)) onParse400ErrorParseFile(
            parse400ErrorParseFileValue);
        else if (TryGetParse402ErrorParseFile(out var parse402ErrorParseFileValue)) onParse402ErrorParseFile(
            parse402ErrorParseFileValue);
        else if (TryGetParse429ErrorParseFile(out var parse429ErrorParseFileValue)) onParse429ErrorParseFile(
            parse429ErrorParseFileValue);
        else if (TryGetParse500ErrorParseFile(out var parse500ErrorParseFileValue)) onParse500ErrorParseFile(
            parse500ErrorParseFileValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ParseFileError)} holds no value.");
    }

    private static Task<ParseFileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Parse400ErrorParseFile>().As(AsParse400ErrorParseFile),
            402 => response.Json<Parse402ErrorParseFile>().As(AsParse402ErrorParseFile),
            429 => response.Json<Parse429ErrorParseFile>().As(AsParse429ErrorParseFile),
            500 => response.Json<Parse500ErrorParseFile>().As(AsParse500ErrorParseFile),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ParseFileError> Response { get; } = new(Create);
}
