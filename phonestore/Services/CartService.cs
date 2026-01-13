using System.Text.Json;
using System.Linq;
using Microsoft.AspNetCore.Http;
using phonestore.Models;

namespace phonestore.Services
{
    public class CartService
    {
        private const string SessionKey = "CART";
        private readonly ISession _session;

        public CartService(IHttpContextAccessor accessor)
        {
            _session = accessor.HttpContext!.Session;
        }

        public List<CartItem> GetCart()
        {
            var json = _session.GetString(SessionKey);
            return string.IsNullOrWhiteSpace(json)
                ? new List<CartItem>()
                : (JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>());
        }

        public void SaveCart(List<CartItem> items)
        {
            _session.SetString(SessionKey, JsonSerializer.Serialize(items));
        }

        public void Clear() => _session.Remove(SessionKey);

        public int CountItems() => GetCart().Sum(i => i.Quantity);

        public decimal Total() => GetCart().Sum(i => i.LineTotal);
    }
}
