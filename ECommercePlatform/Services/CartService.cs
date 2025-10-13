using ECommercePlatform.Data;
using ECommercePlatform.Extensions;
using ECommercePlatform.Models;
using ECommercePlatform.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ECommercePlatform.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "Cart";

        public CartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        // Отримати кошик із сесії
        private List<CartItem> GetCart()
        {
            return Session?.Get<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
        }

        // Зберегти кошик у сесію
        private void SaveCart(List<CartItem> cart)
        {
            Session?.Set(CartSessionKey, cart);
        }

        // Додати товар у кошик
        public async Task AddToCartAsync(int productId, int quantity = 1)
        {
            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(i => i.ProductId == productId);

            if (cartItem != null)
            {
                // Якщо товар вже є, збільшуємо кількість
                cartItem.Quantity += quantity;
            }
            else
            {
                // Перевіряємо, чи існує товар
                var product = await _context.Products.FindAsync(productId);
                if (product != null)
                {
                    // Якщо товару немає, додаємо новий
                    cart.Add(new CartItem { ProductId = productId, Quantity = quantity });
                }
            }
            SaveCart(cart);
        }

        // Видалити товар з кошика
        public void RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var cartItem = cart.FirstOrDefault(i => i.ProductId == productId);

            if (cartItem != null)
            {
                cart.Remove(cartItem);
                SaveCart(cart);
            }
        }

        // Отримати вміст кошика для відображення
        public async Task<List<CartItemViewModel>> GetCartItemsAsync()
        {
            var cart = GetCart();
            var productIds = cart.Select(i => i.ProductId).ToList();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            return cart.Select(item =>
            {
                var product = products.First(p => p.Id == item.ProductId);
                return new CartItemViewModel
                {
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl
                };
            }).ToList();
        }

        // Отримати загальну суму
        public async Task<decimal> GetTotalAsync()
        {
            var cartItems = await GetCartItemsAsync();
            return cartItems.Sum(item => item.Subtotal);
        }

        // Очистити кошик
        public void ClearCart()
        {
            Session?.Remove(CartSessionKey);
        }
    }
}
