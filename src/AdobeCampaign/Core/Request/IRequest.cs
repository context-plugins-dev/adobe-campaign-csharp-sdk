using System.Net.Http;

namespace AdobeCampaign.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
