using Day2_Collection_CRUD_Server.Models;

namespace Day2_Collection_CRUD_Server.Repository
{
    public interface IEmployeeRepository
    {

        Employee GetEmployeeById(int id);
        IEnumerable<Employee> GetAllEmployees();
        IEnumerable<Employee> GetEmployeesByDept(string dept);

        void AddEmployee(Employee employee);
        void UpdateEmployee(int id, Employee employee);
        void DeleteEmployee(int id);

        void UpdateEmployeeEmail(int id, string newEmail);


    }
}
