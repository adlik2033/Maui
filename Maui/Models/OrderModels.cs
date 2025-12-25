using System.Text.Json.Serialization;

namespace Maui.Models
{
    public class Order
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("orderNumber")]
        public int OrderNumber { get; set; }

        [JsonPropertyName("totalAmount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("items")]
        public List<Item> Items { get; set; } = new();
    }

    public class CreateOrderRequest
    {
        [JsonPropertyName("itemIds")]
        public List<int> ItemIds { get; set; } = new();

        [JsonPropertyName("couponIds")]
        public List<int> CouponIds { get; set; } = new();
    }
}