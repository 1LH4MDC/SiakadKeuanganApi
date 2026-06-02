using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using SiakadKeuanganApi.Data;
using SiakadKeuanganApi.Models;

namespace SiakadKeuanganApi.Services
{
    public class SyncService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;

        public SyncService(HttpClient httpClient, AppDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        public async Task SyncDataAsync()
        {
            await SyncMahasiswaData();
            await GenerateKeuanganData();
        }

        // ── Ambil data dari API Mahasiswa eksternal ──
        private async Task SyncMahasiswaData()
        {
            var response = await _httpClient.GetAsync(
                "https://mahasiswa-api-psi.vercel.app/api/mahasiswa"
            );
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<MahasiswaApiResponse>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResponse == null) return;

            foreach (var mhs in apiResponse.Data)
            {
                var mataKuliahJson = JsonSerializer.Serialize(mhs.MataKuliah);
                var existing = await _context.Mahasiswas
                    .FirstOrDefaultAsync(x => x.Id == mhs.Id);

                if (existing == null)
                {
                    _context.Mahasiswas.Add(new MahasiswaEntity
                    {
                        Id = mhs.Id,
                        Nama = mhs.Nama,
                        ProgramStudi = mhs.ProgramStudi,
                        MataKuliah = mataKuliahJson,
                        StatusAkademik = mhs.StatusAkademik,
                        CreatedAt = mhs.CreatedAt
                    });
                }
                else
                {
                    existing.Nama = mhs.Nama;
                    existing.ProgramStudi = mhs.ProgramStudi;
                    existing.MataKuliah = mataKuliahJson;
                    existing.StatusAkademik = mhs.StatusAkademik;
                    existing.CreatedAt = mhs.CreatedAt;
                }
            }

            await _context.SaveChangesAsync();
        }

        // ── Generate data Keuangan untuk setiap Mahasiswa ──
        private async Task GenerateKeuanganData()
        {
            var mahasiswas = await _context.Mahasiswas.ToListAsync();
            var random = new Random();
            var statusOptions = new[] { "Lunas", "Belum Lunas" };

            foreach (var mhs in mahasiswas)
            {
                var existing = await _context.Keuangans
                    .FirstOrDefaultAsync(x => x.MahasiswaId == mhs.Id);

                if (existing == null)
                {
                    decimal nilaiUKT = GetUKTByProgramStudi(mhs.ProgramStudi);
                    string status = statusOptions[random.Next(statusOptions.Length)];
                    var riwayat = GenerateRiwayat(status, nilaiUKT);

                    _context.Keuangans.Add(new KeuanganEntity
                    {
                        Id = mhs.Id,
                        MahasiswaId = mhs.Id,
                        NilaiUKT = nilaiUKT,
                        StatusTagihan = status,
                        RiwayatPembayaran = JsonSerializer.Serialize(riwayat),
                        TanggalTagihan = DateTime.UtcNow
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        // ── UKT berdasarkan Program Studi ──
        private decimal GetUKTByProgramStudi(string programStudi)
        {
            var ps = programStudi.ToLower();
            if (ps.Contains("teknik informatika")) return 5500000;
            if (ps.Contains("teknologi informasi")) return 5000000;
            if (ps.Contains("sistem informasi")) return 4500000;
            return 4000000; // default
        }

        // ── Generate Riwayat Pembayaran ──
        private List<string> GenerateRiwayat(string status, decimal ukt)
        {
            var riwayat = new List<string>
            {
                $"Semester 1 - Rp {ukt:N0} - Lunas ({DateTime.UtcNow.AddMonths(-6):dd/MM/yyyy})"
            };

            if (status == "Lunas")
                riwayat.Add($"Semester 2 - Rp {ukt:N0} - Lunas ({DateTime.UtcNow:dd/MM/yyyy})");
            else
                riwayat.Add($"Semester 2 - Rp {ukt:N0} - Belum Lunas");

            return riwayat;
        }
    }
}