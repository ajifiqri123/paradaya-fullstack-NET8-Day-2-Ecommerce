using EcommerceMVC.Data;
using EcommerceMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceMVC.Services
{
    public class CartServices : ICartServices
    {
        private readonly AppDbContext _context;

        public CartServices(AppDbContext context)
        {
            _context = context;
        }

        public List<CartItem> GetCartItems()
        {
            return _context.CartItems
                .Include(c => c.Product)
                .ToList();
        }

        public void AddToCart(int productId, int quantity)
        {
            var cartItem = _context.CartItems.FirstOrDefault(c => c.ProductId == productId);
            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            _context.SaveChanges();
        }

        public void RemoveFromCart(int cartItemId)
        {
            var cartItem = _context.CartItems.Find(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                _context.SaveChanges();
            }
        }

        public void ClearCart()
        {
            _context.CartItems.RemoveRange(_context.CartItems);
            _context.SaveChanges();
        }

        public decimal GetTotal()
        {
            return _context.CartItems
                .Include(c => c.Product)
                .Sum(c => c.Quantity * c.Product.Price);
        }
    }
}
