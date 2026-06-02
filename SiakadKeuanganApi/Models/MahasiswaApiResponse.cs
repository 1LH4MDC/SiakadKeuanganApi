namespace SiakadKeuanganApi.Models
{
    public class MahasiswaApiResponse
    {
        public bool Success { get; set; }
        public int Count { get; set; }
        public List<MahasiswaDto> Data { get; set; } = new();
    }
}