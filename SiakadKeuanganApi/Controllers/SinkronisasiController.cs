using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Services;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SinkronisasiController : ControllerBase
    {
        private readonly SyncService _syncService;
        private readonly AppDbContext _context;

        public SinkronisasiController(SyncService syncService, AppDbContext context)
        {
            _syncService = syncService;
            _context = context;
        }

        // POST /api/Sinkronisasi/mahasiswa
        [HttpPost("mahasiswa")]
        public async Task<IActionResult> Sync()
        {
            await _syncService.SyncDataAsync();
            return Ok(new { success = true, message = "Sinkronisasi data mahasiswa berhasil" });
        }

        // GET /api/Sinkronisasi/mahasiswa
        [HttpGet("mahasiswa")]
        public async Task<IActionResult> GetAll()
        {
            var mahasiswas = await _context.Mahasiswas.ToListAsync();
            var result = mahasiswas.Select(m => new
            {
                id = m.Id,
                nama = m.Nama,
                programStudi = m.ProgramStudi,
                mataKuliah = JsonSerializer.Deserialize<List<string>>(m.MataKuliah) ?? new(),
                statusAkademik = m.StatusAkademik,
                createdAt = m.CreatedAt
            }).ToList();

            return Ok(new { success = true, count = result.Count, data = result });
        }
    }
}