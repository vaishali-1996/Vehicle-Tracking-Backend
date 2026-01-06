using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace VTS.WebAPI.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? MobileNumber { get; set; }

        [MaxLength(100)]
        public string? Organization { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? Location { get; set; }

        public string? PhotoPath { get; set; }

        // Navigation property
        [JsonIgnore]
        public ICollection<Vehicle>? Vehicles { get; set; }
    }
}
