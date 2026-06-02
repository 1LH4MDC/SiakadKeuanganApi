using System.Text.Json.Serialization;

namespace SiakadKeuanganApi.Models
{
    public class MahasiswaDto
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("nama")]
        public string Nama { get; set; } = string.Empty;

        [JsonPropertyName("programStudi")]
        public string ProgramStudi { get; set; } = string.Empty;

        [JsonPropertyName("mataKuliah")]
        public List<string> MataKuliah { get; set; } = new();

        [JsonPropertyName("statusAkademik")]
        public string StatusAkademik { get; set; } = string.Empty;

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}