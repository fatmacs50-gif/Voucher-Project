using System;

namespace Voucher_Project
{
    public class Employee
    {
        public const int MinmalLoggedHours = 176;

        public const decimal OvertimeRate = 1.25m;

        public int Id { get; set; }
        public string Name { get; set; }

        public decimal LoggedHours { get; set; } // عدد الساعات اللي الموظف سجلها في الشهر

        public decimal Wage { get; set; } // الاجر بالساعة

   
        public virtual decimal Calculate()
        {
            return BasicSalary() + CalculateOverTime(); // الراتب الكلي هو الراتب الاساسي + الساعات الاضافية
        }

        //  هعمل ميثود تحسب الراتب الاساسي 

        private decimal BasicSalary()
        {
            return MinmalLoggedHours * Wage; //  الراتب الاساسي هو عدد الساعات اللي الموظف لازم يسجلها في الشهر مضروبة في الاجر بالساعة
        }


        // هعمل ميثود تحسب  الساعات الاضافية  بتاعت الموظف
        private decimal CalculateOverTime()
        { 
            
            var additionHours = ((LoggedHours - MinmalLoggedHours) > 0 ? LoggedHours - MinmalLoggedHours : 0);

            return (additionHours * Wage * OvertimeRate);

        }


        public override string ToString() //  هعمل override للميثود دي عشان اقدر اعرض بيانات الموظف بشكل مرتب
        { 
            var type =GetType().ToString().Replace("Voucher_Project.", ""); //  هجيب نوع الموظف عشان اعرضه في الtoString

            return $" { type}\n Id: {Id}  \n Name: {Name} \n LoggedHours: {LoggedHours} hrs \n Wage: {Wage} hr \n Salary : $ {Math.Round (BasicSalary(), 2)}\n OverTime : { Math.Round (CalculateOverTime(),2)}\n ";


        }

    }

}
    

