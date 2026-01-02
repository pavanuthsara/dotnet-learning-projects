namespace CleanProducts.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public void UpdatePrice(decimal newPrice) 
        { 
            if(newPrice < 0) throw new ArgumentException("Price cannot be negative.");
            Price = newPrice;
        }
    }
}
