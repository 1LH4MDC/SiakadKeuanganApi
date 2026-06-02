namespace SiakadKeuanganApi.Models
{
    public class PembayaranInput
    {
        public string MahasiswaId { get; set; } = string.Empty;
        public decimal JumlahBayar { get; set; }
        public string Keterangan { get; set; } = string.Empty;
    }
}