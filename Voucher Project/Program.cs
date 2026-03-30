using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Voucher_Project
{
    internal class program
    {
        static void Main(string[] args)
        {

            Manager m = new Manager
            {
                Id = 1,
                Name = "Ahmed",
                LoggedHours = 200,
                Wage = 50
            };

          

            Maintenance mn = new Maintenance()
            {

                Id = 2,
                Name = " fatma ",
                LoggedHours = 180,
                Wage = 40

            };
            

            Sales s = new Sales()
            {
                Id = 3,
                Name = "Ali",
                LoggedHours = 190,
                 Wage = 45,
                 SalesVolume = 10000,
                 Commission = 0.05m

            };
         


            Programmers p  =  new Programmers () 
            {
                Id = 4 ,
                Name = "Anas",
                LoggedHours = 195,
                Wage = 50,
                TaskCompleted = true

            };
           

            Employee[] employees = new Employee[] { m, mn, s, p };

            foreach (Employee employee in employees)
            {

                Console.WriteLine("\n------------------------------");
                Console.WriteLine(employee);

            }
        }
    }

    public class  Maintenance: Employee
    {






        
    }

}
    

