using EcommerceMVC.Models;

namespace EcommerceMVC.Services
{
    public interface ICartServices
    {
        List<CartItem> GetCartItems();
        void AddToCart(int productId, int quantity);
        void RemoveFromCart(int cartItemId);
        void ClearCart();
        decimal GetTotal();
    }
}
