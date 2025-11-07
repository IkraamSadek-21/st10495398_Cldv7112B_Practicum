using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using st10495398_Cldv7112B_Practicum.Models;
///these will allow us to alter the base class dbcontext and use sql server as database provider
namespace st10495398_Cldv7112B_Practicum.Data
{
    public class AppDBContext : DbContext //defines custom class of dbcontext
    {


        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { } //constructor , basically saying which db to connect to 
        public DbSet<SensorReading> SensorReadings { get; set; } //list of objects, saying what you can query , referencing our items model.

    }
}
