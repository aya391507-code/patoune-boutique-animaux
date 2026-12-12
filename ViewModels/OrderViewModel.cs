using System.ComponentModel.DataAnnotations;

namespace WebApplication2.ViewModels
{
    public class OrderViewModel
    {
        [Required(ErrorMessage = "L'adresse de livraison est obligatoire.")]
        public string Address { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = "CreditCard";
        public float TotalAmount { get; set; }
        public List<CartItemViewModel> CartItems { get; set; } = new();
    }
}