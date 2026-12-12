namespace WebApplication2.Models.Help
{
    public class ListeCart
    {
        public List<Item> Items { get; private set; } = new List<Item>();
        public static readonly ListeCart Instance = new ListeCart();

        protected ListeCart() { }

        public void AddItem(Product prod)
        {
            var existing = Items.FirstOrDefault(i => i.Prod.ProductId == prod.ProductId);
            if (existing != null)
            {
                existing.quantite++;
                return;
            }
            Items.Add(new Item(prod) { quantite = 1 });
        }

        public void SetLessOneItem(Product prod)
        {
            var existing = Items.FirstOrDefault(i => i.Prod.ProductId == prod.ProductId);
            if (existing == null) return;

            if (existing.quantite <= 1)
                Items.Remove(existing);
            else
                existing.quantite--;
        }

        public void SetItemQuantity(Product prod, int quantity)
        {
            if (quantity <= 0)
            {
                RemoveItem(prod);
                return;
            }
            var existing = Items.FirstOrDefault(i => i.Prod.ProductId == prod.ProductId);
            if (existing != null)
                existing.quantite = quantity;
        }

        public void RemoveItem(Product prod)
        {
            Items.RemoveAll(i => i.Prod.ProductId == prod.ProductId);
        }

        public float GetSubTotal()
        {
            return Items.Sum(i => i.TotalPrice);
        }
    }
}