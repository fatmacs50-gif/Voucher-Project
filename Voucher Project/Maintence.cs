using System;
namespace Voucher_Project
{
   public  class Maintence: Employee
    {
        public  const decimal  HardShip = 100m;

        public override decimal Calculate()
        {
            return base.Calculate() + CalculateHardShip(); 
        }

        public decimal CalculateHardShip()
        {
            return HardShip;

        }


         public   override string ToString()
        {
            return base.ToString()+
                $"\n HardShip: ${Math.Round(CalculateHardShip(), 2)} " + 
                $"\n Net salary: ${Math.Round(this.Calculate(), 2)}"; 
        }


    }
}
