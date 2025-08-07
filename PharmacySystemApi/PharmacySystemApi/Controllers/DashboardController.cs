using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacySystemApi.Data;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly PharmacyDBContext _db;
        public DashboardController(PharmacyDBContext db)
        {
            _db = db;
            
        }
        [HttpGet("admin")]
        public IActionResult GetAdminStats()
        {
            var usersCount = _db.Users.Count();
            var MediinesCount = _db.Medicines.Count();
            var salesTotal = _db.Sales.Sum(s=>s.TotalAmount);
            var supplierCount = _db.Suppliers.Count();

            return Ok(new
            {
                usersCount, MediinesCount, supplierCount, salesTotal
            });
        }

        [HttpGet("Pharmacist")]
        public IActionResult GetPharmacistStats()
        {
            var lowsTock = _db.Medicines.Count(m => m.Quantity < 10);
            var expired = _db.Medicines.Count(m => m.ExpiryDate < DateTime.Now);
            var returnpurchase = _db.Purchases.OrderByDescending(p => p.PurchaseDate)
                .Take(5)
                .Select(p => new
                {
                    p.Id,
                    p.PurchaseDate,
                    p.TotalAmount
                });
            return Ok(new
            {
                lowsTock,
                expired,
                returnpurchase
            });
        }

        [HttpGet("Cashier")]
        public IActionResult GetCashiertStats()
        {
            var today = DateTime.Today;
            var salesToday = _db.Sales.Where(s=>s.SaleDate >= today).ToList();
            var totalSales = salesToday.Sum(s=>s.TotalAmount);
            var invoiceCount = salesToday.Count;

            return Ok(new
            {
                totalSales,
                invoiceCount
            });
        }
        }
}
