using System;
using System.Collections.Generic;

namespace PharmacySystemApi.Models
{
    public partial class Alert
    {
        public int Id { get; set; }
        public string? Message { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? IsRead { get; set; }
    }
}
