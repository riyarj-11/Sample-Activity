namespace Vessel_Page.Models
{
    public class Vessels
    {
        public int VesselId { get; set; }
        public string Name { get; set; } = "";
        public string IMO { get; set; } = "";
        public string CallSign { get; set; } = "";
        public string MMSI { get; set; } = "";
    }
}