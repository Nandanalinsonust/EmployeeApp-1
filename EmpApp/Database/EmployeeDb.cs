using EmpApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmpApp.Database
{
    public class EmployeeDb //obj to be create , but i wont create someone eske, emprepo,.
    {
        public readonly List<Employee> Employees = new List<Employee>
        {
            new Employee{Id=1,Name="Mark",Gender="Male",Age=23,Salary=78000},
            new Employee{Id=2,Name="Sara",Gender="Female",Age=33,Salary=28000},
            new Employee{Id=3,Name="John",Gender="Male",Age=28,Salary=98000},
            new Employee{Id=4,Name="Shilpa",Gender="Female",Age=25,Salary=98000},

        };
    }
}
