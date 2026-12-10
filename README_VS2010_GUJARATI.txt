EXPENSOO - VISUAL STUDIO 2010 માં ચલાવવાની રીત (MySQL)
========================================================

આ ZIP Visual Studio 2010 અને .NET Framework 4.0 માટે compatibility conversion છે.

મહત્વની નોંધ:
- Original project .NET Framework 4.8 અને MySql.Data 8.0.33 વાપરતું હતું.
- આ copy .NET Framework 4.0 અને MySql.Data 6.9.12 માટે ફેરવેલી છે.
- MySQL Connector/NET 6.9.12 .NET 4.0 assembly આપે છે. તેના official release note મુજબ
  આ driver MySQL Server 5.5 થી 5.7 માટે યોગ્ય છે; MySQL 8.0 માટે release note માં
  8.0.3 સુધીનો ઉલ્લેખ છે. એટલે શક્ય હોય તો MySQL 5.7 વાપરો. MySQL 8.4 અથવા નવા
  versions સાથે compatibility માન્ય ન રાખશો.
- અહીં Visual Studio 2010 અથવા MySQL server ચલાવીને build test કરી શકાતું નથી.
  એટલે ZIP conversion થઈ છે, પરંતુ તમારા PC પર final build test કરવો જરૂરી છે.

STEP 1: જરૂરી software install કરો
1. Visual Studio 2010 (SP1 recommended).
2. .NET Framework 4.0 Full / ASP.NET 4.0 components. Client Profile નહીં.
3. MySQL Server 5.7 અને MySQL Workbench.
4. MySQL Connector/NET 6.9.12.

STEP 2: ZIP Extract કરો
1. ZIP પર Right Click > Extract All કરો.
2. ઉદાહરણ: C:\Projects\EXPENSOO_VS2010 માં extract કરો.

STEP 3: Visual Studio 2010 માં Open કરો
1. Visual Studio 2010 ખોલો.
2. File > Open > Project/Solution પર જાઓ.
3. EXPENSOO.sln પસંદ કરો.
4. Solution Explorer માં EXPENSOO પર Right Click > Set as StartUp Project કરો.

STEP 4: MySQL Connector ઉમેરો
વિકલ્પ A - NuGet ઉપલબ્ધ હોય તો Package Manager Console માં આ command ચલાવો:
Install-Package MySql.Data -Version 6.9.12

વિકલ્પ B - Manual:
1. Official MySQL archive માંથી Connector/NET 6.9.12 install કરો.
2. Solution Explorer > References પર Right Click > Add Reference > Browse કરો.
3. MySql.Data.dll પસંદ કરો.
4. જો local Lib folder માં DLL મૂકો તો EXPENSOO.csproj ના HintPath ને તે path પ્રમાણે બદલો.

STEP 5: Database બનાવો
1. MySQL Server service Start કરો.
2. MySQL Workbench ખોલો અને local server સાથે connect કરો.
3. Database\expensoo_db.sql file ખોલો.
4. આખી SQL file Execute કરો.
5. expensoo_db database માં users, categories, income, expenses tables છે તે તપાસો.

STEP 6: Database password set કરો
1. Web.config ખોલો.
2. ExpensooDb connection string માં Pwd= પછી તમારો MySQL password લખો.
   Example: Server=localhost;Port=3306;Database=expensoo_db;Uid=root;Pwd=YOUR_PASSWORD;CharSet=utf8mb4;
3. તમારી પાસે અલગ username/port હોય તો Uid/Port બદલો.

STEP 7: Build અને Run કરો
1. Build > Build Solution પસંદ કરો અથવા Ctrl+Shift+B દબાવો.
2. MySql.Data reference error હોય તો Step 4 ફરી તપાસો.
3. F5 દબાવો. Visual Studio 2010 માં ASP.NET Development Server (Cassini) અથવા
   Local IIS દ્વારા site run થઈ શકે છે. IIS Express આ જૂના project માટે વાપરાતું નથી.
4. Login page open થવો જોઈએ. Register કરીને Login, Dashboard, Add Income, Add Expense,
   Expenses, Income, Reports અને Profile ચકાસો.

સામાન્ય errors:
- MySql.Data missing: Connector/NET install કરો અને Reference/HintPath તપાસો.
- Unknown database: expensoo_db.sql execute કરો.
- Access denied: Web.config માં username/password સાચો લખો.
- Unable to connect: MySQL service Start કરો; localhost અને port 3306 તપાસો.
- .NET Framework 4.0 missing: Full .NET 4.0 targeting components install કરો.
- WebApplication targets missing: Visual Studio 2010 SP1 / ASP.NET Web Application support repair કરો.

ફેરફાર કરેલી બાબતો:
- Project ToolsVersion 15.0 થી 4.0 કર્યું.
- Target Framework 4.8 થી 4.0 કર્યું.
- IIS Express setting disable કરી.
- MySql.Data 8.0.33 બદલે 6.9.12 dependency મૂકી.
- Solution format Visual Studio 2010 (11.00) કર્યું.
- Web.config ને .NET 4.0 માટે ફેરવ્યું.
- Original pages, C# source, CSS, JavaScript અને SQL file રાખી છે.

STEP 4A: સરળ Connector Restore (વૈકલ્પિક)
- ZIP extract કર્યા પછી Restore_MySql_Connector.bat પર double-click કરો.
- આ માટે nuget.exe Windows PATH માં હોવું જોઈએ અને internet connection જરૂરી છે.
- જો nuget.exe ન હોય તો Visual Studio 2010 માં NuGet Package Manager extension install કરીને
  Tools > Library Package Manager > Package Manager Console ખોલો અને ઉપરનો command ચલાવો.
- Connector restore થયા પછી packages\MySql.Data.6.9.12\lib\net40\MySql.Data.dll હોવું જોઈએ.
- પછી Visual Studio માં solution ફરી open કરીને Build > Build Solution કરો.

BUILD CHECK NOTE:
- આ archive માં solution/project configuration અને source files ને static રીતે તપાસવામાં આવ્યા છે.
- આ execution environment માં Visual Studio 2010, .NET 4.0 compiler, IIS/Cassini કે MySQL server નથી;
  તેથી અહીં actual compile/run test કરી શકાયો નથી. તેથી PC પર પ્રથમ Build પછી મળતો ચોક્કસ error
  screenshot અથવા Error List મોકલશો તો તે error પ્રમાણે આગળ સુધારી શકાય.

FIX: Parser Error - Could not load type 'Expensoo.Global'
---------------------------------------------------------
આ project ના Global.asax.cs માં Application_Start() ખાલી હોવાથી Global.asax માંથી
Inherits="Expensoo.Global" અને CodeBehind reference દૂર કરીને Global.asax ને આ રીતે રાખ્યું છે:

<%@ Application Language="C#" %>

આથી ASP.NET ને startup સમયે Expensoo.Global class load કરવાની જરૂર રહેતી નથી.
Global.asax.cs project માં source તરીકે રહી શકે છે, પરંતુ હવે Global.asax તેને reference કરતું નથી.
ફેરફાર પછી Visual Studio માં Build > Clean Solution, પછી Build > Rebuild Solution કરો.
જો IIS માં site પહેલેથી બનાવેલી હોય તો Application Pool ને .NET CLR v4.0 અને Integrated mode પર રાખો,
અને site folder ને application તરીકે configure કરો.
