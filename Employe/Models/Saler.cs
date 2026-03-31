using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Models
{
    class Saler: Employee
    {
        public decimal Salary { get; set; }
        public decimal Benefit { get; set; }

        public override void GetInfo()
        {
            Console.WriteLine($"Saler: {Firstname}, Salary: {Salary}, Benefit: {Benefit}");
        }
    }
}
