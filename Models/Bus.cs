using System.ComponentModel.DataAnnotations;

namespace AuthenticationSampleApplication.Models
{
    public class Bus
    {
        public int BusId { get; set; }                    
        public string RegistrationNumber { get; set; }    
        public string BusType { get; set; }               
        public int SeatingCapacity { get; set; }    
    }
}

