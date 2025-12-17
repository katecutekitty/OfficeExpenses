using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Expenses
{
    public class Budget
    {
        int Id;
        int DepId;
        int Month;
        int Year;
        decimal AllocatedAmount;
        decimal SpentAmount;
        public Budget(int id, int depId, int month, int year, decimal allocatedAmount, decimal spentAmount)
        {
            this.Id = id;
            this.DepId = depId;
            this.Month = month;
            this.Year = year;
            this.AllocatedAmount = allocatedAmount;
            this.SpentAmount = spentAmount;
        }
    }
}
