using System.ComponentModel.DataAnnotations;

namespace AirBB.Models
{
    public class Client
    {
        [Key]
        public int ClientID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int SSN { get; set; }
        public DateTime DOB { get; set; } = DateTime.MinValue;
        public string UserType { get; set; } = string.Empty;
    }
}