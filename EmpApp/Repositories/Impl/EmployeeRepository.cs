using EmpApp.Database;
using EmpApp.Exceptions;
using EmpApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmpApp.Repositories.Impl
{
    public class EmployeeRepository : IEmployeeRepository
    {

        public string AddEmployee(Employee employee)
        {
            EmployeeDb._employeeDb.Add(employee);
            return "Employee Added successfully";
        }

        public string DeleteEmployee(int id)
        {
            var employee=EmployeeDb._employeeDb.FirstOrDefault(emp=> emp.Id == id);
            if(employee is null)
            {
                throw new EmployeeNotFoundException($"Employee with id {id} not found");
            }
            EmployeeDb._employeeDb.Remove(employee);
            return $"Employee with id {id} deleted successfully";



        }

        public List<Employee> GetAll()
        {
            return EmployeeDb._employeeDb.ToList();
        }

        public Employee GetById(int id)
        {
            var employee=EmployeeDb._employeeDb.Find(emp=> emp.Id == id);
            if (employee is null)
            {
                throw new EmployeeNotFoundException($"Employee with id {id} not found");
            }
            return employee;
        }

        public string UpdateEmployee(int id, Employee employee)
        {
            var emp = EmployeeDb._employeeDb.Find(emp => emp.Id == id);
            if (emp is null)
            {
                throw new EmployeeNotFoundException($"Employee with id {id} not found");
            }
            emp.Name = employee.Name;
            emp.Gender = employee.Gender;
            emp.Age = employee.Age;
            emp.Salary = employee.Salary;
            return "Employee with id " + id + " updated successfully";
        }
    }
}
