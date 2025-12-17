using Npgsql;
using System.Collections.Generic;
using System;
using System.Security.Claims;

namespace Office_Expenses
{
    public class DBFacade
    {
        private readonly NpgsqlConnection _connection;

        public DBFacade(string connectionString)
        {
            connectionString = "Host=localhost;Port=5432;Database=OfficeExpenses;Username=postgres;Password=1234";
            _connection = new NpgsqlConnection(connectionString);
            _connection.Open();
            Console.WriteLine("База данных подключена");
        }

        // ------------------- CRUD для Department 

        public int AddDepartment(string name)
        {
            const string sql = "INSERT INTO Department (Name) VALUES (@name) RETURNING DepartmentID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("name", name);
                return (int)cmd.ExecuteScalar();
            }
        }

        public Department GetDepartmentById(int id)
        {
            const string sql = "SELECT * FROM Department WHERE DepartmentID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Department((int)reader["DepartmentID"], (string)reader["Name"]);
                    }
                }
            }
            return null;
        }

        public List<Department> GetAllDepartments()
        {
            const string sql = "SELECT * FROM Department";
            var departments = new List<Department>();
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(new Department((int)reader["DepartmentID"], (string)reader["Name"]));
                    }
                }
            }
            return departments;
        }

        public void UpdateDepartment(int id, string newName)
        {
            const string sql = "UPDATE Department SET Name = @name WHERE DepartmentID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("name", newName);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteDepartment(int id)
        {
            const string sql = "DELETE FROM Department WHERE DepartmentID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------- CRUD для ExpenseType 

        public int AddExpenseType(string name, decimal maxAmount)
        {
            const string sql = "INSERT INTO ExpenseType (Name, MaxAmount) VALUES (@name, @maxAmount) RETURNING ExpenseTypeID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("name", name);
                cmd.Parameters.AddWithValue("maxAmount", maxAmount);
                return (int)cmd.ExecuteScalar();
            }
        }

        public ExpenseType GetExpenseTypeById(int id)
        {
            const string sql = "SELECT * FROM ExpenseType WHERE ExpenseTypeID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ExpenseType((int)reader["ExpenseTypeID"], (string)reader["Name"], (decimal)reader["MaxAmount"]);
                    }
                }
            }
            return null;
        }

        public List<ExpenseType> GetAllExpenseTypes()
        {
            const string sql = "SELECT * FROM ExpenseType";
            var list = new List<ExpenseType>();
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ExpenseType((int)reader["ExpenseTypeID"], (string)reader["Name"], (decimal)reader["MaxAmount"]));
                    }
                }
            }
            return list;
        }

        public void UpdateExpenseType(int id, string name, decimal maxAmount)
        {
            const string sql = "UPDATE ExpenseType SET Name = @name, MaxAmount = @maxAmount WHERE ExpenseTypeID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("name", name);
                cmd.Parameters.AddWithValue("maxAmount", maxAmount);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteExpenseType(int id)
        {
            const string sql = "DELETE FROM ExpenseType WHERE ExpenseTypeID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }
        // ------------------- CRUD для Employee

        public int AddEmployee(string name, int departmentId)
        {
            const string sql = "INSERT INTO Employee (Name, DepartmentID) VALUES (@name, @departmentId) RETURNING EmployeeID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("name", name);
                cmd.Parameters.AddWithValue("departmentId", departmentId);
                return (int)cmd.ExecuteScalar();
            }
        }

        public Employee GetEmployeeById(int employeeId)
        {
            const string sql = "SELECT * FROM Employee WHERE EmployeeID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", employeeId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Employee((int)reader["EmployeeID"], (string)reader["Name"], (int)reader["DepartmentID"]);
                    }
                }
            }
            return null;
        }

        public List<Employee> GetAllEmployees()
        {
            const string sql = "SELECT * FROM Employee";
            var list = new List<Employee>();
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Employee((int)reader["EmployeeID"], (string)reader["Name"], (int)reader["DepartmentID"]));
                    }
                }
            }
            return list;
        }

        public void UpdateEmployee(int employeeId, string name, int departmentId)
        {
            const string sql = "UPDATE Employee SET Name = @name, DepartmentID = @departmentId WHERE EmployeeID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", employeeId);
                cmd.Parameters.AddWithValue("name", name);
                cmd.Parameters.AddWithValue("departmentId", departmentId);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmployee(int employeeId)
        {
            const string sql = "DELETE FROM Employee WHERE EmployeeID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", employeeId);
                cmd.ExecuteNonQuery();
            }
        }

        // ---------------------- CRUD для UserAccount
        public int AddUserAccount(string login, string password, string role, int employeeId)
        {
            const string sql = "INSERT INTO UserAccount (Login, Password, Role, EmployeeID) VALUES (@login, @password, @role, @employeeId) RETURNING UserID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("login", login);
                cmd.Parameters.AddWithValue("password", Auxiliary.HashString(password));
                cmd.Parameters.AddWithValue("role", role);
                cmd.Parameters.AddWithValue("employeeId", employeeId);
                return (int)cmd.ExecuteScalar();
            }
        }

        public UserAccount GetUserAccountById(int id)
        {
            const string sql = "SELECT * FROM UserAccount WHERE UserID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserAccount((int)reader["UserID"], (string)reader["Login"], (string)reader["Password"], (string)reader["Role"], (int)reader["EmployeeID"]);
                    }
                    else
                    {
                        throw new Exception("UserAccount не найден");
                    }
                }
            }
        }

        public bool UpdateUserAccount(int id, string login, string password, string role)
        {
            const string sql = "UPDATE UserAccount SET Login = @login, Password = @password, Role = @role WHERE UserID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("login", login);
                cmd.Parameters.AddWithValue("password", password);
                cmd.Parameters.AddWithValue("role", role);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteUserAccount(int id)
        {
            const string sql = "DELETE FROM UserAccount WHERE UserID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ------------------ CRUD для Budget
        public int AddBudget(int departmentId, int month, int year, decimal allocatedAmount)
        {
            const string sql = @"INSERT INTO Budget (DepartmentID, Month, Year, AllocatedAmount)
                                 VALUES (@deptId, @month, @year, @amount) RETURNING BudgetID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("deptId", departmentId);
                cmd.Parameters.AddWithValue("month", month);
                cmd.Parameters.AddWithValue("year", year);
                cmd.Parameters.AddWithValue("amount", allocatedAmount);
                return (int)cmd.ExecuteScalar();
            }
        }

        public Budget GetBudgetById(int id)
        {
            const string sql = "SELECT * FROM Budget WHERE BudgetID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Budget(
                            (int)reader["BudgetID"],
                            (int)reader["DepartmentID"],
                            (int)reader["Month"],
                            (int)reader["Year"],
                            (decimal)reader["AllocatedAmount"],
                            (decimal)reader["SpentAmount"]);
                    }
                    else
                    {
                        throw new Exception("Budget не найден");
                    }
                }
            }
        }

        public bool UpdateBudget(int id, decimal allocatedAmount, decimal spentAmount)
        {
            const string sql = "UPDATE Budget SET AllocatedAmount = @alloc, SpentAmount = @spent WHERE BudgetID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("alloc", allocatedAmount);
                cmd.Parameters.AddWithValue("spent", spentAmount);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteBudget(int id)
        {
            const string sql = "DELETE FROM Budget WHERE BudgetID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        //-------------------Claim
        public int AddClaim(int employeeId, int expenseTypeId, decimal amount)
        {
            const string sql = @"INSERT INTO Claim (EmployeeID, ExpenseTypeID, Amount, Status, FilingDate)
                         VALUES (@empId, @expId, @amount, 'Pending', CURRENT_TIMESTAMP)
                         RETURNING ClaimID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("empId", employeeId);
                cmd.Parameters.AddWithValue("expId", expenseTypeId);
                cmd.Parameters.AddWithValue("amount", amount);
                return (int)cmd.ExecuteScalar();
            }
        }

        // READ
        public Claim GetClaimById(int claimId)
        {
            const string sql = "SELECT * FROM Claim WHERE ClaimID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", claimId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Claim(
                            (int)reader["ClaimID"],
                            (int)reader["EmployeeID"],
                            (int)reader["ExpenseTypeID"],
                            (decimal)reader["Amount"],
                            (string)reader["Status"],
                            (DateTime)reader["FilingDate"]
                        );
                    }
                }
            }
            return null;
        }

        public bool UpdateClaim(int claimId, decimal newAmount, string newStatus)
        {
            const string sql = @"UPDATE Claim SET Amount = @amount, Status = @status WHERE ClaimID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("amount", newAmount);
                cmd.Parameters.AddWithValue("status", newStatus);
                cmd.Parameters.AddWithValue("id", claimId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteClaim(int claimId)
        {
            const string sql = "DELETE FROM Claim WHERE ClaimID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", claimId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Claim> GetClaimsByEmployee(int employeeId)
        {
            const string sql = @"
        SELECT ClaimID, EmployeeID, ExpenseTypeID, Amount, Status, FilingDate
        FROM Claim
        WHERE EmployeeID = @employeeId
        ORDER BY FilingDate DESC";

            var list = new List<Claim>();
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("employeeId", employeeId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Claim(
                            (int)reader["ClaimID"],
                            (int)reader["EmployeeID"],
                            (int)reader["ExpenseTypeID"],
                            (decimal)reader["Amount"],
                            (string)reader["Status"],
                            (DateTime)reader["FilingDate"]
                        ));
                    }
                }
            }
            return list;
        }

        //----------------------ClaimAttachment
        // CREATE
        public int AddClaimAttachment(int claimId, string filePath)
        {
            const string sql = @"INSERT INTO ClaimAttachment (ClaimID, FilePath)
                         VALUES (@claimId, @filePath)
                         RETURNING AttachmentID";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("claimId", claimId);
                cmd.Parameters.AddWithValue("filePath", filePath);
                return (int)cmd.ExecuteScalar();
            }
        }

        public int AddClaimAttachment(int claimId, string fileName, byte[] fileData)
        {
            const string sql = @"
        INSERT INTO ClaimAttachment (ClaimID, FileName, FileData)
        VALUES (@claimId, @fileName, @fileData)
        RETURNING AttachmentID";

            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("claimId", claimId);
                cmd.Parameters.AddWithValue("fileName", fileName);
                cmd.Parameters.AddWithValue("fileData", fileData);
                return (int)cmd.ExecuteScalar();
            }
        }

        // READ
        public List<(string FileName, byte[] FileData)> GetAttachmentsByClaimId(int claimId)
        {
            const string sql = "SELECT FileName, FileData FROM ClaimAttachment WHERE ClaimID = @claimId";
            var list = new List<(string, byte[])>();

            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("claimId", claimId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string fileName = reader["FileName"] as string;
                        byte[] fileData = reader["FileData"] as byte[];
                        list.Add((fileName, fileData));
                    }
                }
            }
            return list;
        }

        // UPDATE
        public bool UpdateClaimAttachment(int attachmentId, string newFilePath)
        {
            const string sql = @"UPDATE ClaimAttachment SET FilePath = @filePath WHERE AttachmentID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("filePath", newFilePath);
                cmd.Parameters.AddWithValue("id", attachmentId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // DELETE
        public bool DeleteClaimAttachment(int attachmentId)
        {
            const string sql = "DELETE FROM ClaimAttachment WHERE AttachmentID = @id";
            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("id", attachmentId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        /*public List<ClaimAttachment> GetAttachmentsByClaimId(int claimId)
        {
            const string sql = @"SELECT * FROM ClaimAttachment WHERE ClaimID = @claimId";
            var attachments = new List<ClaimAttachment>();

            using (var cmd = new NpgsqlCommand(sql, _connection))
            {
                cmd.Parameters.AddWithValue("claimId", claimId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        attachments.Add(new ClaimAttachment(
                            (int)reader["AttachmentID"],
                            (int)reader["ClaimID"]
                            //(string)reader["FilePath"]
                        ));
                    }
                }
            }

            return attachments;
        }*/


        //отключение от БД
        public void Dispose()
        {
            if (_connection != null)
            {
                _connection.Close();
                _connection.Dispose();
                Console.WriteLine("Соединение с базой данных прекращено");
            }
        }
    }
}