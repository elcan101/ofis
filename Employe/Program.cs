// See https://aka.ms/new-console-template for more information



using Employee.Models;
using System.Threading.Tasks;


List<Employee.Models.Employee> employees = new List<Employee.Models.Employee>();

employees.Add(new Developer { Firstname = "Dev1", Lastname = "dev", Phonenumber = 56, Address = "hh", Email = "hfd", ProjectCount = 5, Speciality = "Backend"});
employees.Add(new Developer { Firstname = "Dev2", ProjectCount = 3, Speciality = "Frontend" });
employees.Add(new Developer { Firstname = "Dev3", ProjectCount = 4, Speciality = "Fullstack" });


employees.Add(new Manager { Firstname = "Man1", Salary = 1000 });
employees.Add(new Manager { Firstname = "Man2", Salary = 1200 });

employees.Add(new SMMManager { Firstname = "SMM1", WorkHours = 8 });
employees.Add(new SMMManager { Firstname = "SMM2", WorkHours = 9 });
employees.Add(new SMMManager { Firstname = "SMM3", WorkHours = 7 });
employees.Add(new SMMManager { Firstname = "SMM4", WorkHours = 6 });

employees.Add(new Saler { Firstname = "Sal1", Salary = 500, Benefit = 50 });
employees.Add(new Saler { Firstname = "Sal2", Salary = 600, Benefit = 60 });
employees.Add(new Saler { Firstname = "Sal3", Salary = 550, Benefit = 55 });
employees.Add(new Saler { Firstname = "Sal4", Salary = 700, Benefit = 70 });
employees.Add(new Saler { Firstname = "Sal5", Salary = 650, Benefit = 65 });
employees.Add(new Saler { Firstname = "Sal6", Salary = 800, Benefit = 80 });



foreach (var emp in employees)
{
    if (emp is Saler saler)
    {
        saler.Salary *= 1.10m;
    }
}


int smmCount = 0;
foreach (var emp in employees)
{
    if (emp is SMMManager smm)
    {
        smmCount++;
        if (smmCount == 2)
        {
            smm.WorkHours -= 3;
        }
    }
}



foreach (var emp in employees)
{
    if (emp is Developer dev)
    {
        dev.ProjectCount += 2;
    }
}

foreach (var emp in employees)
{
    if (emp is Manager manager)
    {
        manager.Salary *= 1.3m;
    }
}

foreach (var emp in employees)
{
    emp.GetInfo();
}
