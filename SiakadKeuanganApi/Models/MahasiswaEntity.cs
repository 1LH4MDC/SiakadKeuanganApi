using System.ComponentModel.DataAnnotations;

namespace SiakadKeuanganApi.Models
{
    public class MahasiswaEntity
    {
        [Key]
        public string Id { get; set; } = string.Empty;
        public string Nama { get; set; } = string.Empty;
        public string ProgramStudi { get; set; } = string.Empty;
        public string MataKuliah { get; set; } = string.Empty; // disimpan sebagai JSON string
        public string StatusAkademik { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}