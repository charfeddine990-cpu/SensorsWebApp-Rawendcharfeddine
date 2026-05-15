using static System.Collections.Specialized.BitVector32;

namespace SensorsWebApp_Rawendcharfeddine.Models
{
    public class capteur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Type { get; set; }
        public double ValeurMesuree { get; set; }
        public string Unite { get; set; }
        public int StationId { get; set; }
        public Station? Station { get; set; }
    }
}
