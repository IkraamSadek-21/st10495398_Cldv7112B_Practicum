using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using st10495398_Cldv7112B_Practicum.Data;
using st10495398_Cldv7112B_Practicum.Models;
using System;


namespace st10495398_Cldv7112B_Practicum.Controllers
{
    public class SensorController : Controller
    {


        [ApiController]
        [Route("api/[controller]")]
        public class SensorApiController : ControllerBase
        {
            private readonly AppDBContext _context;
            public SensorApiController(AppDBContext context)
            {
                _context = context;
            }


            [HttpPost]
            public async Task<IActionResult> PostSensorReading([FromBody] SensorReading reading)
            {
                if (reading == null)
                {
                    return BadRequest();
                }
                reading.RecordedAt = DateTime.UtcNow; // Set the RecordedAt to current UTC time
                _context.SensorReadings.Add(reading);
                await _context.SaveChangesAsync();
                return Ok();
            }

            [HttpGet]
            public IActionResult GetReadings()
            {
                var data = _context.SensorReadings
                        .OrderByDescending(x => x.RecordedAt)
                        .Take(20)
                        .ToList();
                return Ok(data);


            }




        }


    }
}
