using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class Medicine
    {
        public Medicine()
        {
            PurchaseItems = new HashSet<PurchaseItem>();
            SaleItems = new HashSet<SaleItem>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? GenericName { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? Price { get; set; }
        public int? Quantity { get; set; }
        public int? SupplierId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int  MinimumQuantity {get;set;}

        public virtual Supplier? Supplier { get; set; }
        public virtual ICollection<PurchaseItem> PurchaseItems { get; set; }
        public virtual ICollection<SaleItem> SaleItems { get; set; }
    }
}
