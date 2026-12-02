using System.Text.Json.Serialization;
using AdobeCampaign.Core.Models;

namespace AdobeCampaign.Models;

public record SubscriptionRequestAdobeCampaignStandardSubscriptionsApi
{
    [JsonPropertyName("service")]
    public required ServiceAdobeCampaignStandardSubscriptionsApi Service { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
