using System.ComponentModel.DataAnnotations;

namespace SiakadKeuanganApi.Models
{
    public class KeuanganEntity
    {
        [Key]
        public string Id { get; set; } = string.Empty; // sama dengan MahasiswaId
        public string MahasiswaId { get; set; } = string.Empty;
        public decimal NilaiUKT { get; set; }
        public string StatusTagihan { get; set; } = string.Empty; // "Lunas" / "Belum Lunas"
        public string RiwayatPembayaran { get; set; } = string.Empty; // disimpan sebagai JSON string
        public DateTime TanggalTagihan { get; set; }
    }
}