using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Models.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        readonly AppDbContext context;

        public OrderRepository(AppDbContext context)
        {
            this.context = context;
        }

        public void Add(Order order)
        {
            context.Orders.Add(order);
            context.SaveChanges();
        }

        public Order? GetById(int id)
        {
            return context.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == id);
        }
        public bool TryPlaceOrder(Order order, IDictionary<int, int> quantities, out string? error)
        {
            var ids = quantities.Keys.ToList();
            var products = context.Products.Where(p => ids.Contains(p.ProductId)).ToList();

            // 1. Vérifier le stock de chaque produit
            foreach (var (productId, qty) in quantities)
            {
                var product = products.FirstOrDefault(p => p.ProductId == productId);
                if (product == null)
                {
                    error = "Un des produits de votre panier n'existe plus.";
                    return false;
                }
                if (product.QteStock < qty)
                {
                    error = $"Stock insuffisant pour « {product.Name} » (disponible : {product.QteStock}).";
                    return false;
                }
            }

            // 2. Diminuer le stock
            foreach (var (productId, qty) in quantities)
            {
                products.First(p => p.ProductId == productId).QteStock -= qty;
            }

            // 3. Enregistrer la commande et le stock en une seule sauvegarde
            context.Orders.Add(order);
            context.SaveChanges();

            error = null;
            return true;
        }
        public IList<Order> GetByUserId(string userId)
        {
            return context.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        public IList<Order> GetAll()
        {
            return context.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }
    }
}