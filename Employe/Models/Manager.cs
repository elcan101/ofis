using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Models
{
    class Manager:Employee
    {
        public decimal Salary { get; set; }

       

        public override void GetInfo()
        {
            Console.WriteLine($"Manager: {Firstname}, Salary: {Salary}");
        }
    }
    
}
