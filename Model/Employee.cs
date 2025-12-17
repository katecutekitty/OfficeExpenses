using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Expenses
{
    public class Employee
    {
        public int Id;
        public string Name;
        public int DepId;

        public Employee(int id, string name, int depId)
        {
            this.Id = id;
            this.Name = name;
            this.DepId = depId;
        }
    }
}
