using System.Text.Json.Serialization;

namespace Soenneker.Dtos.WebPush.SubscriptionKeys;

/// <summary>The base64url-encoded public key and authentication secret supplied by the browser.</summary>
public sealed record WebPushSubscriptionKeys(
    [property: JsonPropertyName("p256dh")] string P256dh,
    [property: JsonPropertyName("auth")] string Auth)
{
    public override string ToString() => nameof(WebPushSubscriptionKeys);
}
