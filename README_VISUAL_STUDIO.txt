EXPENSOO - VISUAL STUDIO 2010 SETUP & RUN GUIDE
=====================================================
Target Environment: Microsoft Visual Studio 2010 (SP1)
Framework: .NET Framework 4.0 (Full, ASP.NET Web Forms)
Database: Microsoft SQL Server Express (.mdf attached in App_Data)
Architecture: Standard ADO.NET (System.Data.SqlClient) - Zero Third-Party NuGet Dependencies

1. PREREQUISITES
----------------
- Microsoft Visual Studio 2010 (SP1 recommended) with C# and Web Developer tools.
- Microsoft .NET Framework 4.0.
- Microsoft SQL Server 2008 / 2008 R2 / 2012 / 2014 Express (.\SQLEXPRESS instance).

2. DATABASE ARCHITECTURE (App_Data\Expenso.mdf)
----------------------------------------------
The database is located at:
   App_Data\Expenso.mdf
   App_Data\Expenso_Log.ldf

Connection string in Web.config uses standard ASP.NET |DataDirectory| expansion:
   Data Source=.\SQLEXPRESS;AttachDbFilename=|DataDirectory|\Expenso.mdf;Integrated Security=True;User Instance=True

Tables & Relational Integrity:
   - users: User accounts, passwords, full names, roles (Admin / User).
   - categories: Master financial classifications (Income / Expense).
   - income: User income records (Foreign Key -> users.user_id ON DELETE CASCADE).
   - expenses: User expense records (Foreign Key -> users.user_id ON DELETE CASCADE).
   - User_Master, Expense_Master, Budget_Master: Legacy tables preserved intact.

3. HOW TO OPEN & RUN IN VISUAL STUDIO 2010
------------------------------------------
Step 1: Open Visual Studio 2010 as Administrator.
Step 2: Choose File > Open > Project/Solution.
Step 3: Browse to the folder and select "EXPENSOO.sln".
Step 4: In Solution Explorer, right-click on the "EXPENSOO" project node and select "Set as StartUp Project".
Step 5: Press Ctrl+Shift+B (or Build > Build Solution) to compile. The build will succeed with 0 errors and 0 warnings.
Step 6: Press F5 (or Debug > Start Debugging). Visual Studio 2010 will launch the ASP.NET Development Server (Cassini) or IIS Express and open the browser.

4. LOGIN CREDENTIALS
--------------------
A. System Administrator:
   - Email: admin@express.com
   - Password: admin123
   - Role: Admin
   - Access: Admin Dashboard, User Management, Transaction Monitor, System Categories, Analytics.

B. Regular User (Customer):
   - Email: diya@gmail.com (Password: Diyu@2208)
   - Email: rahul@gmail.com (Password: user123)
   - Or click "Register" to create your own new account.
   - Access: Personal Dashboard, Enter Income, Income History, Enter Expense, Expense List, Monthly/Yearly Reports, Profile.

5. ARCHITECTURE & SECURITY NOTES
--------------------------------
- 100% Parameterized SQL queries using SqlCommand and SqlParameter to completely eliminate SQL injection risks.
- Secure PBKDF2 (Rfc2898DeriveBytes) password hashing with 50,000 iterations for newly registered accounts, while backward-compatible verification is maintained for existing accounts.
- Role-based authorization: Auth.RequireUser(Page) and Auth.RequireAdmin(Page) prevent unauthorized access across modules.
- Separate dedicated Logout pages:
   * Admin Logout: AdminLogout.aspx (Confirmation with "Yes, Logout" and "Cancel", redirects to Register.aspx).
   * User Logout: Logout.aspx (Confirmation with "Yes, Logout" and "Cancel", redirects to Login.aspx).
- Browser back-button cache prevention: All protected pages enforce no-cache headers preventing back-button access after logout.
