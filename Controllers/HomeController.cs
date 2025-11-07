using Microsoft.AspNetCore.Mvc;
using st10495398_Cldv7112B_Practicum.Data;
using st10495398_Cldv7112B_Practicum.Models;
using System;
using System.Diagnostics;

namespace st10495398_Cldv7112B_Practicum.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDBContext _context;
        public HomeController(AppDBContext context) => _context = context;

        public IActionResult Index()
        {
            var data = _context.SensorReadings.OrderByDescending(r => r.RecordedAt).Take(10).ToList();
            return View(data);
        }
    }
}

