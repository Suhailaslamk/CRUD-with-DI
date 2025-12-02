using Employee_details_w_Di.Models;


namespace Employee_details_w_Di.Service
{
    public class EmployeeService
    {
        private List<Employee> _employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "suhail", Department = "HR" },
            new Employee { Id = 2, Name = "Aslam", Department = "IT" },
        };

        public List<Employee> GetAll()
        {
            return _employees;
        }

        public void Add(Employee emp)
        {
            _employees.Add(emp);
        }

        public bool Update(int id, Employee updated)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return false;

            emp.Name = updated.Name;
            emp.Department = updated.Department;
            return true;
        }

        public bool Delete(int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return false;

            _employees.Remove(emp);
            return true;
        }
    }
}