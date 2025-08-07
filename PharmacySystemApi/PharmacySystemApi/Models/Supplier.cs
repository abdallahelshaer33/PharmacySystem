using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class Supplier
    {
        public Supplier()
        {
            Medicines = new HashSet<Medicine>();
            Purchases = new HashSet<Purchase>();
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }

        public virtual ICollection<Medicine> Medicines { get; set; }
        public virtual ICollection<Purchase> Purchases { get; set; }
    }
}
