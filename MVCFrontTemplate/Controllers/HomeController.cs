using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCFrontTemplate.Data;
using MVCFrontTemplate.Models;
using System.Diagnostics;

namespace MVCFrontTemplate.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public HomeController(AppDbContext context)
        {
            _appDbContext = context;
        }

        public async Task<IActionResult> Index()
        {
            var services=await _appDbContext.Services.ToListAsync();
            return View(services);
        }

       
    }
}