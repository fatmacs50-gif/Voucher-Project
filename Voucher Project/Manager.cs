 using System;

namespace Voucher_Project
{
   
    public class Manager : Employee
    {

        public decimal AllowanceRate = 0.05m;
        public override decimal Calculate()
        {
            return base.Calculate() + CalculateAllowance();  
        }



        private decimal CalculateAllowance()
        {
            return AllowanceRate * base.Calculate();  
        }
        public override string ToString()
        {

            return base.ToString() +
                $" Allowance: ${Math.Round(CalculateAllowance(), 2)} " + 
                 $"\n Net  Salary:  ${Math.Round(this.Calculate(), 2)}"; 


        }
    }

    }


