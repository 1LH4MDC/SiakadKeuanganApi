namespace SiakadKeuanganApi.Models
{
    public class CombinedMahasiswaKeuanganDto
    {
        public string Id { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string ProgramStudi { get; set; } = string.Empty;
        public List<string> MataKuliah { get; set; } = new();
        public string StatusAkademik { get; set; } = string.Empty;
        public decimal NilaiUKT { get; set; }
        public string StatusTagihan { get; set; } = string.Empty;
        public List<string> RiwayatPembayaran { get; set; } = new();
        public DateTime TanggalTagihan { get; set; }
    }
}