using CrudApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CrudApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Item> Items { get; set; }
    }
}