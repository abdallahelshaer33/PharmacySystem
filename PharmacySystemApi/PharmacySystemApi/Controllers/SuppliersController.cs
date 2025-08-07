using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystemApi.Data;
using System.Threading.Tasks;

namespace PharmacySystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly PharmacyDBContext _db;
        public SuppliersController(PharmacyDBContext db)
        {
            _db = db;
            
        }
        [HttpGet("All")]
        public async Task<IActionResult> GetAll()
        {
            var sup = await _db.Suppliers.ToListAsync();    
            return Ok(sup);
        }
    }
}
