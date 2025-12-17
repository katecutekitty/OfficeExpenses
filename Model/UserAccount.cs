using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Expenses
{
    public class UserAccount
    {
        public int EmployeeId { get; set; }
        public string Password { get; set; }
        public int Id { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }

        public UserAccount(int id, string login, string password, string role, int employeeId)
        {
            this.Id = id;
            this.Login = login;
            this.Password = password;
            this.EmployeeId = employeeId;
            this.Role = role;
        }
    }
}
