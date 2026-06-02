using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UKTController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UKTController(AppDbContext context) { _context = context; }

        // GET /api/UKT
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
                    programStudi = mhs.ProgramStudi,
                    nilaiUKT = keu.NilaiUKT,
                    statusTagihan = keu.StatusTagihan,
                    tanggalTagihan = keu.TanggalTagihan
                }
            ).ToListAsync();

            return Ok(new { success = true, count = result.Count, data = result });
        }

        // POST /api/UKT
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UKTInput input)
        {
            var existing = await _context.Keuangans
                .FirstOrDefaultAsync(x => x.MahasiswaId == input.MahasiswaId);

            if (existing != null)
            {
                existing.NilaiUKT = input.NilaiUKT;
                existing.TanggalTagihan = DateTime.UtcNow;
            }
            else
            {
                _context.Keuangans.Add(new KeuanganEntity
                {
                    Id = input.MahasiswaId,
                    MahasiswaId = input.MahasiswaId,
                    NilaiUKT = input.NilaiUKT,
                    StatusTagihan = "Belum Lunas",
                    RiwayatPembayaran = "[]",
                    TanggalTagihan = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "UKT berhasil disimpan" });
        }

        // GET /api/UKT/{nim}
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

        // PUT /api/UKT/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UKTInput input)
        {
            var keu = await _context.Keuangans.FirstOrDefaultAsync(x => x.Id == id);
            if (keu == null)
                return NotFound(new { success = false, message = "Data tidak ditemukan" });

            keu.NilaiUKT = input.NilaiUKT;
            keu.TanggalTagihan = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "UKT berhasil diperbarui" });
        }

        // DELETE /api/UKT/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var keu = await _context.Keuangans.FirstOrDefaultAsync(x => x.Id == id);
            if (keu == null)
                return NotFound(new { success = false, message = "Data tidak ditemukan" });

            _context.Keuangans.Remove(keu);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Data UKT berhasil dihapus" });
        }
    }
}