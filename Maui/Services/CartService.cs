using Maui.Models;

namespace Maui.Services
{
    public class CartService
    {
        private List<Item> _cartItems = new();

        public List<Item> CartItems => _cartItems;

        public decimal CartTotal => _cartItems.Sum(item => item.Price);

        public int CartCount => _cartItems.Count;

        public void AddToCart(Item item)
        {
            if (!_cartItems.Any(i => i.Id == item.Id))
            {
                _cartItems.Add(item);
            }
        }

        public void RemoveFromCart(Item item)
        {
            _cartItems.RemoveAll(i => i.Id == item.Id);
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }
    }
}