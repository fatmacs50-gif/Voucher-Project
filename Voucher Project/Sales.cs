using System;
using System.Runtime.CompilerServices;



namespace Voucher_Project
{
 public  class Sales : Employee
    {
        public const decimal Bonus = 500m;

        public decimal SalesVolume { get; set; } // حجم المبيعات
        public decimal Commission { get; set; } // نسبة العمولة
        public override decimal Calculate()
        {
            return base.Calculate() + CalculateBonus();
        }
        private  decimal  CalculateBonus()
        {
             return SalesVolume * Commission;
        }
         public override string ToString()
        {

            return base.ToString() +
                  $"Commission : ${Math.Round(Commission, 2)} " +
                 $"\n Bonus: ${Math.Round(CalculateBonus(), 2)} " +
                $"\n Net salary: ${Math.Round(this.Calculate(), 2)}";
        }






    }
}
