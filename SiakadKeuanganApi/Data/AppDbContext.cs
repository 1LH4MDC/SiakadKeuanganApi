using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<MahasiswaEntity> Mahasiswas => Set<MahasiswaEntity>();
        public DbSet<KeuanganEntity> Keuangans => Set<KeuanganEntity>();
    }
}