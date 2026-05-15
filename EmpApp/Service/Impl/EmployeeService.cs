using EmpApp.Models;
using EmpApp.Repositories;
using EmpApp.Repositories.Impl;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmpApp.Service.Impl
{
    public class EmployeeService : IEmployeeService
    {
        private IEmployeeRepository _repo=new EmployeeRepository();
        public string AddEmployee(Employee employee)
        {
            return _repo.AddEmployee(employee);
        }

        public string DeleteEmployee(int id)
        {
            return _repo.DeleteEmployee(id);
        }

        public List<Employee> GetAll()
        {
            return _repo.GetAll();
        }

        public Employee GetById(int id)
        {
            return _repo.GetById(id);
        }

        public string UpdateEmployee(int id, Employee employee)
        {
            return _repo.UpdateEmployee(id, employee);
        }
    }
}
