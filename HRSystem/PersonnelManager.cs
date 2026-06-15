using System;
using System.Collections.Generic;
using System.Linq;

namespace HRSystem
{
    public class PersonnelManager
    {
        private readonly List<Employee> _employees = new List<Employee>();

        public IReadOnlyList<Employee> Employees => _employees;

        public void AddEmployee(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));
            if (_employees.Any(e => e.Id == employee.Id))
                throw new InvalidOperationException("Employee with this ID already exists");

            _employees.Add(employee);
        }

        public bool RemoveEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) return false;

            _employees.Remove(employee);
            return true;
        }

        public Employee? FindById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }
    }
}
