using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReportController : ControllerBase
    {
        private readonly PharmacyDBContext _db;
        public SalesReportController(PharmacyDBContext db)
        {
            _db = db;
            
        }
        [HttpGet("Report")]
        public async Task<IActionResult> GetSalesReport()
        {
            var sales =await _db.Sales
                .Include(s=>s.user)
                .OrderByDescending(s=>s.SaleDate)
                .ToListAsync();
            return Ok(sales);

        }
        [HttpGet("filter")]
        public async Task<IActionResult> FilterSalesReport(DateTime startdate , DateTime enddate)
        {
            var sales = await _db.Sales
                .Where(s => s.SaleDate >= startdate && s.SaleDate <= enddate)
                .Select(s => new
                {
                    s.Id,
                    s.SaleDate,
                    s.CustomerName,
                    s.UserId
                }).ToListAsync();
            return Ok(sales);
        }
    }
}
