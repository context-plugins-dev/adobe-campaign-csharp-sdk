using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdobeCampaign.Core.ErrorResponse;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Errors;

public sealed class WorkflowPostEventError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private WorkflowPostEventError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static WorkflowPostEventError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static WorkflowPostEventError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(WorkflowPostEventError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(WorkflowPostEventError)} holds no value.");
    }

    private static Task<WorkflowPostEventError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<WorkflowPostEventError> Response { get; } = new(Create);
}
