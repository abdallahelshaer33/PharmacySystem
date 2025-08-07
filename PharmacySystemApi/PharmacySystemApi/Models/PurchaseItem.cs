using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class PurchaseItem
    {
        public int Id { get; set; }
        public int? PurchaseId { get; set; }
        public int? MedicineId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitCost { get; set; }

        public virtual Medicine? Medicine { get; set; }
        public virtual Purchase? Purchase { get; set; }
    }
}
