using System;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StarTekEmployeeAPI.Context;
using StarTekEmployeeAPI.IRepository;
using StarTekEmployeeAPI.Models;

namespace StarTekEmployeeAPI.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDbContext _context;


        public EmployeeRepository(EmployeeDbContext context)
        {
            _context = context;
        }
        // Get all Departments
        //public async Task<List<Department>> GetDepartmentsAsync()
        //{
        //    return await _context.Departments.ToListAsync();
        //}

        public async Task<IEnumerable<Department>> GetDepartmentsAsync()
        {
            return await _context.Departments.FromSqlRaw(" EXEC sp_GetDepartments").ToListAsync();
        }

        public async Task<IEnumerable<Country>> GetCountriesAsync()
        {
            return await _context.Countries.FromSqlRaw("EXEC sp_GetCountries").ToListAsync();
        }

        // Get States by CountryID
        public async Task<IEnumerable<State>> GetStatesByCountryAsync(int countryId)
        {
            return await _context.States
                .Where(s => s.CountryID == countryId)
                .ToListAsync();
        }

        // Get Cities by StateID
        public async Task<IEnumerable<City>> GetCitiesByStateAsync(int stateId)
        {
            return await _context.Cities
                .Where(c => c.StateID == stateId)
                .ToListAsync();
        }
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
           
            return await _context.Employees.FromSqlRaw("EXEC dbo.sp_GetAllEmployees").ToListAsync();
        }


        public async Task<int> CreateAsync(Employee employee)
        {
            var pId = new SqlParameter("@EmployeeID", employee.EmployeeID);
            var pName = new SqlParameter("@EmployeeName", employee.EmployeeName ?? (object)DBNull.Value);
            var pAddress = new SqlParameter("@EmployeeAddress", employee.EmployeeAddress ?? (object)DBNull.Value);
            var pDept = new SqlParameter("@DepartmentID", employee.DepartmentID);
            var pGender = new SqlParameter("@Gender", employee.Gender ?? (object)DBNull.Value);
            var pCountry = new SqlParameter("@CountryID", employee.CountryID);
            var pState = new SqlParameter("@StateID", employee.StateID);
            var pCity = new SqlParameter("@CityID", employee.CityID);
            var pIsActive = new SqlParameter("@IsActive", employee.IsActive);

            int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.sp_InsertEmployee @EmployeeID, @EmployeeName, @EmployeeAddress, @DepartmentID, @Gender, @CountryID, @StateID, @CityID, @IsActive",
                pId, pName, pAddress, pDept, pGender, pCountry, pState, pCity, pIsActive);

            return rowsAffected; // usually returns 1
        }

        // Create Employee
        //public async Task<int> CreateAsync(Employee employee)
        //{
        //    var pId = new SqlParameter
        //    {
        //        ParameterName = "@EmployeeID",
        //        SqlDbType = System.Data.SqlDbType.Int,
        //        Direction = System.Data.ParameterDirection.Output
        //    };

        //   // var pId = new SqlParameter("@EmployeeID", employee.EmployeeID);
        //    var pName = new SqlParameter("@EmployeeName", employee.EmployeeName ?? (object)DBNull.Value);
        //    var pAddress = new SqlParameter("@EmployeeAddress", employee.EmployeeAddress ?? (object)DBNull.Value);
        //    var pDept = new SqlParameter("@DepartmentID", employee.DepartmentID);
        //    var pGender = new SqlParameter("@Gender", employee.Gender ?? (object)DBNull.Value);
        //    var pCountry = new SqlParameter("@CountryID", employee.CountryID);
        //    var pState = new SqlParameter("@StateID", employee.StateID);
        //    var pCity = new SqlParameter("@CityID", employee.CityID);
        //    var pIsActive = new SqlParameter("@IsActive", employee.IsActive);

        //    await _context.Database.ExecuteSqlRawAsync(
        //        "EXEC dbo.sp_InsertEmployee @EmployeeName, @EmployeeAddress, @DepartmentID, @Gender, @CountryID, @StateID, @CityID, @IsActive, @EmployeeID OUTPUT",
        //        pName, pAddress, pDept, pGender, pCountry, pState, pCity, pIsActive, pId);

        //    return (int)pId.Value;
        //}


        public async Task UpdateAsync(Employee employee)
        {
            var pId = new SqlParameter("@EmployeeID", employee.EmployeeID);
            var pName = new SqlParameter("@EmployeeName", employee.EmployeeName ?? (object)DBNull.Value);
            var pAddress = new SqlParameter("@EmployeeAddress", employee.EmployeeAddress ?? (object)DBNull.Value);
            var pDept = new SqlParameter("@DepartmentID", employee.DepartmentID );
            var pGender = new SqlParameter("@Gender", employee.Gender ?? (object)DBNull.Value);
            var pCountry = new SqlParameter("@CountryID", employee.CountryID );
            var pState = new SqlParameter("@StateID", employee.StateID );
            var pCity = new SqlParameter("@CityID", employee.CityID );
            var pIsActive = new SqlParameter("@IsActive", employee.IsActive);


            await _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.sp_UpdateEmployee @EmployeeID, @EmployeeName, @EmployeeAddress, @DepartmentID, @Gender, @CountryID, @StateID, @CityID, @IsActive",
            pId, pName, pAddress, pDept, pGender, pCountry, pState, pCity, pIsActive);
        }

        public async Task DeleteAsync(int id)
        {
            var pId = new SqlParameter("@EmployeeID", id);
            await _context.Database.ExecuteSqlRawAsync("EXEC dbo.sp_DeleteEmployee @EmployeeID", pId);
        }
      

        public async Task<EmployeeDetailsDto> GetByIdAsync(int employeeId)
        {
            var param = new SqlParameter("@EmployeeID", employeeId);

            var result = await _context.EmployeeDetailsDto
                .FromSqlRaw("EXEC dbo.sp_GetEmployeeById @EmployeeID", param)
                .AsNoTracking()
                .ToListAsync();

            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<EmpListDto>> GetAllEmpListAsync()
        {
            var result = await _context.EmpListDto
                .FromSqlRaw("EXEC sp_GetEmployees")
                .AsNoTracking()
                .ToListAsync();

            return result;
        }
    }

}

