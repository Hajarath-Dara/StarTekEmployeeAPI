using System.ComponentModel.DataAnnotations;

namespace StarTekEmployeeAPI.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; } 


        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; }


        [StringLength(100)]
        public string EmployeeAddress { get; set; }


      
        public int DepartmentID { get; set; }


        
        public string Gender { get; set; }


        
        public int CountryID { get; set; }


       
        public int StateID { get; set; }


        public int CityID { get; set; }


        public bool? IsActive { get; set; }
    }
}

