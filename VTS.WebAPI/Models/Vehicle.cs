using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace VTS.WebAPI.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleID { get; set; }
        public string VehicleNumber { get; set; } = string.Empty;

        public string? VehicleType { get; set; }
        public string? ChassisNumber { get; set; }
        public string? EngineNumber { get; set; }
        public int? ManufacturingYear { get; set; }
        public decimal? LoadCarryingCapacity { get; set; }
        public string? MakeOfVehicle { get; set; }
        public string? ModelNumber { get; set; }
        public string? BodyType { get; set; }
        public string? OrganisationName { get; set; }
        public string? DeviceID { get; set; }

        [ForeignKey("User")]
        public int UserID { get; set; }

        [JsonIgnore]
        public User? User { get; set; }
    }
}
