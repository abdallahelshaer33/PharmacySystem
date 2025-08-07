using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class Purchase
    {
        public Purchase()
        {
            PurchaseItems = new HashSet<PurchaseItem>();
        }

        public int Id { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public int? SupplierId { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? UserId { get; set; }

        public virtual Supplier? Supplier { get; set; }
        public virtual User? User { get; set; }
        public virtual ICollection<PurchaseItem> PurchaseItems { get; set; }
    }
}
