using System.ComponentModel.DataAnnotations;

namespace StarTekEmployeeAPI.Models
{
    public class State
    {
        //public int SateID { get; set; }
        //public string SateName { get; set; }
        //public int CountryID { get; set; }

        [Key] // ✅ Add this attribute if missing
        public int StateID { get; set; }

        public string StateName { get; set; } = string.Empty;
        public int CountryID { get; set; }
    }
}
