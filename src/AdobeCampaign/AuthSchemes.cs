using AdobeCampaign.Core;
using AdobeCampaign.Core.Authentication;
using AdobeCampaign.Core.Authentication.ApiKey;
using AdobeCampaign.Core.Authentication.Bearer;

namespace AdobeCampaign;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme ApiKeyAuth { get; }
    public IAuthScheme SessionToken { get; }

    public AuthSchemes(AdobeCampaignClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("ADOBE_CAMPAIGN_BEARER_AUTH"));
        ApiKeyAuth =
            ApiKeyHeaderScheme.Create(
                "ApiKeyAuth",
                "X-Api-Key",
                options.ApiKeyAuthProvider,
                options.ApiKeyAuth ?? EnvironmentVariables.Get("ADOBE_CAMPAIGN_API_KEY_AUTH"));
        SessionToken =
            ApiKeyHeaderScheme.Create(
                "SessionToken",
                "X-Security-Token",
                options.SessionTokenProvider,
                options.SessionToken ?? EnvironmentVariables.Get("ADOBE_CAMPAIGN_SESSION_TOKEN"));
    }
}
