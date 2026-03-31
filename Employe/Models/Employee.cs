using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Employee.Models
{
    public abstract class Employee
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public int Phonenumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }



        public abstract void GetInfo();
        

        
    }
}