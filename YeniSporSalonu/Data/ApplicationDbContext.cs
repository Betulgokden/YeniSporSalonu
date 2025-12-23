using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using YeniSporSalonu.Models;

namespace YeniSporSalonu.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Uye> Uyeler { get; set; }
        public DbSet<YeniSporSalonu.Models.Admin> Admin { get; set; }
    }
}