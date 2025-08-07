using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class Sale
    {
        public Sale()
        {
            SaleItems = new HashSet<SaleItem>();
        }

        public int Id { get; set; }
        public DateTime? SaleDate { get; set; }
        public string? CustomerName { get; set; }
        public decimal? TotalAmount { get; set; }
        public int? UserId { get; set; }
        public User user {get;set;}
        public virtual ICollection<SaleItem> SaleItems { get; set; }
    }
}
