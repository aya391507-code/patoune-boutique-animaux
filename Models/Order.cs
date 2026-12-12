using Microsoft.AspNetCore.Identity;

namespace WebApplication2.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public float TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }

        // Lien avec l'utilisateur dans Identity
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        // Articles de la commande
        public List<OrderItem> Items { get; set; } = new();
    }
}