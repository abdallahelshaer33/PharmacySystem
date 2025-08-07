using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;
using PharmacySystemApi.Dtos;
using PharmacySystemApi.Models;
using System.Diagnostics;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MidicensController : ControllerBase
    {
        private readonly PharmacyDBContext _db;

        public MidicensController(PharmacyDBContext db)
        {
            _db = db;

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var medicines = await _db.Medicines
                .Include(m => m.Supplier)
                .Select(m => new
                {
                    m.Id,
                    m.Name,
                    m.GenericName,
                    m.Category,
                    m.ExpiryDate,
                    m.Price,
                    m.Quantity,
                    m.SupplierId,
                    SupplierName = m.Supplier != null ? m.Supplier.Name : null

                })
                .ToListAsync();
            return Ok(medicines);
        }
        [HttpGet("LowStock")]
        public async Task<IActionResult> GetLowStock()
        {
            var lowstock = await _db.Medicines
                .Where(m => m.Quantity <= m.MinimumQuantity)
                .ToListAsync();
            return Ok(lowstock);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicineDto dto)
        {

            var med = new Medicine
            {
                Name = dto.Name,
                GenericName = dto.GenericName,
                Category = dto.Category,
                Description = dto.Description,
                ExpiryDate = dto.ExpiryDate,
                Price = dto.Price,
                Quantity = dto.Quantity,
                SupplierId = dto.SupplierId,
                MinimumQuantity = dto.MinimumQuantity
            };

            _db.Medicines.Add(med);
            await _db.SaveChangesAsync();
            return Ok(med);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicineDto update)
        {
            var med = await _db.Medicines.FindAsync(id);
            if (med == null)
            {
                return NotFound();
            }
            med.Name = update.Name;
            med.GenericName = update.GenericName;
            med.Category = update.Category;
            med.Description = update.Description;
            med.ExpiryDate = update.ExpiryDate;
            med.Price = update.Price;
            med.Quantity = update.Quantity;
            med.SupplierId = update.SupplierId;
            await _db.SaveChangesAsync();
            return Ok(med);


        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var med = await _db.Medicines.FindAsync(id);
            if (med == null)
            {
                return NotFound();
            }
            _db.Medicines.Remove(med);
            await _db.SaveChangesAsync();
            return Ok("Deleted ... ");
        }
        
    }
}
