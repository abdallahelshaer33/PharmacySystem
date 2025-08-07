using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class SaleItem
    {
        public int Id { get; set; }
        public int? SaleId { get; set; }

        public int? MedicineId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }

        public virtual Medicine? Medicine { get; set; }
        public virtual Sale? Sale { get; set; }

        public decimal TotalPrice => (decimal)(Quantity * UnitPrice);
    }
}
