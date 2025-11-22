using StarTekEmployeeAPI.Models;

namespace StarTekEmployeeAPI.IRepository
{
    public interface IEmployeeRepository
    {
        public Task<IEnumerable<Department>> GetDepartmentsAsync();
        public Task<IEnumerable<Country>> GetCountriesAsync();

        //public Task<IEnumerable<State>> GetStatesByCountryAsync();
       public Task<IEnumerable<State>> GetStatesByCountryAsync(int countryId);
        public Task<IEnumerable<City>> GetCitiesByStateAsync(int countryId);
        public Task<EmployeeDetailsDto> GetByIdAsync(int employeeId);
        public Task<IEnumerable<EmpListDto>> GetAllEmpListAsync();

        public Task<IEnumerable<Employee>> GetAllAsync();
        public Task<int> CreateAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
    }
}
