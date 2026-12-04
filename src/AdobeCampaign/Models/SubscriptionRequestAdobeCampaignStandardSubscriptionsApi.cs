using System;
using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

public record SubscriptionRequestAdobeCampaignStandardSubscriptionsApi
{
    [JsonPropertyName("service")]
    public required ServiceAdobeCampaignStandardSubscriptionsApi Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
