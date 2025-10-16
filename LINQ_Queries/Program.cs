using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Queries
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int Departmentid { get; set; }
    }

    public class Department
    {
        public int Departmentid { get; set; }
        public string DepartmentName { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Static collections
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Sai", Department = "IT", Salary = 60000, Departmentid = 1 },
                new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary = 50000, Departmentid = 2 },
                new Employee { Id = 3, Name = "Swetha", Department = "IT", Salary = 70000, Departmentid = 1 },
                new Employee { Id = 4, Name = "Ambi", Department = "Finance", Salary = 80000, Departmentid = 3 },
                new Employee { Id = 5, Name = "Nike", Department = "Finance", Salary = 65000, Departmentid = 3 },
                new Employee { Id = 6, Name = "Viyaan", Department = "IT", Salary = 60000, Departmentid = 1 }
            };

            List<Department> departments = new List<Department>
            {
                new Department { Departmentid = 1, DepartmentName = "IT" },
                new Department { Departmentid = 2, DepartmentName = "HR" },
                new Department { Departmentid = 3, DepartmentName = "Finance" }
            };

            // 1. Filtering Data 
            Console.WriteLine("1. Employees with Salary > 60000:");
            var highEarners = employees.Where(e => e.Salary > 60000);
            foreach (var emp in highEarners)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            // 2. Projection 
            Console.WriteLine("2. Employee Names and Salaries:");
            var namesAndSalaries = employees.Select(e => new { e.Name, e.Salary });
            foreach (var emp in namesAndSalaries)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            // 3. Sorting
            // Task A: Sort by Name ascending
            Console.WriteLine("3A. Employees Sorted by Name (Ascending):");
            var sortedByName = employees.OrderBy(e => e.Name);
            foreach (var emp in sortedByName)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            // Task B: Sort by Salary descending
            Console.WriteLine("3B. Employees Sorted by Salary (Descending):");
            var sortedBySalaryDesc = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in sortedBySalaryDesc)
            {
                Console.WriteLine($"{emp.Name} - {emp.Salary}");
            }
            Console.WriteLine();

            // 4. Grouping by Department
            Console.WriteLine("4. Grouped by Department:");
            var groups = employees.GroupBy(e => e.Department);
            foreach (var group in groups)
            {
                Console.WriteLine($"{group.Key} Department:");
                foreach (var emp in group)
                {
                    Console.WriteLine($"- {emp.Name}");
                }
                Console.WriteLine();
            }

            // 5. Joining Collections
            // Task A: Inner join Employees and Departments on Departmentid
            Console.WriteLine("5A. Joined Data (Employee + Department):");
            var joinQuery = from e in employees
                            join d in departments on e.Departmentid equals d.Departmentid
                            select new { EmployeeName = e.Name, DepartmentName = d.DepartmentName };
            foreach (var item in joinQuery)
            {
                Console.WriteLine($"{item.EmployeeName} - {item.DepartmentName}");
            }
            Console.WriteLine();

            // Task B: GroupJoin Departments and Employees
            Console.WriteLine("5B. Departments with their Employees:");
            var groupJoinQuery = from d in departments
                                 join e in employees on d.Departmentid equals e.Departmentid into empGroup
                                 select new { d.DepartmentName, Employees = empGroup };
            foreach (var dept in groupJoinQuery)
            {
                Console.WriteLine($"{dept.DepartmentName} Department:");
                foreach (var emp in dept.Employees)
                {
                    Console.WriteLine($"- {emp.Name}");
                }
                Console.WriteLine();
            }

            // 6. Distinct Employee Names
            Console.WriteLine("6. Distinct Employee Names:");
            var distinctNames = employees.Select(e => e.Name).Distinct();
            Console.WriteLine(string.Join(", ", distinctNames));
            Console.WriteLine();

            // 7. Pagination: Display 2nd page, 2 employees per page
            Console.WriteLine("7. Pagination (Page 2, 2 employees per page):");
            int pageSize = 2;
            int pageNumber = 2;
            var page2 = employees.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            foreach (var emp in page2)
            {
                Console.WriteLine($"Employee {emp.Id} : {emp.Name}");
            }

            Console.ReadLine();
        }
    }
}
