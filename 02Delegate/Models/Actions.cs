using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02Delegate.Models
{
    class Actions
    {
     
        public void Word()
        {
            Console.WriteLine("Salam, APA103!");
        }

        public void DogumGunu(string name)
        {
            Console.WriteLine($"Happy Birthday, {name}");
        }

        
        public int MaxTap()
        {
            int[] arr = { 2, 3, 10, 14, 32, 14, 45, 32, 45, 67, 88, 12, 10 };
            return arr.Max();
        }

        
        public bool VarYoxla(int eded)
        {
            int[] arr = { 2, 3, 10, 14, 32, 14, 45, 32, 45, 67, 88, 12, 10 };
            return arr.Contains(eded);
        }

        
        public bool Palindromdur(int eded)
        {
            string s = eded.ToString();
            string ters = new string(s.Reverse().ToArray());
            return s == ters;
        }

        
        public int Kub(int eded)
        {
            return eded * eded * eded;
        }

        
        public double Orta(int a, int b, int c)
        {
            return (a + b + c) / 3.0;
        }
    }

}

