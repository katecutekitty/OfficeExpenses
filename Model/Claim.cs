using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Expenses
{
    public class Claim
    {
        public int Id;
        public int EmpId;
        public int ExpTypeId;
        public decimal Amount;
        public string Status;
        public DateTime FilingDate;

        public Claim(int id, int empId, int expTypeId, decimal amount, string status, DateTime filingDate)
        {
            this.Id = id;
            this.EmpId = empId;
            this.ExpTypeId = expTypeId;
            this.Amount = amount;
            this.Status = status;
            this.FilingDate = filingDate;
        }
    }
}
