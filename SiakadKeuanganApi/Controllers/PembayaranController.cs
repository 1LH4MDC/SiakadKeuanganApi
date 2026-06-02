using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PembayaranController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PembayaranController(AppDbContext context) { _context = context; }

        // GET /api/Pembayaran/{nim}
        [HttpGet("{nim}")]
        public async Task<IActionResult> GetByNim(string nim)
        {
            var keu = await _context.Keuangans.FirstOrDefaultAsync(x => x.MahasiswaId == nim);
            var mhs = await _context.Mahasiswas.FirstOrDefaultAsync(x => x.Id == nim);

            if (keu == null || mhs == null)
                return NotFound(new { success = false, message = "Data tidak ditemukan" });

            var riwayat = JsonSerializer.Deserialize<List<string>>(keu.RiwayatPembayaran) ?? new();

            return Ok(new
            {
                success = true,
                data = new { nim = mhs.Id, nama = mhs.Nama, riwayatPembayaran = riwayat }
            });
        }

        // POST /api/Pembayaran
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PembayaranInput input)
        {
            var keu = await _context.Keuangans
                .FirstOrDefaultAsync(x => x.MahasiswaId == input.MahasiswaId);

            if (keu == null)
                return NotFound(new { success = false, message = "Data keuangan tidak ditemukan" });

            var riwayat = JsonSerializer.Deserialize<List<string>>(keu.RiwayatPembayaran) ?? new();
            riwayat.Add($"{input.Keterangan} - Rp {input.JumlahBayar:N0} ({DateTime.UtcNow:dd/MM/yyyy})");
            keu.RiwayatPembayaran = JsonSerializer.Serialize(riwayat);

            if (input.JumlahBayar >= keu.NilaiUKT)
                keu.StatusTagihan = "Lunas";

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Pembayaran berhasil dicatat" });
        }
    }
}