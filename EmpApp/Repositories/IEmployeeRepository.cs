using EmpApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmpApp.Repositories
{
    public interface IEmployeeRepository
    {
        List<Employee> GetAll();
        Employee GetById(int id);
        string AddEmployee(Employee employee);
        string UpdateEmployee(int id,Employee employee);
        string DeleteEmployee(int id);

    }
}
