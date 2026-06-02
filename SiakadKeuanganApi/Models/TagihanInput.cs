namespace SiakadKeuanganApi.Models
{
    public class TagihanInput
    {
        public string MahasiswaId { get; set; } = string.Empty;
        public string StatusTagihan { get; set; } = string.Empty; // "Lunas" / "Belum Lunas"
    }
}