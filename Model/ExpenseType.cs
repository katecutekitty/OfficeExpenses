using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Expenses
{
    public class ExpenseType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal MaxAmount { get; set; }

        public ExpenseType(int id, string name, decimal maxAmount)
        {
            this.Id = id;
            this.Name = name;
            this.MaxAmount = maxAmount;
        }
    }
}
