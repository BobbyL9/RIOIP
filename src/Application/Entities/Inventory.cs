namespace Application.Entities
{
    public class Inventory
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public int ProductId { get; set; }
        public int QuantityOnHand { get; set; }
        public int RestockThreshold { get; set; }

        public Store Store { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}