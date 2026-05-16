using EmpApp.Database;
using EmpApp.Exceptions;
using EmpApp.Models;
using EmpApp.Service.Impl;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace EmpApp.Repositories.Impl
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDb _db;

        public EmployeeRepository(EmployeeDb db)
        {
            _db = db;
        }

        public string AddEmployee(Employee employee)
        {
            _db.Employees.Add(employee);
            return "Employee Added successfully";
        }

        public string DeleteEmployee(int id)
        {
            var employee = _db.Employees.FirstOrDefault(emp => emp.Id == id);

            if (employee == null)
            {
                throw new EmployeeNotFoundException($"Employee with id {id} not found");
            }

            _db.Employees.Remove(employee);
            return $"Employee with id {id} deleted successfully";
        }

        public List<Employee> GetAll()
        {
            return _db.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            var employee = _db.Employees.FirstOrDefault(emp => emp.Id == id);

            if (employee == null)
            {
                throw new EmployeeNotFoundException($"Employee with id {id} not found");
            }

            return employee;
        }

        public string UpdateEmployee(int id, Employee employee)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.Id == id);

            if (emp == null)
            {
                throw new EmployeeNotFoundException($"Employee with id {id} not found");
            }

            emp.Name = employee.Name;
            emp.Gender = employee.Gender;
            emp.Age = employee.Age;
            emp.Salary = employee.Salary;

            return $"Employee with id {id} updated successfully";
        }
    }
}
