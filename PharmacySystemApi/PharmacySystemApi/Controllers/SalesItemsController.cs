using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesItemsController : ControllerBase
    {
        private readonly PharmacyDBContext _db;

        public SalesItemsController(PharmacyDBContext db)
        {
            _db = db;
            
        }

        [HttpGet("Bill")]
        public async Task<IActionResult> GetBill()
        {
            var items = await _db.SaleItems
                .Include(s => s.Medicine)
                .Select(s => new {
                s.Sale.CustomerName,
                s.Medicine.Name,
                s.Medicine.GenericName,
                s.Medicine.Price,
                s.Quantity,                
                s.Sale.TotalAmount,
                s.Sale.SaleDate                             
                }).ToListAsync();
            return Ok (items);
        }

        [HttpGet("Top_Sold_Medicines")]
        public async Task<IActionResult> GetTopSoldMedicines()
        {
            var result = await _db.SaleItems
                .GroupBy(s => s.MedicineId)
                .Select(g => new
                {
                    medicineName = g.First().Medicine.Name,
                    totalQuantiy = g.Sum(s =>s.Quantity)
                }).OrderByDescending(x=>x.totalQuantiy)
                .Take(5)
                .ToListAsync();
            return Ok (result);

        }
    }
}
