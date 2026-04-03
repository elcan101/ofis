using _02Delegate.Models;
using System.Diagnostics.Tracing;

namespace _02Delegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Actions act = new Actions();

                // 1 → Action
                Action a1 = act.Word;
                a1();


                // 2 → Action<T>
                Action<string> a2 = act.DogumGunu;
                a2("Ali");

                // 3 → Func<T>
                Func<int> f1 = act.MaxTap;
                Console.WriteLine("Max: " + f1());

                // 4 → Predicate<T>
                Predicate<int> p1 = act.VarYoxla;
                Console.WriteLine("Arrayda var? " + p1(45));

                // 5 → Func<T, bool>
                Func<int, bool> f2 = act.Palindromdur;
                Console.WriteLine("Palindrom? " + f2(121));

                // 6 → Func<T, TResult>
                Func<int, int> f3 = act.Kub;
                Console.WriteLine("Kub: " + f3(3));

                // 7 → Func<T1, T2, T3, TResult>
                Func<int, int, int, double> f4 = act.Orta;
                Console.WriteLine("Orta: " + f4(3, 6, 9));
            }
        }

    }
    
    
