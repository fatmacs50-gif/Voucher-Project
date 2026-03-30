using System;


namespace Voucher_Project
{
 public  class Programmers: Employee
    {

        public const decimal Commission = 0.03m;

        public bool  TaskCompleted { get; set; } 

        public override decimal Calculate()
        {
            return base.Calculate() + CalculateBonus();
        }
        private decimal CalculateBonus()
        {

            if (TaskCompleted)
            {
                 return Commission * base.Calculate();
            }
            return 0; 
        }
        public override string ToString()
        {

            return base.ToString() +
                  $"TaskCompleted: ${ (TaskCompleted ? " Yes " :" No " )} " +
                 $"\n Bonus: ${Math.Round(CalculateBonus(), 2)} " +
                $"\n Net salary: ${Math.Round(this.Calculate(), 2)}";
        }





    }





}
