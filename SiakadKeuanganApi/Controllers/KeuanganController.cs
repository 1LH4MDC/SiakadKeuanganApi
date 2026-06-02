using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KeuanganController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KeuanganController(AppDbContext context)
        {
            _context = context;
        }

        // GET semua data gabungan Mahasiswa + Keuangan
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var joined = await (
                from mhs in _context.Mahasiswas
                join keu in _context.Keuangans on mhs.Id equals keu.MahasiswaId
                select new
                {
                    mhs.Id,
                    mhs.Nama,
                    mhs.ProgramStudi,
                    mhs.MataKuliah,
                    mhs.StatusAkademik,
                    keu.NilaiUKT,
                    keu.StatusTagihan,
                    keu.RiwayatPembayaran,
                    keu.TanggalTagihan
                }
            ).ToListAsync();

            var result = joined.Select(x => new CombinedMahasiswaKeuanganDto
            {
                Id = x.Id,
                Nama = x.Nama,
                ProgramStudi = x.ProgramStudi,
                MataKuliah = JsonSerializer.Deserialize<List<string>>(x.MataKuliah) ?? new(),
                StatusAkademik = x.StatusAkademik,
                NilaiUKT = x.NilaiUKT,
                StatusTagihan = x.StatusTagihan,
                RiwayatPembayaran = JsonSerializer.Deserialize<List<string>>(x.RiwayatPembayaran) ?? new(),
                TanggalTagihan = x.TanggalTagihan
            }).ToList();

            return Ok(new { success = true, count = result.Count, data = result });
        }

        // GET data berdasarkan ID mahasiswa
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var mhs = await _context.Mahasiswas.FirstOrDefaultAsync(x => x.Id == id);
            if (mhs == null)
                return NotFound(new { success = false, message = "Mahasiswa tidak ditemukan" });

            var keu = await _context.Keuangans.FirstOrDefaultAsync(x => x.MahasiswaId == id);
            if (keu == null)
                return NotFound(new { success = false, message = "Data keuangan tidak ditemukan" });

            var result = new CombinedMahasiswaKeuanganDto
            {
                Id = mhs.Id,
                Nama = mhs.Nama,
                ProgramStudi = mhs.ProgramStudi,
                MataKuliah = JsonSerializer.Deserialize<List<string>>(mhs.MataKuliah) ?? new(),
                StatusAkademik = mhs.StatusAkademik,
                NilaiUKT = keu.NilaiUKT,
                StatusTagihan = keu.StatusTagihan,
                RiwayatPembayaran = JsonSerializer.Deserialize<List<string>>(keu.RiwayatPembayaran) ?? new(),
                TanggalTagihan = keu.TanggalTagihan
            };

            return Ok(new { success = true, data = result });
        }
    }
}