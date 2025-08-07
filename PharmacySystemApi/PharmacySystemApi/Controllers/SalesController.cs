using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;
using PharmacySystemApi.Dtos;
using PharmacySystemApi.Models;
using System.Threading.Tasks;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private PharmacyDBContext _db;

        public SalesController(PharmacyDBContext db)
        {
            _db = db;

        }
       
        [HttpPost]
        public async Task<IActionResult> CreateSale([FromBody] SalesDTO dto)
        {
            if (dto == null || dto.SaleItems == null || !dto.SaleItems.Any())
            {
                return BadRequest("Sale must contain at least one item.");

            }
            var sal = new Sale
            {
                CustomerName = dto.CustomerName,
                UserId = dto.UserId,
                SaleDate = DateTime.Now,
                SaleItems = new List<SaleItem>()
            };
            decimal total = 0;

            foreach (var item in dto.SaleItems)
            {
                var medicine = await _db.Medicines.FindAsync(item.MedicineId);
                if (medicine == null)
                    return BadRequest($"Medicine ID {item.MedicineId} Not Found ");
                if (medicine.Quantity < item.Quantity)
                    return BadRequest($"Not enough stock for {medicine.Name}");

                medicine.Quantity -= item.Quantity;

                sal.SaleItems.Add(new SaleItem
                {
                    MedicineId = item.MedicineId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice

                });

                total += item.Quantity * item.UnitPrice;


        }
            sal.TotalAmount = total;
            
            _db.Sales.Add(sal);
            await _db.SaveChangesAsync();
            return Ok(new
            {
                Message = "Sale completed successfully" ,
                sal.Id
            });

        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _db.Sales.Select(s =>s.SaleItems).ToListAsync();
            return Ok(sales);
        }
    } 
}
