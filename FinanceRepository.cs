using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Expensoo
{
    public class UserRecord
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UserSummaryRecord
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public int TransactionCount { get; set; }
    }

    public class IncomeRecord
    {
        public int IncomeId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Source { get; set; }
        public DateTime IncomeDate { get; set; }
        public string PaymentMethod { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ExpenseRecord
    {
        public int ExpenseId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string PaymentMethod { get; set; }
        public string MerchantName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryRecord
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryType { get; set; }
    }

    public class TransactionRecord
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Type { get; set; } // "Income" or "Expense"
        public decimal Amount { get; set; }
        public string CategoryOrSource { get; set; }
        public DateTime Date { get; set; }
        public string PaymentMethod { get; set; }
        public string Description { get; set; }
    }

    public class NamedTotal
    {
        public string Name { get; set; }
        public decimal Total { get; set; }
    }

    public class FinanceSnapshot
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal MonthlyExpenses { get; set; }
        public decimal YearlyExpenses { get; set; }
        public decimal Balance { get { return TotalIncome - TotalExpenses; } }
        public decimal Savings { get { return Balance > 0 ? Balance : 0; } }
        public bool Overspent { get { return TotalExpenses > TotalIncome; } }
    }

    public class SystemSnapshot
    {
        public int TotalUsers { get; set; }
        public decimal TotalSystemIncome { get; set; }
        public decimal TotalSystemExpense { get; set; }
        public decimal NetSystemBalance { get { return TotalSystemIncome - TotalSystemExpense; } }
        public int TotalTransactions { get; set; }
    }

    public static class FinanceRepository
    {
        #region User Operations

        public static int Register(string fullName, string email, string passwordHash, string role = "User")
        {
            const string sql = @"INSERT INTO users (full_name, email, password_hash, role, created_at)
                                 VALUES (@name, @email, @hash, @role, GETDATE());
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = fullName;
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 150).Value = email;
                cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = passwordHash;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(role) ? "User" : role;
                conn.Open();
                int newId = Convert.ToInt32(cmd.ExecuteScalar());

                // Keep User_Master table synchronized if present
                try
                {
                    using (var cmdSync = new SqlCommand(@"IF OBJECT_ID('User_Master', 'U') IS NOT NULL
                        BEGIN
                            IF NOT EXISTS (SELECT 1 FROM User_Master WHERE UserEmail = @email)
                            BEGIN
                                INSERT INTO User_Master (UserName, FullName, UserEmail, UserPassword, UserRole, CreatedDate)
                                VALUES (@name, @name, @email, @hash, @role, GETDATE())
                            END
                        END", conn))
                    {
                        cmdSync.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = fullName;
                        cmdSync.Parameters.Add("@email", SqlDbType.NVarChar, 150).Value = email;
                        cmdSync.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = passwordHash;
                        cmdSync.Parameters.Add("@role", SqlDbType.NVarChar, 50).Value = string.IsNullOrEmpty(role) ? "Customer" : (role == "Admin" ? "Admin" : "Customer");
                        cmdSync.ExecuteNonQuery();
                    }
                }
                catch { }

                return newId;
            }
        }

        public static bool EmailExists(string email, int exceptUserId)
        {
            const string sql = "SELECT COUNT(*) FROM users WHERE email = @email AND user_id <> @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 150).Value = email;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = exceptUserId;
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public static UserRecord GetUserByEmail(string email)
        {
            const string sql = @"SELECT TOP 1 user_id, full_name, email, password_hash, role, created_at
                                 FROM users WHERE email = @email";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 150).Value = email;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    return ReadUser(reader);
                }
            }
        }

        public static UserRecord GetUser(int userId)
        {
            const string sql = @"SELECT TOP 1 user_id, full_name, email, password_hash, role, created_at
                                 FROM users WHERE user_id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    return ReadUser(reader);
                }
            }
        }

        public static void UpdateProfile(int userId, string fullName, string email)
        {
            const string sql = "UPDATE users SET full_name = @name, email = @email WHERE user_id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = fullName;
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 150).Value = email;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdatePassword(int userId, string passwordHash)
        {
            const string sql = "UPDATE users SET password_hash = @hash WHERE user_id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = passwordHash;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        #endregion

        #region Category Operations

        public static List<string> GetCategories(string categoryType)
        {
            const string sql = @"SELECT category_name FROM categories
                                 WHERE category_type = @type ORDER BY category_name";
            var list = new List<string>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = categoryType;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(reader["category_name"].ToString());
                }
            }
            return list;
        }

        public static List<CategoryRecord> ListCategories()
        {
            const string sql = "SELECT category_id, category_name, category_type FROM categories ORDER BY category_type, category_name";
            var list = new List<CategoryRecord>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new CategoryRecord
                        {
                            CategoryId = Convert.ToInt32(reader["category_id"]),
                            CategoryName = reader["category_name"].ToString(),
                            CategoryType = reader["category_type"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public static bool AddCategory(string categoryName, string categoryType)
        {
            const string checkSql = "SELECT COUNT(*) FROM categories WHERE category_name = @name AND category_type = @type";
            const string insertSql = "INSERT INTO categories (category_name, category_type) VALUES (@name, @type)";
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmdCheck = new SqlCommand(checkSql, conn))
                {
                    cmdCheck.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = categoryName.Trim();
                    cmdCheck.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = categoryType.Trim();
                    if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                        return false;
                }
                using (var cmdInsert = new SqlCommand(insertSql, conn))
                {
                    cmdInsert.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = categoryName.Trim();
                    cmdInsert.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = categoryType.Trim();
                    cmdInsert.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public static void DeleteCategory(int categoryId)
        {
            const string sql = "DELETE FROM categories WHERE category_id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = categoryId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        #endregion

        #region Income Operations

        public static int SaveIncome(int userId, int? incomeId, decimal amount, string source, DateTime date, string payment, string description)
        {
            if (incomeId.HasValue && incomeId.Value > 0)
            {
                const string update = @"UPDATE income
                                         SET amount=@amt, income_source=@src, income_date=@dt,
                                             payment_method=@pay, description=@descr
                                         WHERE income_id=@id AND (user_id=@uid OR @uid=0)";
                using (var conn = DBConnection.GetConnection())
                using (var cmd = new SqlCommand(update, conn))
                {
                    BindIncome(cmd, userId, amount, source, date, payment, description);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = incomeId.Value;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                return incomeId.Value;
            }

            const string insert = @"INSERT INTO income (user_id, amount, income_source, income_date, payment_method, description, created_at)
                                    VALUES (@uid, @amt, @src, @dt, @pay, @descr, GETDATE());
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(insert, conn))
            {
                BindIncome(cmd, userId, amount, source, date, payment, description);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void DeleteIncome(int userId, int incomeId)
        {
            // If userId == 0, admin can delete any record
            string sql = userId == 0 
                ? "DELETE FROM income WHERE income_id=@id" 
                : "DELETE FROM income WHERE income_id=@id AND user_id=@uid";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = incomeId;
                if (userId != 0)
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static IncomeRecord GetIncome(int userId, int incomeId)
        {
            string sql = userId == 0
                ? "SELECT TOP 1 income_id, user_id, amount, income_source, income_date, payment_method, description, created_at FROM income WHERE income_id=@id"
                : "SELECT TOP 1 income_id, user_id, amount, income_source, income_date, payment_method, description, created_at FROM income WHERE income_id=@id AND user_id=@uid";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = incomeId;
                if (userId != 0)
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    return ReadIncome(reader);
                }
            }
        }

        public static List<IncomeRecord> ListIncome(int userId, int? limit)
        {
            string sql = limit.HasValue && limit.Value > 0
                ? "SELECT TOP (" + limit.Value + ") income_id, user_id, amount, income_source, income_date, payment_method, description, created_at FROM income WHERE user_id=@uid ORDER BY income_date DESC, income_id DESC"
                : "SELECT income_id, user_id, amount, income_source, income_date, payment_method, description, created_at FROM income WHERE user_id=@uid ORDER BY income_date DESC, income_id DESC";

            var list = new List<IncomeRecord>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadIncome(reader));
                }
            }
            return list;
        }

        #endregion

        #region Expense Operations

        public static int SaveExpense(int userId, int? expenseId, decimal amount, string category, DateTime date, string payment, string merchant, string description)
        {
            if (expenseId.HasValue && expenseId.Value > 0)
            {
                const string update = @"UPDATE expenses
                                         SET amount=@amt, category=@cat, expense_date=@dt, payment_method=@pay,
                                             merchant_name=@merchant, description=@descr
                                         WHERE expense_id=@id AND (user_id=@uid OR @uid=0)";
                using (var conn = DBConnection.GetConnection())
                using (var cmd = new SqlCommand(update, conn))
                {
                    BindExpense(cmd, userId, amount, category, date, payment, merchant, description);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = expenseId.Value;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                return expenseId.Value;
            }

            const string insert = @"INSERT INTO expenses
                                    (user_id, amount, category, expense_date, payment_method, merchant_name, description, created_at)
                                    VALUES (@uid, @amt, @cat, @dt, @pay, @merchant, @descr, GETDATE());
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(insert, conn))
            {
                BindExpense(cmd, userId, amount, category, date, payment, merchant, description);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void DeleteExpense(int userId, int expenseId)
        {
            string sql = userId == 0 
                ? "DELETE FROM expenses WHERE expense_id=@id" 
                : "DELETE FROM expenses WHERE expense_id=@id AND user_id=@uid";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = expenseId;
                if (userId != 0)
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static ExpenseRecord GetExpense(int userId, int expenseId)
        {
            string sql = userId == 0
                ? "SELECT TOP 1 expense_id, user_id, amount, category, expense_date, payment_method, merchant_name, description, created_at FROM expenses WHERE expense_id=@id"
                : "SELECT TOP 1 expense_id, user_id, amount, category, expense_date, payment_method, merchant_name, description, created_at FROM expenses WHERE expense_id=@id AND user_id=@uid";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = expenseId;
                if (userId != 0)
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    return ReadExpense(reader);
                }
            }
        }

        public static List<ExpenseRecord> ListExpenses(int userId, string search, string category, string payment, DateTime? from, DateTime? to, int? limit)
        {
            string topClause = limit.HasValue && limit.Value > 0 ? "TOP (" + limit.Value + ") " : "";
            string sql = "SELECT " + topClause + @"expense_id, user_id, amount, category, expense_date, payment_method, merchant_name, description, created_at
                          FROM expenses WHERE (user_id=@uid OR @uid=0)";

            if (!string.IsNullOrWhiteSpace(search))
                sql += " AND (category LIKE @q OR merchant_name LIKE @q OR description LIKE @q OR payment_method LIKE @q)";
            if (!string.IsNullOrWhiteSpace(category))
                sql += " AND category=@cat";
            if (!string.IsNullOrWhiteSpace(payment))
                sql += " AND payment_method=@pay";
            if (from.HasValue)
                sql += " AND expense_date>=@from";
            if (to.HasValue)
                sql += " AND expense_date<=@to";
            sql += " ORDER BY expense_date DESC, expense_id DESC";

            var list = new List<ExpenseRecord>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 100).Value = "%" + search.Trim() + "%";
                if (!string.IsNullOrWhiteSpace(category))
                    cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 80).Value = category;
                if (!string.IsNullOrWhiteSpace(payment))
                    cmd.Parameters.Add("@pay", SqlDbType.NVarChar, 50).Value = payment;
                if (from.HasValue)
                    cmd.Parameters.Add("@from", SqlDbType.Date).Value = from.Value.Date;
                if (to.HasValue)
                    cmd.Parameters.Add("@to", SqlDbType.Date).Value = to.Value.Date;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(ReadExpense(reader));
                }
            }
            return list;
        }

        #endregion

        #region Snapshot & Analytics

        public static FinanceSnapshot GetSnapshot(int userId, int year, int month)
        {
            var snap = new FinanceSnapshot();
            snap.TotalIncome = Scalar(userId, "SELECT ISNULL(SUM(amount), 0) FROM income WHERE user_id=@uid");
            snap.TotalExpenses = Scalar(userId, "SELECT ISNULL(SUM(amount), 0) FROM expenses WHERE user_id=@uid");
            snap.MonthlyExpenses = ScalarPeriod(userId, "SELECT ISNULL(SUM(amount), 0) FROM expenses WHERE user_id=@uid AND YEAR(expense_date)=@y AND MONTH(expense_date)=@m", year, month);
            snap.YearlyExpenses = ScalarYear(userId, "SELECT ISNULL(SUM(amount), 0) FROM expenses WHERE user_id=@uid AND YEAR(expense_date)=@y", year);
            return snap;
        }

        public static decimal SumIncome(int userId, int? year, int? month)
        {
            return SumTable("income", "income_date", userId, year, month);
        }

        public static decimal SumExpenses(int userId, int? year, int? month)
        {
            return SumTable("expenses", "expense_date", userId, year, month);
        }

        public static List<NamedTotal> ExpenseByCategory(int userId, int? year, int? month)
        {
            string sql = "SELECT category AS name, ISNULL(SUM(amount), 0) AS total FROM expenses WHERE (user_id=@uid OR @uid=0)";
            if (year.HasValue)
                sql += " AND YEAR(expense_date)=@y";
            if (month.HasValue)
                sql += " AND MONTH(expense_date)=@m";
            sql += " GROUP BY category ORDER BY total DESC";
            return Named(sql, userId, year, month);
        }

        public static List<NamedTotal> DailyExpenses(int userId, int year, int month)
        {
            const string sql = @"SELECT CONVERT(VARCHAR(2), DAY(expense_date)) + ' ' + LEFT(DATENAME(MONTH, expense_date), 3) AS name, 
                                        ISNULL(SUM(amount), 0) AS total
                                 FROM expenses
                                 WHERE (user_id=@uid OR @uid=0) AND YEAR(expense_date)=@y AND MONTH(expense_date)=@m
                                 GROUP BY expense_date, DAY(expense_date), DATENAME(MONTH, expense_date)
                                 ORDER BY expense_date";
            return Named(sql, userId, year, month);
        }

        public static decimal[] MonthlySeries(int userId, int year, string table, string dateColumn)
        {
            if (table != "income" && table != "expenses")
                throw new ArgumentException("table");
            if (dateColumn != "income_date" && dateColumn != "expense_date")
                throw new ArgumentException("dateColumn");

            string userFilter = userId == 0 ? "1=1" : "user_id=@uid";
            string sql = "SELECT MONTH(" + dateColumn + ") AS m, ISNULL(SUM(amount), 0) AS total FROM " + table +
                         " WHERE " + userFilter + " AND YEAR(" + dateColumn + ")=@y GROUP BY MONTH(" + dateColumn + ")";
            var values = new decimal[12];
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (userId != 0)
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@y", SqlDbType.Int).Value = year;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int m = Convert.ToInt32(reader["m"]);
                        if (m >= 1 && m <= 12)
                            values[m - 1] = Convert.ToDecimal(reader["total"]);
                    }
                }
            }
            return values;
        }

        public static ExpenseRecord HighestExpense(int userId, int year, int? month)
        {
            string sql = @"SELECT TOP 1 expense_id, user_id, amount, category, expense_date, payment_method, merchant_name, description, created_at
                           FROM expenses WHERE (user_id=@uid OR @uid=0) AND YEAR(expense_date)=@y";
            if (month.HasValue)
                sql += " AND MONTH(expense_date)=@m";
            sql += " ORDER BY amount DESC, expense_id DESC";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@y", SqlDbType.Int).Value = year;
                if (month.HasValue)
                    cmd.Parameters.Add("@m", SqlDbType.Int).Value = month.Value;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    return ReadExpense(reader);
                }
            }
        }

        public static int HighestSpendingMonth(int userId, int year)
        {
            const string sql = @"SELECT TOP 1 MONTH(expense_date) AS m
                                 FROM expenses WHERE (user_id=@uid OR @uid=0) AND YEAR(expense_date)=@y
                                 GROUP BY MONTH(expense_date)
                                 ORDER BY SUM(amount) DESC";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@y", SqlDbType.Int).Value = year;
                conn.Open();
                object value = cmd.ExecuteScalar();
                if (value == null || value == DBNull.Value)
                    return 0;
                return Convert.ToInt32(value);
            }
        }

        #endregion

        #region Admin Operations

        public static SystemSnapshot AdminGetSystemSnapshot()
        {
            var snap = new SystemSnapshot();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM users", conn))
                {
                    snap.TotalUsers = Convert.ToInt32(cmd.ExecuteScalar());
                }
                using (var cmd = new SqlCommand("SELECT ISNULL(SUM(amount), 0) FROM income", conn))
                {
                    snap.TotalSystemIncome = Convert.ToDecimal(cmd.ExecuteScalar());
                }
                using (var cmd = new SqlCommand("SELECT ISNULL(SUM(amount), 0) FROM expenses", conn))
                {
                    snap.TotalSystemExpense = Convert.ToDecimal(cmd.ExecuteScalar());
                }
                using (var cmd = new SqlCommand("SELECT (SELECT COUNT(*) FROM income) + (SELECT COUNT(*) FROM expenses)", conn))
                {
                    snap.TotalTransactions = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return snap;
        }

        public static List<UserSummaryRecord> AdminListUsers(string search = null)
        {
            string sql = @"SELECT u.user_id, u.full_name, u.email, u.role, u.created_at,
                                  ISNULL((SELECT SUM(amount) FROM income WHERE user_id = u.user_id), 0) AS total_income,
                                  ISNULL((SELECT SUM(amount) FROM expenses WHERE user_id = u.user_id), 0) AS total_expense,
                                  ((SELECT COUNT(*) FROM income WHERE user_id = u.user_id) + (SELECT COUNT(*) FROM expenses WHERE user_id = u.user_id)) AS tx_count
                           FROM users u";
            if (!string.IsNullOrWhiteSpace(search))
                sql += " WHERE u.full_name LIKE @q OR u.email LIKE @q OR u.role LIKE @q";
            sql += " ORDER BY u.user_id DESC";

            var list = new List<UserSummaryRecord>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 100).Value = "%" + search.Trim() + "%";
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new UserSummaryRecord
                        {
                            UserId = Convert.ToInt32(reader["user_id"]),
                            FullName = reader["full_name"].ToString(),
                            Email = reader["email"].ToString(),
                            Role = reader["role"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["created_at"]),
                            TotalIncome = Convert.ToDecimal(reader["total_income"]),
                            TotalExpense = Convert.ToDecimal(reader["total_expense"]),
                            TransactionCount = Convert.ToInt32(reader["tx_count"])
                        });
                    }
                }
            }
            return list;
        }

        public static void AdminUpdateUserRole(int userId, string role)
        {
            const string sql = "UPDATE users SET role = @role WHERE user_id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 50).Value = role;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void AdminDeleteUser(int userId)
        {
            const string sql = "DELETE FROM users WHERE user_id = @id";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static List<TransactionRecord> AdminListAllTransactions(string search, string type, DateTime? from, DateTime? to, int? limit)
        {
            string topClause = limit.HasValue && limit.Value > 0 ? "TOP (" + limit.Value + ") " : "";
            
            // Build UNION query for both income and expenses
            string sql = "SELECT " + topClause + @"
                            t.TransactionId, t.UserId, t.UserName, t.Type, t.Amount, t.CategoryOrSource, t.Date, t.PaymentMethod, t.Description
                          FROM (
                              SELECT i.income_id AS TransactionId, i.user_id AS UserId, u.full_name AS UserName, 
                                     'Income' AS Type, i.amount AS Amount, i.income_source AS CategoryOrSource, 
                                     i.income_date AS Date, i.payment_method AS PaymentMethod, i.description AS Description
                              FROM income i
                              INNER JOIN users u ON i.user_id = u.user_id
                              UNION ALL
                              SELECT e.expense_id AS TransactionId, e.user_id AS UserId, u.full_name AS UserName, 
                                     'Expense' AS Type, e.amount AS Amount, e.category AS CategoryOrSource, 
                                     e.expense_date AS Date, e.payment_method AS PaymentMethod, e.description AS Description
                              FROM expenses e
                              INNER JOIN users u ON e.user_id = u.user_id
                          ) t
                          WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(type) && type != "All")
                sql += " AND t.Type = @type";
            if (!string.IsNullOrWhiteSpace(search))
                sql += " AND (t.UserName LIKE @q OR t.CategoryOrSource LIKE @q OR t.Description LIKE @q OR t.PaymentMethod LIKE @q)";
            if (from.HasValue)
                sql += " AND t.Date >= @from";
            if (to.HasValue)
                sql += " AND t.Date <= @to";

            sql += " ORDER BY t.Date DESC, t.TransactionId DESC";

            var list = new List<TransactionRecord>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(type) && type != "All")
                    cmd.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = type;
                if (!string.IsNullOrWhiteSpace(search))
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 100).Value = "%" + search.Trim() + "%";
                if (from.HasValue)
                    cmd.Parameters.Add("@from", SqlDbType.Date).Value = from.Value.Date;
                if (to.HasValue)
                    cmd.Parameters.Add("@to", SqlDbType.Date).Value = to.Value.Date;

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TransactionRecord
                        {
                            TransactionId = Convert.ToInt32(reader["TransactionId"]),
                            UserId = Convert.ToInt32(reader["UserId"]),
                            UserName = reader["UserName"].ToString(),
                            Type = reader["Type"].ToString(),
                            Amount = Convert.ToDecimal(reader["Amount"]),
                            CategoryOrSource = reader["CategoryOrSource"].ToString(),
                            Date = Convert.ToDateTime(reader["Date"]),
                            PaymentMethod = reader["PaymentMethod"].ToString(),
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : ""
                        });
                    }
                }
            }
            return list;
        }

        #endregion

        #region Private Helpers

        private static decimal SumTable(string table, string dateColumn, int userId, int? year, int? month)
        {
            string userFilter = userId == 0 ? "1=1" : "user_id=@uid";
            string sql = "SELECT ISNULL(SUM(amount), 0) FROM " + table + " WHERE " + userFilter;
            if (year.HasValue)
                sql += " AND YEAR(" + dateColumn + ")=@y";
            if (month.HasValue)
                sql += " AND MONTH(" + dateColumn + ")=@m";
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (userId != 0)
                    cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                if (year.HasValue)
                    cmd.Parameters.Add("@y", SqlDbType.Int).Value = year.Value;
                if (month.HasValue)
                    cmd.Parameters.Add("@m", SqlDbType.Int).Value = month.Value;
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private static List<NamedTotal> Named(string sql, int userId, int? year, int? month)
        {
            var list = new List<NamedTotal>();
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                if (year.HasValue)
                    cmd.Parameters.Add("@y", SqlDbType.Int).Value = year.Value;
                if (month.HasValue)
                    cmd.Parameters.Add("@m", SqlDbType.Int).Value = month.Value;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new NamedTotal
                        {
                            Name = reader["name"].ToString(),
                            Total = Convert.ToDecimal(reader["total"])
                        });
                    }
                }
            }
            return list;
        }

        private static decimal Scalar(int userId, string sql)
        {
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private static decimal ScalarYear(int userId, string sql, int year)
        {
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@y", SqlDbType.Int).Value = year;
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private static decimal ScalarPeriod(int userId, string sql, int year, int month)
        {
            using (var conn = DBConnection.GetConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@y", SqlDbType.Int).Value = year;
                cmd.Parameters.Add("@m", SqlDbType.Int).Value = month;
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private static void BindIncome(SqlCommand cmd, int userId, decimal amount, string source, DateTime date, string payment, string description)
        {
            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
            cmd.Parameters.Add("@amt", SqlDbType.Decimal).Value = amount;
            cmd.Parameters.Add("@src", SqlDbType.NVarChar, 80).Value = source;
            cmd.Parameters.Add("@dt", SqlDbType.Date).Value = date.Date;
            cmd.Parameters.Add("@pay", SqlDbType.NVarChar, 50).Value = payment;
            cmd.Parameters.Add("@descr", SqlDbType.NVarChar, 500).Value = (object)description ?? DBNull.Value;
        }

        private static void BindExpense(SqlCommand cmd, int userId, decimal amount, string category, DateTime date, string payment, string merchant, string description)
        {
            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
            cmd.Parameters.Add("@amt", SqlDbType.Decimal).Value = amount;
            cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 80).Value = category;
            cmd.Parameters.Add("@dt", SqlDbType.Date).Value = date.Date;
            cmd.Parameters.Add("@pay", SqlDbType.NVarChar, 50).Value = payment;
            cmd.Parameters.Add("@merchant", SqlDbType.NVarChar, 120).Value = string.IsNullOrWhiteSpace(merchant) ? (object)DBNull.Value : merchant;
            cmd.Parameters.Add("@descr", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(description) ? (object)DBNull.Value : description;
        }

        private static UserRecord ReadUser(SqlDataReader reader)
        {
            return new UserRecord
            {
                UserId = Convert.ToInt32(reader["user_id"]),
                FullName = reader["full_name"].ToString(),
                Email = reader["email"].ToString(),
                PasswordHash = reader["password_hash"].ToString(),
                Role = reader["role"] != DBNull.Value ? reader["role"].ToString() : "User",
                CreatedAt = Convert.ToDateTime(reader["created_at"])
            };
        }

        private static IncomeRecord ReadIncome(SqlDataReader reader)
        {
            return new IncomeRecord
            {
                IncomeId = Convert.ToInt32(reader["income_id"]),
                UserId = Convert.ToInt32(reader["user_id"]),
                Amount = Convert.ToDecimal(reader["amount"]),
                Source = reader["income_source"].ToString(),
                IncomeDate = Convert.ToDateTime(reader["income_date"]),
                PaymentMethod = reader["payment_method"].ToString(),
                Description = reader["description"] != DBNull.Value ? reader["description"].ToString() : "",
                CreatedAt = reader["created_at"] != DBNull.Value ? Convert.ToDateTime(reader["created_at"]) : DateTime.MinValue
            };
        }

        private static ExpenseRecord ReadExpense(SqlDataReader reader)
        {
            return new ExpenseRecord
            {
                ExpenseId = Convert.ToInt32(reader["expense_id"]),
                UserId = Convert.ToInt32(reader["user_id"]),
                Amount = Convert.ToDecimal(reader["amount"]),
                Category = reader["category"].ToString(),
                ExpenseDate = Convert.ToDateTime(reader["expense_date"]),
                PaymentMethod = reader["payment_method"].ToString(),
                MerchantName = reader["merchant_name"] != DBNull.Value ? reader["merchant_name"].ToString() : "",
                Description = reader["description"] != DBNull.Value ? reader["description"].ToString() : "",
                CreatedAt = Convert.ToDateTime(reader["created_at"])
            };
        }

        #endregion
    }
}
