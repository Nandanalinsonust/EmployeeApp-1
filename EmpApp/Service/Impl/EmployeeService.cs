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
        //private IEmployeeRepository _repo = new EmployeeRepository();
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo) //iemployee service repo is called , it directs to interface and it will know (parameter in prgm.cs) where to direct .and it creats an employeeservice instance
        {
            _repo = repo;
        }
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
