
using System.Transactions;
using EmpApp.Repositories;
using EmpApp.Database;
using EmpApp.Repositories.Impl;
using EmpApp.Exceptions;
using EmpApp.Models;
using EmpApp.Service;
using EmpApp.Service.Impl;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<EmployeeDb>();//where we use emp_db . when the classws get declared
services.AddScoped<IEmployeeService , EmployeeService>();
services.AddScoped<IEmployeeRepository, EmployeeRepository>();
var provider = services.BuildServiceProvider();
IEmployeeService service = provider.GetRequiredService<IEmployeeService>(); //it will create an instance of employee service and inject the dependency of employee repo to employee service, so that we can use the methods of employee repo in employee service

while (true)
{
    Console.WriteLine("1. Display All Employees");
    Console.WriteLine("2. Get Employee BY Id");
    Console.WriteLine("3. Add Employee");
    Console.WriteLine("4. Update Employee");
    Console.WriteLine("5. Delete Employee");
    Console.WriteLine("6. Exit");
    int choice=Convert.ToInt32(Console.ReadLine());
    switch (choice)
    {
        case 1:
            var employees = service.GetAll();
            foreach(var employee in employees)
            {
                Console.WriteLine(employee);
            }
            Console.WriteLine();
            break;
        case 2:
            try
            {
                Console.Write("Enter Employee Id");
                int id=Convert.ToInt32(Console.ReadLine());
                var employee=service.GetById(id);
                Console.WriteLine(employee);
                Console.WriteLine();
            }
            catch(EmployeeNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
            }
            break;
        case 3:
            Employee emp = new Employee();
            Console.WriteLine("Enter Employee Id");
            emp.Id= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Name");
            emp.Name = Console.ReadLine()!;
            Console.WriteLine("Enter Gender");
            emp.Gender = Console.ReadLine();
            Console.WriteLine("Enter Age");
            emp.Age=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Salary");
            emp.Salary=Convert.ToDecimal(Console.ReadLine());
            var result=service.AddEmployee(emp);
            Console.WriteLine(result);
            Console.WriteLine();
            break;

        case 5:
            try
            {
                Console.Write("Enter Employee Id");
                int id = Convert.ToInt32(Console.ReadLine());
                result = service.DeleteEmployee(id);
                Console.WriteLine(result);
                Console.WriteLine();
            }
            catch(EmployeeNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine();
            }
            break;
            
        case 6:
            return;
    }


 }



