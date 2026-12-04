using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AgentReadyDev.Core.ErrorResponse;
using AgentReadyDev.Core.Models;
using AgentReadyDev.Models;
using AgentReadyDev.Models.AnyOf;

namespace AgentReadyDev.Errors;

public sealed class AskPostError : ApiError
{
    private readonly Optional<AskResponseAskGet> _askResponseAskGetValue;

    private readonly Optional<Error> _errorValue;

    private AskPostError(Optional<AskResponseAskGet> askResponseAskGetValue,
        Optional<Error> errorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _askResponseAskGetValue = askResponseAskGetValue;
        _errorValue = errorValue;
    }

    private static AskPostError AsAskResponseAskGet(AskResponseAskGet value) =>
        new(Optional<AskResponseAskGet>.Some(value), default, default);

    private static AskPostError AsError(Error value) => new(default, Optional<Error>.Some(value), default);

    private static AskPostError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAskResponseAskGet([NotNullWhen(true)] out AskResponseAskGet? value) =>
        _askResponseAskGetValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AskResponseAskGet, TResult> onAskResponseAskGet,
        Func<Error, TResult> onError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAskResponseAskGet(out var askResponseAskGetValue) => onAskResponseAskGet(
                askResponseAskGetValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AskPostError)} holds no value.")
        };

    public void Match(Action<AskResponseAskGet> onAskResponseAskGet, Action<Error> onError, Action<RawError> otherwise)
    {
        if (TryGetAskResponseAskGet(out var askResponseAskGetValue)) onAskResponseAskGet(askResponseAskGetValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AskPostError)} holds no value.");
    }

    private static Task<AskPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 429 or 500 or 503 => response.Json<Error>().As(AsError),
            404 => response.Json<AskResponseAskGet>().As(AsAskResponseAskGet),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AskPostError> Response { get; } = new(Create);
}
