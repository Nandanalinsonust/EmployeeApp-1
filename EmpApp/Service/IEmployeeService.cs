using EmpApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmpApp.Service
{
    public interface IEmployeeService
    {
        List<Employee> GetAll();
        Employee GetById(int id);
        string AddEmployee(Employee employee);
        string UpdateEmployee(int id, Employee employee);
        string DeleteEmployee(int id);
    }
}
