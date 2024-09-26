using System;
namespace sgp_api.DTO
{
    public class DeviceRegistrationDto
    {
        public SubscriptionData Subscription { get; set; } = null!;
        public string[] Tags { get; set; } = null!;
    }

    public class SubscriptionData
    {
        public string Endpoint { get; set; } = null!;
        public Dictionary<string, string> Keys { get; set; } = null!;
        public long? ExpirationTime { get; set; }
    }
}

