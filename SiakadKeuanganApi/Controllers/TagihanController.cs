using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagihanController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TagihanController(AppDbContext context) { _context = context; }

        // GET /api/Tagihan
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await (
                from mhs in _context.Mahasiswas
                join keu in _context.Keuangans on mhs.Id equals keu.MahasiswaId
                select new
                {
                    nim = mhs.Id,
                    nama = mhs.Nama,
                    nilaiUKT = keu.NilaiUKT,
                    statusTagihan = keu.StatusTagihan,
                    tanggalTagihan = keu.TanggalTagihan
                }
            ).ToListAsync();

            return Ok(new { success = true, count = result.Count, data = result });
        }

        // POST /api/Tagihan
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TagihanInput input)
        {
            var keu = await _context.Keuangans
                .FirstOrDefaultAsync(x => x.MahasiswaId == input.MahasiswaId);

            if (keu == null)
                return NotFound(new { success = false, message = "Data keuangan tidak ditemukan" });

            keu.StatusTagihan = input.StatusTagihan;
            keu.TanggalTagihan = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Status tagihan berhasil diperbarui" });
        }

        // GET /api/Tagihan/{nim}
        [HttpGet("{nim}")]
        public async Task<IActionResult> GetByNim(string nim)
        {
            var keu = await _context.Keuangans.FirstOrDefaultAsync(x => x.MahasiswaId == nim);
            var mhs = await _context.Mahasiswas.FirstOrDefaultAsync(x => x.Id == nim);

            if (keu == null || mhs == null)
                return NotFound(new { success = false, message = "Data tidak ditemukan" });

            return Ok(new
            {
                success = true,
                data = new
                {
                    nim = mhs.Id,
                    nama = mhs.Nama,
                    nilaiUKT = keu.NilaiUKT,
                    statusTagihan = keu.StatusTagihan,
                    tanggalTagihan = keu.TanggalTagihan
                }
            });
        }
    }
}