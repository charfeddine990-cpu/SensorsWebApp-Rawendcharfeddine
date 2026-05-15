using System.Text.RegularExpressions;

namespace SensorsWebApp_Rawendcharfeddine.Models
{
    public class Station
    {
        public int Id { get; set; }
        public string NomStation { get; set; }
        public string VilleStation { get; set; }
        public string siteWeb { get; set; }
        public List<capteur> Capteurs { get; set; } = new List<capteur>();
    }
}
