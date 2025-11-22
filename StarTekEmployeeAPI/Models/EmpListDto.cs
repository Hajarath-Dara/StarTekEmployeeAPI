using Microsoft.EntityFrameworkCore;

namespace StarTekEmployeeAPI.Models
{
    [Keyless]
    public class EmpListDto
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeAddress { get; set; }
        public string DepartmentName { get; set; }
        public string CountryName { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }
        public bool IsActive { get; set; }
    }
}
