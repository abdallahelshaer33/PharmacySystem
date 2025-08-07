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

    public class AdminController : ControllerBase
    {
        private readonly PharmacyDBContext _db;

        public AdminController(PharmacyDBContext db)
        {
            _db = db;

        }
      
       
       
    }
}