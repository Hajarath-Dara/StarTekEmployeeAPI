using Microsoft.EntityFrameworkCore;

namespace StarTekEmployeeAPI.Models
{
    [Keyless]
    public class EmployeeDetailsDto
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeAddress { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string Gender { get; set; }
        public int CountryID { get; set; }
        public string CountryName { get; set; }
        public int StateID { get; set; }
        public string StateName { get; set; }
        public int CityID { get; set; }
        public string CityName { get; set; }
        public bool IsActive { get; set; }
    }
}
