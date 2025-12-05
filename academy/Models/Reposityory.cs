using Microsoft.AspNetCore.Routing.Matching;

namespace academy.Models
{
    public class Reposityory
    {
        private static List<Cancidate> applications = new();
        public static IEnumerable<Cancidate> Applications => applications;

        public static void Add(Cancidate cantidate)
        {
            applications.Add(cantidate);
        }
    }

    
}