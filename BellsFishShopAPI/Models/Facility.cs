using System.Text.Json.Serialization;

namespace BellsFishShopAPI.Models
{
    public class Facility
    {
        public int FacilityID { get; set; }
        public string? Name { get; set; }

        [JsonIgnore]
        public ICollection<OutletFacility>? OutletFacility { get; set; }
    }
}
