using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqEmployeeDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Anushka", Department = "IT", Salary = 60000, DepartmentId = 1 },
                new Employee { Id = 2, Name = "Shreya", Department = "HR", Salary = 50000, DepartmentId = 2 },
                new Employee { Id = 3, Name = "Tanishka", Department = "IT", Salary = 70000, DepartmentId = 1 },
                new Employee { Id = 4, Name = "Krishna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
                new Employee { Id = 5, Name = "Isha", Department = "Finance", Salary = 65000, DepartmentId = 3 },
                new Employee { Id = 6, Name = "Abhishek", Department = "IT", Salary = 60000, DepartmentId = 1 } 
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            };

            
            Console.WriteLine("1️ Employees with Salary > 60000:");
            var highSalaryEmployees = employees.Where(e => e.Salary > 60000);
            foreach (var emp in highSalaryEmployees)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            Console.WriteLine("2️ Employee Names and Salaries:");
            var nameSalary = employees.Select(e => new { e.Name, e.Salary });
            foreach (var emp in nameSalary)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            
            Console.WriteLine("3️A: Employees Sorted by Name (Ascending):");
            var sortByName = employees.OrderBy(e => e.Name);
            foreach (var emp in sortByName)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

         
            Console.WriteLine("3️B: Employees Sorted by Salary (Descending):");
            var sortBySalaryDesc = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in sortBySalaryDesc)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            
            Console.WriteLine("4️ Employees Grouped by Department:");
            var groupedByDept = employees.GroupBy(e => e.Department);
            foreach (var group in groupedByDept)
            {
                Console.WriteLine($"{group.Key} Department:");
                foreach (var emp in group)
                {
                    Console.WriteLine($" - {emp.Name}");
                }
                Console.WriteLine();
            }


            
            Console.WriteLine("5️A: Inner Join (Employee + Department):");
            var innerJoin = employees.Join(departments,
                                            e => e.DepartmentId,
                                            d => d.DepartmentId,
                                            (e, d) => new { e.Name, d.DepartmentName });
            foreach (var item in innerJoin)
            {
                Console.WriteLine($"{item.Name} - {item.DepartmentName}");
            }
            Console.WriteLine();

         
            Console.WriteLine("5️B: Group Join (Departments with Employees):");
            var groupJoin = departments.GroupJoin(employees,
                                                  d => d.DepartmentId,
                                                  e => e.DepartmentId,
                                                  (d, empGroup) => new
                                                  {
                                                      DepartmentName = d.DepartmentName,
                                                      Employees = empGroup
                                                  });

            foreach (var dept in groupJoin)
            {
                Console.WriteLine($"{dept.DepartmentName} Department:");
                foreach (var emp in dept.Employees)
                {
                    Console.WriteLine($" - {emp.Name}");
                }
                Console.WriteLine();
            }

            
            Console.WriteLine("6️ Distinct Employee Names:");
            var distinctNames = employees.Select(e => e.Name).Distinct();
            Console.WriteLine(string.Join(", ", distinctNames));
            Console.WriteLine();

            
            Console.WriteLine("7️ Pagination (Page 2, 2 employees per page):");
            int pageSize = 2;
            int pageNumber = 2;

            var pagedResult = employees
                              .Skip((pageNumber - 1) * pageSize)
                              .Take(pageSize);

            foreach (var emp in pagedResult)
            {
                Console.WriteLine($"Employee {emp.Id}: {emp.Name}");
            }

            Console.WriteLine("\n All LINQ tasks executed successfully!");
        }
    }
}
