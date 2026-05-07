using System;

namespace Application.Entities
{
    public class RestockRequest
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public int ProductId { get; set; }
        public int QuantityRequested { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; } = "Pending";

        public Store Store { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}