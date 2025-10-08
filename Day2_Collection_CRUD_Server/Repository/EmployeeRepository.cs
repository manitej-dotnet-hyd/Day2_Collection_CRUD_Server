using Day2_Collection_CRUD_Server.Models;

namespace Day2_Collection_CRUD_Server.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private static List<Employee> _employees = new List<Employee>()
        {
            new Employee(){Id=1, Name="mani", Department="IT", Email="mani@email.com", MobileNo="9912127510"},
            new Employee(){Id=2, Name="tej", Department="CSE", Email="tej@email.com", MobileNo="9912927510"},
        };


        public Employee GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _employees;
        }

        public IEnumerable<Employee> GetEmployeesByDept(string dept)
        {
            return _employees.Where(e => e.Department.Equals(dept, System.StringComparison.OrdinalIgnoreCase));
        }

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        public void UpdateEmployee(int id, Employee employee)
        {
            var existing = _employees.FirstOrDefault(e => e.Id == id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.Email = employee.Email;
                existing.MobileNo = employee.MobileNo;
            }
        }

        public void DeleteEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                _employees.Remove(employee);
            }
        }

        public void UpdateEmployeeEmail(int id, string newEmail)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                employee.Email = newEmail;
            }
        }
    }
}
