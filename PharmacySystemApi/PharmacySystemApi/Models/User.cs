using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class User
    {
        public User()
        {
            Purchases = new HashSet<Purchase>();
        }

        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? FullName { get; set; }
        public string? Role { get; set; }

        public virtual ICollection<Purchase> Purchases { get; set; }
    }
}
