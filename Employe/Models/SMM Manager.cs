using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Models
{
    class SMMManager: Employee
    {
        public int  WorkHours { get; set;}

        public override void GetInfo()
        {
            Console.WriteLine($"SMM: {Firstname}, WorkHours: {WorkHours}");
        }
    }
}
