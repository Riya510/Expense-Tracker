import os
import subprocess

def create_user_dfd_svg():
    svg = '''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1800 1250" width="1800" height="1250" style="background:#ffffff; font-family:'Segoe UI', Arial, sans-serif;">
  <defs>
    <linearGradient id="bgGrad" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#f8fafc"/>
      <stop offset="100%" stop-color="#edf2f7"/>
    </linearGradient>
    <linearGradient id="procGrad" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#0f6e68"/>
      <stop offset="100%" stop-color="#144d49"/>
    </linearGradient>
    <linearGradient id="entityGrad" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#1a5fad"/>
      <stop offset="100%" stop-color="#103b6e"/>
    </linearGradient>
    <linearGradient id="storeGrad" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#fef3c7"/>
      <stop offset="100%" stop-color="#fde68a"/>
    </linearGradient>
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="115%" filterUnits="userSpaceOnUse">
      <feDropShadow dx="2" dy="4" stdDeviation="4" flood-color="#000000" flood-opacity="0.12"/>
    </filter>
    <marker id="arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#334155"/>
    </marker>
    <marker id="arrowTeal" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#0f6e68"/>
    </marker>
  </defs>

  <!-- Background -->
  <rect width="1800" height="1250" fill="url(#bgGrad)"/>
  
  <!-- Outer Border -->
  <rect x="25" y="25" width="1750" height="1200" rx="16" fill="none" stroke="#cbd5e1" stroke-width="2"/>

  <!-- Title Banner -->
  <rect x="50" y="45" width="1700" height="85" rx="12" fill="#10252b" filter="url(#shadow)"/>
  <text x="900" y="85" text-anchor="middle" fill="#ffffff" font-size="28" font-weight="700" letter-spacing="1">EXPENSOO — USER MODULE DATA FLOW DIAGRAM (DFD LEVEL-1)</text>
  <text x="900" y="112" text-anchor="middle" fill="#e2b15a" font-size="15" font-weight="500">MSc (IT) Project Analysis • Complete Process Data Flow &amp; SQL Server Storage Architecture</text>

  <!-- ==================== EXTERNAL ENTITY ==================== -->
  <g transform="translate(60, 520)" filter="url(#shadow)">
    <rect width="170" height="220" rx="14" fill="url(#entityGrad)" stroke="#1e40af" stroke-width="2"/>
    <circle cx="85" cy="65" r="32" fill="#ffffff" opacity="0.2"/>
    <!-- User Icon Graphic -->
    <circle cx="85" cy="58" r="18" fill="#ffffff"/>
    <path d="M 60 96 C 60 80, 110 80, 110 96 Z" fill="#ffffff"/>
    <text x="85" y="130" text-anchor="middle" fill="#ffffff" font-size="19" font-weight="700">USER</text>
    <text x="85" y="152" text-anchor="middle" fill="#93c5fd" font-size="13">External Entity</text>
    <text x="85" y="174" text-anchor="middle" fill="#ffffff" font-size="11" opacity="0.8">Registered Client</text>
    <text x="85" y="192" text-anchor="middle" fill="#ffffff" font-size="11" opacity="0.8">ASP.NET Web Forms</text>
  </g>

  <!-- ==================== PROCESSES (Level 1) ==================== -->
  
  <!-- 1.0 User Registration -->
  <g transform="translate(380, 160)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">1.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">User Registration</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Validate Details &amp; PBKDF2 Hash</text>
  </g>

  <!-- 2.0 User Login -->
  <g transform="translate(380, 290)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">2.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">User Authentication</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Verify Credentials &amp; Issue Session</text>
  </g>

  <!-- 3.0 Profile Management -->
  <g transform="translate(380, 420)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">3.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Profile Management</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Update Name, Email &amp; Password</text>
  </g>

  <!-- 4.0 Income Management -->
  <g transform="translate(380, 550)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">4.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Income Management</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Add / Update / Delete Income</text>
  </g>

  <!-- 5.0 Expense Management -->
  <g transform="translate(380, 680)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">5.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Expense Management</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Add / Update / Delete Expenses</text>
  </g>

  <!-- 6.0 Search and Filter Records -->
  <g transform="translate(380, 810)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">6.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Search &amp; Filter</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">By Date, Category &amp; Keywords</text>
  </g>

  <!-- 7.0 User Dashboard Analytics -->
  <g transform="translate(380, 940)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">7.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">User Dashboard</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Compute Balance, Savings &amp; KPIs</text>
  </g>

  <!-- 8.0 Reports Generation -->
  <g transform="translate(380, 1070)" filter="url(#shadow)">
    <rect width="260" height="90" rx="20" fill="url(#procGrad)" stroke="#0c4a45" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="26" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">8.0</text>
    <text x="140" y="42" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Reports Generation</text>
    <text x="140" y="65" text-anchor="middle" fill="#99f6e4" font-size="12">Monthly &amp; Yearly Financial Cashflow</text>
  </g>

  <!-- 9.0 User Logout -->
  <g transform="translate(760, 200)" filter="url(#shadow)">
    <rect width="240" height="80" rx="18" fill="#475569" stroke="#334155" stroke-width="1.5"/>
    <rect x="12" y="8" width="45" height="22" rx="6" fill="#e2b15a"/>
    <text x="34" y="24" text-anchor="middle" fill="#10252b" font-size="12" font-weight="700">9.0</text>
    <text x="130" y="38" text-anchor="middle" fill="#ffffff" font-size="15" font-weight="700">User Logout</text>
    <text x="130" y="60" text-anchor="middle" fill="#cbd5e1" font-size="12">Clear Session &amp; Redirect</text>
  </g>

  <!-- ==================== DATA STORES ==================== -->

  <!-- D1: Users Store -->
  <g transform="translate(1300, 250)" filter="url(#shadow)">
    <rect width="420" height="90" rx="8" fill="url(#storeGrad)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="90" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="52" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D1</text>
    <text x="245" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Users Store (users table)</text>
    <text x="245" y="68" text-anchor="middle" fill="#92400e" font-size="12">user_id, full_name, email, password_hash, role</text>
  </g>

  <!-- D2: Categories Store -->
  <g transform="translate(1300, 480)" filter="url(#shadow)">
    <rect width="420" height="90" rx="8" fill="url(#storeGrad)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="90" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="52" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D2</text>
    <text x="245" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Categories Store (categories)</text>
    <text x="245" y="68" text-anchor="middle" fill="#92400e" font-size="12">category_id, category_name, category_type</text>
  </g>

  <!-- D3: Income Records -->
  <g transform="translate(1300, 710)" filter="url(#shadow)">
    <rect width="420" height="90" rx="8" fill="url(#storeGrad)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="90" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="52" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D3</text>
    <text x="245" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Income Records (income)</text>
    <text x="245" y="68" text-anchor="middle" fill="#92400e" font-size="12">income_id, user_id, amount, source, date, method</text>
  </g>

  <!-- D4: Expense Records -->
  <g transform="translate(1300, 940)" filter="url(#shadow)">
    <rect width="420" height="90" rx="8" fill="url(#storeGrad)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="90" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="52" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D4</text>
    <text x="245" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Expense Records (expenses)</text>
    <text x="245" y="68" text-anchor="middle" fill="#92400e" font-size="12">expense_id, user_id, amount, category, date, merchant</text>
  </g>

  <!-- ==================== DATA FLOW LINES & LABELS ==================== -->

  <!-- User -> 1.0 Registration -->
  <path d="M 230 550 L 300 550 L 300 205 L 375 205" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="250" y="185" width="120" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="310" y="198" text-anchor="middle" fill="#1e293b" font-size="11" font-weight="600">Reg Details (Name, Email, Pwd)</text>

  <!-- 1.0 -> D1 -->
  <path d="M 640 205 L 1295 270" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTeal)"/>
  <rect x="880" y="220" width="160" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="960" y="233" text-anchor="middle" fill="#0f6e68" font-size="11" font-weight="600">Insert User Record [users]</text>

  <!-- User -> 2.0 Login -->
  <path d="M 230 580 L 320 580 L 320 335 L 375 335" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="260" y="320" width="110" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="315" y="333" text-anchor="middle" fill="#1e293b" font-size="11" font-weight="600">Credentials (Email, Pwd)</text>

  <!-- D1 -> 2.0 Verify -->
  <path d="M 1300 300 L 645 335" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="910" y="305" width="150" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="985" y="318" text-anchor="middle" fill="#b45309" font-size="11" font-weight="600">Password Hash &amp; Role</text>

  <!-- 2.0 -> User Session -->
  <path d="M 380 355 L 290 355 L 290 600 L 235 600" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="235" y="470" width="105" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="287" y="483" text-anchor="middle" fill="#16a34a" font-size="11" font-weight="600">Auth Token &amp; Session</text>

  <!-- User -> 3.0 Profile -->
  <path d="M 230 620 L 340 620 L 340 465 L 375 465" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="300" y="450" fill="#1e293b" font-size="11" font-weight="600">Update Profile</text>

  <!-- 3.0 <-> D1 -->
  <path d="M 640 465 L 1295 320" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTeal)"/>
  <text x="940" y="405" fill="#0f6e68" font-size="11" font-weight="600">Read / Write Profile Data</text>

  <!-- User -> 4.0 Income -->
  <path d="M 230 640 L 375 595" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="245" y="605" width="125" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="307" y="618" text-anchor="middle" fill="#1e293b" font-size="11" font-weight="600">Income Entry / Edit Data</text>

  <!-- 4.0 <-> D3 -->
  <path d="M 640 595 L 1295 735" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTeal)"/>
  <rect x="910" y="650" width="160" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="990" y="663" text-anchor="middle" fill="#0f6e68" font-size="11" font-weight="600">Save / Retrieve / Delete [income]</text>

  <!-- D2 -> 4.0 Categories -->
  <path d="M 1300 525 L 645 570" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="960" y="540" fill="#b45309" font-size="11" font-weight="600">Lookup Income Sources</text>

  <!-- User -> 5.0 Expense -->
  <path d="M 230 670 L 375 725" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="245" y="695" width="130" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="310" y="708" text-anchor="middle" fill="#1e293b" font-size="11" font-weight="600">Expense Entry / Edit Data</text>

  <!-- 5.0 <-> D4 -->
  <path d="M 640 725 L 1295 965" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTeal)"/>
  <rect x="910" y="830" width="165" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="992" y="843" text-anchor="middle" fill="#0f6e68" font-size="11" font-weight="600">Save / Retrieve / Delete [expenses]</text>

  <!-- D2 -> 5.0 Categories -->
  <path d="M 1300 545 L 645 700" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="930" y="615" fill="#b45309" font-size="11" font-weight="600">Lookup Expense Categories</text>

  <!-- User -> 6.0 Search -->
  <path d="M 230 700 L 340 700 L 340 855 L 375 855" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="270" y="825" fill="#1e293b" font-size="11" font-weight="600">Search Filter (Dates, Mode)</text>

  <!-- 6.0 <-> D3, D4 -->
  <path d="M 640 855 L 1295 770" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTeal)"/>
  <path d="M 640 865 L 1295 980" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTeal)"/>
  <rect x="920" y="900" width="140" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="990" y="913" text-anchor="middle" fill="#0f6e68" font-size="11" font-weight="600">Filtered Queries [D3, D4]</text>

  <!-- 6.0 -> User (Result) -->
  <path d="M 380 875 L 290 875 L 290 720 L 235 720" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="230" y="780" fill="#16a34a" font-size="11" font-weight="600">Filtered Grid Results</text>

  <!-- D3, D4 -> 7.0 Dashboard -->
  <path d="M 1300 780 L 645 965" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrow)"/>
  <path d="M 1300 995 L 645 995" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="920" y="1010" width="170" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="1005" y="1023" text-anchor="middle" fill="#b45309" font-size="11" font-weight="600">Aggregate Totals &amp; Trends</text>

  <!-- 7.0 -> User Display -->
  <path d="M 380 985 L 260 985 L 260 740 L 235 740" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="195" y="920" fill="#16a34a" font-size="11" font-weight="600">KPIs, Balances &amp; Charts</text>

  <!-- D3, D4 -> 8.0 Reports -->
  <path d="M 1300 800 L 645 1115" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="910" y="1070" width="160" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="990" y="1083" text-anchor="middle" fill="#b45309" font-size="11" font-weight="600">Yearly &amp; Monthly Summary Data</text>

  <!-- 8.0 -> User Reports -->
  <path d="M 380 1115 L 230 1115 L 230 750" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrow)"/>
  <text x="240" y="1060" fill="#16a34a" font-size="11" font-weight="600">Reports (Monthly / Yearly)</text>

  <!-- User -> 9.0 Logout -->
  <path d="M 145 520 L 145 240 L 755 240" fill="none" stroke="#dc2626" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="420" y="228" width="110" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="475" y="241" text-anchor="middle" fill="#dc2626" font-size="11" font-weight="600">Logout Trigger</text>

  <!-- 9.0 -> User Session cleared -->
  <path d="M 880 280 L 880 310 L 210 310 L 210 520" fill="none" stroke="#dc2626" stroke-width="2" marker-end="url(#arrow)"/>
  <rect x="460" y="298" width="130" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="525" y="311" text-anchor="middle" fill="#dc2626" font-size="11" font-weight="600">Session Cleared (Redirect)</text>

  <!-- ==================== DIAGRAM LEGEND ==================== -->
  <g transform="translate(1300, 1070)" filter="url(#shadow)">
    <rect width="420" height="110" rx="10" fill="#ffffff" stroke="#cbd5e1" stroke-width="1.5"/>
    <text x="210" y="22" text-anchor="middle" fill="#1e293b" font-size="13" font-weight="700">DFD NOTATION LEGEND (Gane &amp; Sarson / Yourdon)</text>
    
    <!-- Entity Icon -->
    <rect x="15" y="35" width="40" height="25" rx="4" fill="#1a5fad"/>
    <text x="65" y="52" fill="#334155" font-size="11" font-weight="600">External Entity (User)</text>
    
    <!-- Process Icon -->
    <rect x="15" y="70" width="40" height="25" rx="12" fill="#0f6e68"/>
    <text x="65" y="87" fill="#334155" font-size="11" font-weight="600">System Process (1.0 to 9.0)</text>

    <!-- Data Store Icon -->
    <rect x="220" y="35" width="45" height="25" rx="3" fill="#fef3c7" stroke="#d97706" stroke-width="1.5"/>
    <line x1="232" y1="35" x2="232" y2="60" stroke="#d97706" stroke-width="1.5"/>
    <text x="275" y="52" fill="#334155" font-size="11" font-weight="600">Data Store (SQL Server Table)</text>

    <!-- Flow Icon -->
    <line x1="220" y1="82" x2="260" y2="82" stroke="#334155" stroke-width="2" marker-end="url(#arrow)"/>
    <text x="275" y="87" fill="#334155" font-size="11" font-weight="600">Data Flow Direction</text>
  </g>

</svg>'''
    with open(r"e:\EXPENSOO_VS2010\Diagrams\User_Side_DFD.svg", "w", encoding="utf-8") as f:
        f.write(svg)
    print("Saved User_Side_DFD.svg")

def create_admin_dfd_svg():
    svg = '''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1800 1250" width="1800" height="1250" style="background:#ffffff; font-family:'Segoe UI', Arial, sans-serif;">
  <defs>
    <linearGradient id="bgGradA" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#f8fafc"/>
      <stop offset="100%" stop-color="#edf2f7"/>
    </linearGradient>
    <linearGradient id="procGradA" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#831843"/>
      <stop offset="100%" stop-color="#500724"/>
    </linearGradient>
    <linearGradient id="entityGradA" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#b42318"/>
      <stop offset="100%" stop-color="#701007"/>
    </linearGradient>
    <linearGradient id="storeGradA" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#fef3c7"/>
      <stop offset="100%" stop-color="#fde68a"/>
    </linearGradient>
    <filter id="shadowA" x="-5%" y="-5%" width="110%" height="115%" filterUnits="userSpaceOnUse">
      <feDropShadow dx="2" dy="4" stdDeviation="4" flood-color="#000000" flood-opacity="0.12"/>
    </filter>
    <marker id="arrowA" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#334155"/>
    </marker>
    <marker id="arrowRed" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#b42318"/>
    </marker>
  </defs>

  <!-- Background -->
  <rect width="1800" height="1250" fill="url(#bgGradA)"/>
  <rect x="25" y="25" width="1750" height="1200" rx="16" fill="none" stroke="#cbd5e1" stroke-width="2"/>

  <!-- Title Banner -->
  <rect x="50" y="45" width="1700" height="85" rx="12" fill="#1c1917" filter="url(#shadowA)"/>
  <text x="900" y="85" text-anchor="middle" fill="#ffffff" font-size="28" font-weight="700" letter-spacing="1">EXPENSOO — ADMIN MODULE DATA FLOW DIAGRAM (DFD LEVEL-1)</text>
  <text x="900" y="112" text-anchor="middle" fill="#f59e0b" font-size="15" font-weight="500">MSc (IT) Project Analysis • System Governance, Audit Control, Category Management &amp; Analytics</text>

  <!-- ==================== EXTERNAL ENTITY (ADMIN) ==================== -->
  <g transform="translate(60, 500)" filter="url(#shadowA)">
    <rect width="180" height="240" rx="14" fill="url(#entityGradA)" stroke="#991b1b" stroke-width="2"/>
    <circle cx="90" cy="70" r="34" fill="#ffffff" opacity="0.2"/>
    <!-- Admin Shield Icon -->
    <path d="M 90 40 L 115 50 L 115 75 C 115 90, 90 100, 90 100 C 90 100, 65 90, 65 75 L 65 50 Z" fill="#ffffff"/>
    <text x="90" y="140" text-anchor="middle" fill="#ffffff" font-size="20" font-weight="700">ADMIN</text>
    <text x="90" y="162" text-anchor="middle" fill="#fca5a5" font-size="13">External Entity</text>
    <text x="90" y="186" text-anchor="middle" fill="#ffffff" font-size="11" opacity="0.8">System Administrator</text>
    <text x="90" y="204" text-anchor="middle" fill="#ffffff" font-size="11" opacity="0.8">Full System Privileges</text>
  </g>

  <!-- ==================== ADMIN PROCESSES (Level 1) ==================== -->

  <!-- 1.0 Admin Login -->
  <g transform="translate(390, 160)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">1.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Admin Login</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">Verify Role = 'Admin' &amp; Credentials</text>
  </g>

  <!-- 2.0 Admin Dashboard -->
  <g transform="translate(390, 295)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">2.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Admin Dashboard</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">Aggregate System KPIs &amp; Volume</text>
  </g>

  <!-- 3.0 User Management & Role Control -->
  <g transform="translate(390, 430)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">3.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">User Management</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">View All Users &amp; Modify Role</text>
  </g>

  <!-- 4.0 Manage User Records -->
  <g transform="translate(390, 565)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">4.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Manage User Records</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">Audit Accounts, Delete User &amp; Cascade</text>
  </g>

  <!-- 5.0 Monitor Transactions / Activities -->
  <g transform="translate(390, 700)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">5.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Transaction Monitor</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">Audit, Filter &amp; Moderate Records</text>
  </g>

  <!-- 6.0 Manage System Data (Categories) -->
  <g transform="translate(390, 835)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">6.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Manage System Data</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">Add / Delete System Categories</text>
  </g>

  <!-- 7.0 Reports & Analytics -->
  <g transform="translate(390, 970)" filter="url(#shadowA)">
    <rect width="270" height="92" rx="20" fill="url(#procGradA)" stroke="#701a75" stroke-width="1.5"/>
    <rect x="12" y="10" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="26" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">7.0</text>
    <text x="145" y="44" text-anchor="middle" fill="#ffffff" font-size="16" font-weight="700">Reports &amp; Analytics</text>
    <text x="145" y="68" text-anchor="middle" fill="#fbcfe8" font-size="12">Annual Cash Flow &amp; Spender Trends</text>
  </g>

  <!-- 8.0 Admin Logout -->
  <g transform="translate(390, 1105)" filter="url(#shadowA)">
    <rect width="270" height="85" rx="18" fill="#475569" stroke="#334155" stroke-width="1.5"/>
    <rect x="12" y="8" width="45" height="22" rx="6" fill="#f59e0b"/>
    <text x="34" y="24" text-anchor="middle" fill="#1c1917" font-size="12" font-weight="700">8.0</text>
    <text x="145" y="40" text-anchor="middle" fill="#ffffff" font-size="15" font-weight="700">Admin Logout</text>
    <text x="145" y="62" text-anchor="middle" fill="#cbd5e1" font-size="12">Abandon Admin Session &amp; Exit</text>
  </g>

  <!-- ==================== DATA STORES ==================== -->

  <!-- D1: Users Master Store -->
  <g transform="translate(1310, 260)" filter="url(#shadowA)">
    <rect width="410" height="95" rx="8" fill="url(#storeGradA)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="95" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="55" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D1</text>
    <text x="240" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Users Store (users / User_Master)</text>
    <text x="240" y="70" text-anchor="middle" fill="#92400e" font-size="12">user_id, full_name, email, password_hash, role</text>
  </g>

  <!-- D2: Categories Store -->
  <g transform="translate(1310, 500)" filter="url(#shadowA)">
    <rect width="410" height="95" rx="8" fill="url(#storeGradA)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="95" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="55" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D2</text>
    <text x="240" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Categories Store (categories)</text>
    <text x="240" y="70" text-anchor="middle" fill="#92400e" font-size="12">category_id, category_name, category_type</text>
  </g>

  <!-- D3: Income Records -->
  <g transform="translate(1310, 740)" filter="url(#shadowA)">
    <rect width="410" height="95" rx="8" fill="url(#storeGradA)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="95" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="55" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D3</text>
    <text x="240" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Income Store (income)</text>
    <text x="240" y="70" text-anchor="middle" fill="#92400e" font-size="12">income_id, user_id, amount, source, date, method</text>
  </g>

  <!-- D4: Expenses Records -->
  <g transform="translate(1310, 980)" filter="url(#shadowA)">
    <rect width="410" height="95" rx="8" fill="url(#storeGradA)" stroke="#d97706" stroke-width="2"/>
    <line x1="70" y1="0" x2="70" y2="95" stroke="#d97706" stroke-width="2"/>
    <text x="35" y="55" text-anchor="middle" fill="#b45309" font-size="20" font-weight="800">D4</text>
    <text x="240" y="42" text-anchor="middle" fill="#78350f" font-size="17" font-weight="700">Expenses Store (expenses)</text>
    <text x="240" y="70" text-anchor="middle" fill="#92400e" font-size="12">expense_id, user_id, amount, category, date, merchant</text>
  </g>

  <!-- ==================== FLOW LINES & LABELS ==================== -->

  <!-- Admin -> 1.0 Login -->
  <path d="M 240 540 L 310 540 L 310 205 L 385 205" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="255" y="185" width="130" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="320" y="198" text-anchor="middle" fill="#1e293b" font-size="11" font-weight="600">Admin Login Credentials</text>

  <!-- D1 -> 1.0 Verify Admin -->
  <path d="M 1310 290 L 665 220" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="920" y="240" width="160" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="1000" y="253" text-anchor="middle" fill="#b45309" font-size="11" font-weight="600">User Role &amp; Credentials Check</text>

  <!-- 1.0 -> Admin Response -->
  <path d="M 390 225 L 330 225 L 330 560 L 245 560" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="250" y="380" width="125" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="312" y="393" text-anchor="middle" fill="#16a34a" font-size="11" font-weight="600">Admin Session Granted</text>

  <!-- D1, D3, D4 -> 2.0 Dashboard KPIs -->
  <path d="M 1310 320 L 665 330" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrowA)"/>
  <path d="M 1310 750 L 665 350" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrowA)"/>
  <path d="M 1310 990 L 665 370" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="910" y="340" width="160" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="990" y="353" text-anchor="middle" fill="#b45309" font-size="11" font-weight="600">System Aggregate Totals [D1, D3, D4]</text>

  <!-- 2.0 -> Admin Dashboard View -->
  <path d="M 390 340 L 245 580" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="240" y="440" width="120" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="300" y="453" text-anchor="middle" fill="#16a34a" font-size="11" font-weight="600">System KPI Summaries</text>

  <!-- Admin -> 3.0 User Management -->
  <path d="M 240 600 L 385 475" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="250" y="525" fill="#1e293b" font-size="11" font-weight="600">Search Users &amp; Role Toggle</text>

  <!-- 3.0 <-> D1 -->
  <path d="M 660 475 L 1305 340" fill="none" stroke="#b42318" stroke-width="2" marker-end="url(#arrowRed)"/>
  <rect x="930" y="420" width="170" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="1015" y="433" text-anchor="middle" fill="#b42318" font-size="11" font-weight="600">Query All Users / Update Roles</text>

  <!-- Admin -> 4.0 Manage User Records -->
  <path d="M 240 630 L 385 610" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="250" y="618" fill="#1e293b" font-size="11" font-weight="600">Delete User / Audit Request</text>

  <!-- 4.0 -> D1, D3, D4 (Cascade Delete) -->
  <path d="M 660 610 L 1305 355" fill="none" stroke="#dc2626" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="910" y="520" width="190" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="1005" y="533" text-anchor="middle" fill="#dc2626" font-size="11" font-weight="600">Cascade Delete User &amp; Transactions</text>

  <!-- Admin -> 5.0 Transaction Monitor -->
  <path d="M 240 660 L 385 730" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="245" y="700" fill="#1e293b" font-size="11" font-weight="600">Filter (Type, Dates, Search)</text>

  <!-- 5.0 <-> D3, D4 -->
  <path d="M 660 740 L 1305 770" fill="none" stroke="#b42318" stroke-width="2" marker-end="url(#arrowRed)"/>
  <path d="M 660 755 L 1305 1010" fill="none" stroke="#b42318" stroke-width="2" marker-end="url(#arrowRed)"/>
  <rect x="910" y="765" width="180" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="1000" y="778" text-anchor="middle" fill="#b42318" font-size="11" font-weight="600">Audit &amp; Moderate All Transactions</text>

  <!-- 5.0 -> Admin Monitor Feed -->
  <path d="M 390 755 L 290 755 L 290 680 L 245 680" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="245" y="740" fill="#16a34a" font-size="11" font-weight="600">Audited Activity Feed</text>

  <!-- Admin -> 6.0 Manage System Data -->
  <path d="M 240 690 L 320 690 L 320 870 L 385 870" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="245" y="800" fill="#1e293b" font-size="11" font-weight="600">New Category / Delete Cat</text>

  <!-- 6.0 <-> D2 -->
  <path d="M 660 870 L 1305 560" fill="none" stroke="#b42318" stroke-width="2" marker-end="url(#arrowRed)"/>
  <rect x="910" y="680" width="170" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="995" y="693" text-anchor="middle" fill="#b42318" font-size="11" font-weight="600">Insert / Delete Category [D2]</text>

  <!-- Admin -> 7.0 Reports -->
  <path d="M 240 710 L 300 710 L 300 1005 L 385 1005" fill="none" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="240" y="930" fill="#1e293b" font-size="11" font-weight="600">Select Year &amp; Report Type</text>

  <!-- D3, D4 -> 7.0 Reports -->
  <path d="M 1310 810 L 665 1015" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrowA)"/>
  <path d="M 1310 1030 L 665 1030" fill="none" stroke="#b45309" stroke-width="2" marker-end="url(#arrowA)"/>
  <rect x="910" y="1030" width="170" height="18" rx="4" fill="#ffffff" opacity="0.9"/>
  <text x="995" y="1043" text-anchor="middle" fill="#b45309" font-size="11" font-weight="600">Annual Aggregates [D3, D4]</text>

  <!-- 7.0 -> Admin Display -->
  <path d="M 390 1025 L 270 1025 L 270 730 L 245 730" fill="none" stroke="#16a34a" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="235" y="990" fill="#16a34a" font-size="11" font-weight="600">System Analytics &amp; Spenders</text>

  <!-- Admin -> 8.0 Logout -->
  <path d="M 220 740 L 220 1140 L 385 1140" fill="none" stroke="#dc2626" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="235" y="1125" fill="#dc2626" font-size="11" font-weight="600">Admin Logout Request</text>

  <!-- 8.0 -> Exit Confirmation -->
  <path d="M 390 1160 L 150 1160 L 150 745" fill="none" stroke="#dc2626" stroke-width="2" marker-end="url(#arrowA)"/>
  <text x="160" y="1175" fill="#dc2626" font-size="11" font-weight="600">Session Terminated (Redirect to Login)</text>

  <!-- ==================== DIAGRAM LEGEND ==================== -->
  <g transform="translate(1310, 1100)" filter="url(#shadowA)">
    <rect width="410" height="100" rx="10" fill="#ffffff" stroke="#cbd5e1" stroke-width="1.5"/>
    <text x="205" y="22" text-anchor="middle" fill="#1e293b" font-size="13" font-weight="700">DFD NOTATION LEGEND (Admin Side)</text>
    
    <rect x="15" y="32" width="38" height="22" rx="4" fill="#b42318"/>
    <text x="60" y="47" fill="#334155" font-size="11" font-weight="600">External Entity (Administrator)</text>
    
    <rect x="15" y="62" width="38" height="22" rx="11" fill="#831843"/>
    <text x="60" y="77" fill="#334155" font-size="11" font-weight="600">Admin Process (1.0 to 8.0)</text>

    <rect x="215" y="32" width="42" height="22" rx="3" fill="#fef3c7" stroke="#d97706" stroke-width="1.5"/>
    <line x1="227" y1="32" x2="227" y2="54" stroke="#d97706" stroke-width="1.5"/>
    <text x="265" y="47" fill="#334155" font-size="11" font-weight="600">SQL Data Store (Table)</text>

    <line x1="215" y1="73" x2="255" y2="73" stroke="#334155" stroke-width="2" marker-end="url(#arrowA)"/>
    <text x="265" y="77" fill="#334155" font-size="11" font-weight="600">Data Flow Direction</text>
  </g>

</svg>'''
    with open(r"e:\EXPENSOO_VS2010\Diagrams\Admin_Side_DFD.svg", "w", encoding="utf-8") as f:
        f.write(svg)
    print("Saved Admin_Side_DFD.svg")

def create_flowchart_svg():
    svg = '''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1600 2300" width="1600" height="2300" style="background:#ffffff; font-family:'Segoe UI', Arial, sans-serif;">
  <defs>
    <linearGradient id="bgGradF" x1="0%" y1="0%" x2="100%" y2="100%">
      <stop offset="0%" stop-color="#f8fafc"/>
      <stop offset="100%" stop-color="#f1f5f9"/>
    </linearGradient>
    <filter id="shadowF" x="-5%" y="-5%" width="110%" height="115%" filterUnits="userSpaceOnUse">
      <feDropShadow dx="2" dy="4" stdDeviation="4" flood-color="#000000" flood-opacity="0.12"/>
    </filter>
    <marker id="arrowF" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#1e293b"/>
    </marker>
    <marker id="arrowTealF" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#0f6e68"/>
    </marker>
    <marker id="arrowRedF" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#b42318"/>
    </marker>
  </defs>

  <!-- Background -->
  <rect width="1600" height="2300" fill="url(#bgGradF)"/>
  <rect x="25" y="25" width="1550" height="2250" rx="16" fill="none" stroke="#cbd5e1" stroke-width="2"/>

  <!-- Title Banner -->
  <rect x="50" y="45" width="1500" height="85" rx="12" fill="#0f172a" filter="url(#shadowF)"/>
  <text x="800" y="85" text-anchor="middle" fill="#ffffff" font-size="28" font-weight="700" letter-spacing="1">EXPENSOO — COMPLETE SYSTEM FLOWCHART</text>
  <text x="800" y="112" text-anchor="middle" fill="#38bdf8" font-size="15" font-weight="500">MSc (IT) Project • Full Execution Flow: Start → Authentication → Role Routing → SQL Server (.mdf) CRUD → Display → Logout → End</text>

  <!-- ==================== FLOWCHART NODES ==================== -->

  <!-- START -->
  <g transform="translate(680, 160)" filter="url(#shadowF)">
    <rect width="240" height="60" rx="30" fill="#15803d" stroke="#166534" stroke-width="2"/>
    <text x="120" y="38" text-anchor="middle" fill="#ffffff" font-size="20" font-weight="700">START</text>
  </g>

  <!-- Arrow Start -> Open App -->
  <line x1="800" y1="220" x2="800" y2="260" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <!-- OPEN APPLICATION -->
  <g transform="translate(660, 260)" filter="url(#shadowF)">
    <rect width="280" height="65" rx="8" fill="#ffffff" stroke="#0284c7" stroke-width="2"/>
    <text x="140" y="38" text-anchor="middle" fill="#0f172a" font-size="16" font-weight="600">Open Application (Default.aspx)</text>
    <text x="140" y="55" text-anchor="middle" fill="#64748b" font-size="11">Initialize Environment &amp; Session Check</text>
  </g>

  <!-- Arrow Open App -> Decision Has Account -->
  <line x1="800" y1="325" x2="800" y2="365" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <!-- DECISION: HAS ACCOUNT / REGISTER? -->
  <g transform="translate(680, 365)" filter="url(#shadowF)">
    <polygon points="120,0 240,65 120,130 0,65" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <text x="120" y="60" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Registered</text>
    <text x="120" y="78" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">User?</text>
  </g>

  <!-- Branch: NO -> REGISTRATION FLOW -->
  <line x1="680" y1="430" x2="380" y2="430" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <rect x="500" y="410" width="45" height="18" rx="4" fill="#ffffff"/>
  <text x="522" y="423" text-anchor="middle" fill="#dc2626" font-size="12" font-weight="700">No</text>

  <!-- Input Registration Details -->
  <g transform="translate(140, 400)" filter="url(#shadowF)">
    <polygon points="20,0 240,0 220,60 0,60" fill="#f0fdf4" stroke="#16a34a" stroke-width="2"/>
    <text x="120" y="32" text-anchor="middle" fill="#14532d" font-size="14" font-weight="600">Enter Details (Reg.aspx)</text>
    <text x="120" y="48" text-anchor="middle" fill="#64748b" font-size="11">Name, Email, Password</text>
  </g>

  <line x1="250" y1="460" x2="250" y2="495" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <!-- Process Hash & Save -->
  <g transform="translate(130, 495)" filter="url(#shadowF)">
    <rect width="240" height="60" rx="8" fill="#ffffff" stroke="#0284c7" stroke-width="2"/>
    <text x="120" y="30" text-anchor="middle" fill="#0f172a" font-size="13" font-weight="600">Hash Password (PBKDF2)</text>
    <text x="120" y="48" text-anchor="middle" fill="#64748b" font-size="11">INSERT INTO users (SQL Server)</text>
  </g>

  <!-- Reg Loopback to Login -->
  <path d="M 250 555 L 250 635 L 675 635" fill="none" stroke="#16a34a" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <text x="360" y="625" fill="#16a34a" font-size="12" font-weight="600">Redirect with Success Alert</text>

  <!-- Branch: YES -> ENTER CREDENTIALS -->
  <line x1="800" y1="495" x2="800" y2="540" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <rect x="808" y="505" width="40" height="18" rx="4" fill="#ffffff"/>
  <text x="828" y="518" text-anchor="middle" fill="#16a34a" font-size="12" font-weight="700">Yes</text>

  <!-- INPUT: ENTER CREDENTIALS -->
  <g transform="translate(680, 540)" filter="url(#shadowF)">
    <polygon points="20,0 240,0 220,60 0,60" fill="#f0fdf4" stroke="#16a34a" stroke-width="2"/>
    <text x="120" y="32" text-anchor="middle" fill="#14532d" font-size="14" font-weight="600">Input Credentials (Login.aspx)</text>
    <text x="120" y="48" text-anchor="middle" fill="#64748b" font-size="11">Email / Username &amp; Password</text>
  </g>

  <!-- Arrow to Validate -->
  <line x1="800" y1="600" x2="800" y2="645" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <!-- PROCESS: VALIDATE CREDENTIALS -->
  <g transform="translate(660, 645)" filter="url(#shadowF)">
    <rect width="280" height="60" rx="8" fill="#ffffff" stroke="#0284c7" stroke-width="2"/>
    <text x="140" y="30" text-anchor="middle" fill="#0f172a" font-size="14" font-weight="600">Validate Credentials &amp; Query DB</text>
    <text x="140" y="48" text-anchor="middle" fill="#64748b" font-size="11">Execute Parameterized SELECT [users]</text>
  </g>

  <!-- Arrow to Decision Valid -->
  <line x1="800" y1="705" x2="800" y2="745" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <!-- DECISION: VALID CREDENTIALS? -->
  <g transform="translate(680, 745)" filter="url(#shadowF)">
    <polygon points="120,0 240,60 120,120 0,60" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <text x="120" y="55" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Credentials</text>
    <text x="120" y="73" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Valid?</text>
  </g>

  <!-- Invalid Loopback -->
  <path d="M 920 805 L 1100 805 L 1100 570 L 910 570" fill="none" stroke="#dc2626" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <rect x="980" y="785" width="40" height="18" rx="4" fill="#ffffff"/>
  <text x="1000" y="798" text-anchor="middle" fill="#dc2626" font-size="12" font-weight="700">No</text>
  <text x="1030" y="690" fill="#dc2626" font-size="11" font-weight="600">Display Error</text>

  <!-- Yes -> Role Check -->
  <line x1="800" y1="865" x2="800" y2="910" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <rect x="808" y="875" width="40" height="18" rx="4" fill="#ffffff"/>
  <text x="828" y="888" text-anchor="middle" fill="#16a34a" font-size="12" font-weight="700">Yes</text>

  <!-- DECISION: CHECK USER ROLE -->
  <g transform="translate(670, 910)" filter="url(#shadowF)">
    <polygon points="130,0 260,65 130,130 0,65" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <text x="130" y="58" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Check Role:</text>
    <text x="130" y="76" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Admin or User?</text>
  </g>

  <!-- ==================== ADMIN ROUTE (LEFT) ==================== -->
  <path d="M 670 975 L 340 975 L 340 1020" fill="none" stroke="#b42318" stroke-width="2.5" marker-end="url(#arrowRedF)"/>
  <rect x="440" y="955" width="90" height="20" rx="4" fill="#fee2e2"/>
  <text x="485" y="969" text-anchor="middle" fill="#b42318" font-size="12" font-weight="700">Role = 'Admin'</text>

  <!-- Admin Dashboard Process -->
  <g transform="translate(200, 1020)" filter="url(#shadowF)">
    <rect width="280" height="65" rx="8" fill="#ffffff" stroke="#b42318" stroke-width="2"/>
    <text x="140" y="32" text-anchor="middle" fill="#7f1d1d" font-size="15" font-weight="700">Admin Dashboard Module</text>
    <text x="140" y="50" text-anchor="middle" fill="#64748b" font-size="11">Load System KPIs &amp; Global Totals</text>
  </g>

  <line x1="340" y1="1085" x2="340" y2="1125" stroke="#b42318" stroke-width="2.5" marker-end="url(#arrowRedF)"/>

  <!-- Admin Operations Selection -->
  <g transform="translate(190, 1125)" filter="url(#shadowF)">
    <polygon points="150,0 300,55 150,110 0,55" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <text x="150" y="50" text-anchor="middle" fill="#92400e" font-size="13" font-weight="700">Select Admin</text>
    <text x="150" y="68" text-anchor="middle" fill="#92400e" font-size="13" font-weight="700">Operation</text>
  </g>

  <!-- Admin Sub-branches -->
  <!-- A1: User Management -->
  <g transform="translate(50, 1280)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#b42318" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">User Management</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">List, Role Edit, Delete User</text>
  </g>

  <!-- A2: Transaction Monitor -->
  <g transform="translate(250, 1280)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#b42318" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Transaction Monitor</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Audit All User Cashflow</text>
  </g>

  <!-- A3: System Data Categories -->
  <g transform="translate(50, 1360)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#b42318" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">System Categories</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Add / Remove Categories</text>
  </g>

  <!-- A4: Reports & Analytics -->
  <g transform="translate(250, 1360)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#b42318" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Reports &amp; Analytics</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Cross-System Visual Trends</text>
  </g>

  <path d="M 190 1180 L 140 1180 L 140 1275" fill="none" stroke="#b42318" stroke-width="2" marker-end="url(#arrowRedF)"/>
  <path d="M 340 1235 L 340 1275" fill="none" stroke="#b42318" stroke-width="2" marker-end="url(#arrowRedF)"/>
  <path d="M 140 1335 L 140 1355" fill="none" stroke="#b42318" stroke-width="2"/>
  <path d="M 340 1335 L 340 1355" fill="none" stroke="#b42318" stroke-width="2"/>

  <!-- ==================== USER ROUTE (RIGHT) ==================== -->
  <path d="M 930 975 L 1260 975 L 1260 1020" fill="none" stroke="#0f6e68" stroke-width="2.5" marker-end="url(#arrowTealF)"/>
  <rect x="1050" y="955" width="85" height="20" rx="4" fill="#ccfbf1"/>
  <text x="1092" y="969" text-anchor="middle" fill="#0f6e68" font-size="12" font-weight="700">Role = 'User'</text>

  <!-- User Dashboard Process -->
  <g transform="translate(1120, 1020)" filter="url(#shadowF)">
    <rect width="280" height="65" rx="8" fill="#ffffff" stroke="#0f6e68" stroke-width="2"/>
    <text x="140" y="32" text-anchor="middle" fill="#134e4a" font-size="15" font-weight="700">User Dashboard Module</text>
    <text x="140" y="50" text-anchor="middle" fill="#64748b" font-size="11">Load Income, Expense &amp; Net Balance</text>
  </g>

  <line x1="1260" y1="1085" x2="1260" y2="1125" stroke="#0f6e68" stroke-width="2.5" marker-end="url(#arrowTealF)"/>

  <!-- User Operations Selection -->
  <g transform="translate(1110, 1125)" filter="url(#shadowF)">
    <polygon points="150,0 300,55 150,110 0,55" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <text x="150" y="50" text-anchor="middle" fill="#92400e" font-size="13" font-weight="700">Select User</text>
    <text x="150" y="68" text-anchor="middle" fill="#92400e" font-size="13" font-weight="700">Operation</text>
  </g>

  <!-- User Sub-branches -->
  <!-- U1: Add/Edit Income -->
  <g transform="translate(970, 1280)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#0f6e68" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Income Management</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Add / Edit / Delete Income</text>
  </g>

  <!-- U2: Add/Edit Expense -->
  <g transform="translate(1170, 1280)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#0f6e68" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Expense Management</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Add / Edit / Delete Expense</text>
  </g>

  <!-- U3: Search & Filter -->
  <g transform="translate(1370, 1280)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#0f6e68" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Search &amp; Filter</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Filter by Date, Mode, Text</text>
  </g>

  <!-- U4: Reports -->
  <g transform="translate(1070, 1360)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#0f6e68" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Financial Reports</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Monthly / Yearly Analytics</text>
  </g>

  <!-- U5: Profile -->
  <g transform="translate(1270, 1360)" filter="url(#shadowF)">
    <rect width="180" height="55" rx="6" fill="#f8fafc" stroke="#0f6e68" stroke-width="1.5"/>
    <text x="90" y="26" text-anchor="middle" fill="#0f172a" font-size="12" font-weight="700">Profile Management</text>
    <text x="90" y="44" text-anchor="middle" fill="#64748b" font-size="10">Update Profile &amp; Password</text>
  </g>

  <path d="M 1110 1180 L 1060 1180 L 1060 1275" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTealF)"/>
  <path d="M 1260 1235 L 1260 1275" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTealF)"/>
  <path d="M 1410 1180 L 1460 1180 L 1460 1275" fill="none" stroke="#0f6e68" stroke-width="2" marker-end="url(#arrowTealF)"/>
  <path d="M 1160 1335 L 1160 1355" fill="none" stroke="#0f6e68" stroke-width="2"/>
  <path d="M 1360 1335 L 1360 1355" fill="none" stroke="#0f6e68" stroke-width="2"/>

  <!-- ==================== CONVERGENCE TO SQL DATABASE ==================== -->
  <!-- Merge lines from admin operations -->
  <path d="M 240 1415 L 240 1490 L 630 1490" fill="none" stroke="#b42318" stroke-width="2.5" marker-end="url(#arrowRedF)"/>
  <!-- Merge lines from user operations -->
  <path d="M 1260 1415 L 1260 1490 L 970 1490" fill="none" stroke="#0f6e68" stroke-width="2.5" marker-end="url(#arrowTealF)"/>

  <!-- DATABASE CYLINDER: SQL SERVER MDF -->
  <g transform="translate(640, 1445)" filter="url(#shadowF)">
    <!-- Cylinder body -->
    <path d="M 0 25 L 0 75 C 0 90, 320 90, 320 75 L 320 25 Z" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <!-- Cylinder top ellipse -->
    <ellipse cx="160" cy="25" rx="160" ry="22" fill="#fde68a" stroke="#d97706" stroke-width="2"/>
    <text x="160" y="48" text-anchor="middle" fill="#78350f" font-size="16" font-weight="700">SQL SERVER (.mdf) DATABASE</text>
    <text x="160" y="68" text-anchor="middle" fill="#92400e" font-size="12">App_Data\Expenso.mdf • ADO.NET (System.Data.SqlClient)</text>
  </g>

  <!-- DB Operation Process -->
  <line x1="800" y1="1535" x2="800" y2="1580" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <g transform="translate(620, 1580)" filter="url(#shadowF)">
    <rect width="360" height="65" rx="8" fill="#ffffff" stroke="#0284c7" stroke-width="2"/>
    <text x="180" y="30" text-anchor="middle" fill="#0f172a" font-size="14" font-weight="700">Execute Parameterized SQL Query</text>
    <text x="180" y="50" text-anchor="middle" fill="#64748b" font-size="11">INSERT / UPDATE / DELETE / SELECT • SQL Injection Prevented</text>
  </g>

  <!-- Process: Calculate Balance & Result -->
  <line x1="800" y1="1645" x2="800" y2="1690" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <g transform="translate(630, 1690)" filter="url(#shadowF)">
    <rect width="340" height="60" rx="8" fill="#ffffff" stroke="#0284c7" stroke-width="2"/>
    <text x="170" y="28" text-anchor="middle" fill="#0f172a" font-size="14" font-weight="600">Recompute Totals &amp; Snapshot State</text>
    <text x="170" y="46" text-anchor="middle" fill="#64748b" font-size="11">Total Income, Total Expense, Net Balance &amp; Savings</text>
  </g>

  <!-- Output: Display Result -->
  <line x1="800" y1="1750" x2="800" y2="1795" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <g transform="translate(640, 1795)" filter="url(#shadowF)">
    <polygon points="20,0 320,0 300,60 0,60" fill="#f0fdf4" stroke="#16a34a" stroke-width="2"/>
    <text x="160" y="30" text-anchor="middle" fill="#14532d" font-size="14" font-weight="600">Display Result &amp; Update UI</text>
    <text x="160" y="48" text-anchor="middle" fill="#64748b" font-size="11">Render GridView, Alert Messages &amp; Visual Charts</text>
  </g>

  <!-- Decision: Continue / Logout? -->
  <line x1="800" y1="1855" x2="800" y2="1900" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <g transform="translate(670, 1900)" filter="url(#shadowF)">
    <polygon points="130,0 260,60 130,120 0,60" fill="#fef3c7" stroke="#d97706" stroke-width="2"/>
    <text x="130" y="55" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Logout</text>
    <text x="130" y="73" text-anchor="middle" fill="#92400e" font-size="14" font-weight="700">Triggered?</text>
  </g>

  <!-- Loopback: Continue (No) -->
  <path d="M 670 1960 L 20 1960 L 20 1050 L 195 1050" fill="none" stroke="#0284c7" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <rect x="250" y="1940" width="120" height="20" rx="4" fill="#ffffff"/>
  <text x="310" y="1954" text-anchor="middle" fill="#0284c7" font-size="12" font-weight="700">No (Return to Nav)</text>

  <!-- Path: Yes -> Abandon Session -->
  <line x1="800" y1="2020" x2="800" y2="2065" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>
  <rect x="808" y="2030" width="40" height="18" rx="4" fill="#ffffff"/>
  <text x="828" y="2043" text-anchor="middle" fill="#16a34a" font-size="12" font-weight="700">Yes</text>

  <!-- Process: Destroy Session -->
  <g transform="translate(640, 2065)" filter="url(#shadowF)">
    <rect width="320" height="60" rx="8" fill="#ffffff" stroke="#b42318" stroke-width="2"/>
    <text x="160" y="28" text-anchor="middle" fill="#7f1d1d" font-size="14" font-weight="700">Session.Clear() &amp; Abandon()</text>
    <text x="160" y="46" text-anchor="middle" fill="#64748b" font-size="11">Clear Authentication Tokens &amp; State</text>
  </g>

  <line x1="800" y1="2125" x2="800" y2="2170" stroke="#1e293b" stroke-width="2.5" marker-end="url(#arrowF)"/>

  <!-- END TERMINATOR -->
  <g transform="translate(680, 2170)" filter="url(#shadowF)">
    <rect width="240" height="60" rx="30" fill="#dc2626" stroke="#991b1b" stroke-width="2"/>
    <text x="120" y="38" text-anchor="middle" fill="#ffffff" font-size="20" font-weight="700">END</text>
  </g>

  <!-- ==================== FLOWCHART SYMBOL LEGEND ==================== -->
  <g transform="translate(1120, 1960)" filter="url(#shadowF)">
    <rect width="430" height="250" rx="10" fill="#ffffff" stroke="#cbd5e1" stroke-width="1.5"/>
    <text x="215" y="26" text-anchor="middle" fill="#0f172a" font-size="14" font-weight="700">FLOWCHART SYMBOLS LEGEND</text>
    
    <!-- Terminator -->
    <rect x="20" y="45" width="70" height="26" rx="13" fill="#15803d"/>
    <text x="105" y="63" fill="#334155" font-size="12" font-weight="600">Terminator (Start / End)</text>

    <!-- Process -->
    <rect x="20" y="85" width="70" height="26" rx="4" fill="#ffffff" stroke="#0284c7" stroke-width="2"/>
    <text x="105" y="103" fill="#334155" font-size="12" font-weight="600">Process (Execution / Transformation)</text>

    <!-- Decision -->
    <polygon points="55,122 90,137 55,152 20,137" fill="#fef3c7" stroke="#d97706" stroke-width="1.5"/>
    <text x="105" y="142" fill="#334155" font-size="12" font-weight="600">Decision (Conditional Branching)</text>

    <!-- Input / Output -->
    <polygon points="30,165 90,165 80,188 20,188" fill="#f0fdf4" stroke="#16a34a" stroke-width="1.5"/>
    <text x="105" y="181" fill="#334155" font-size="12" font-weight="600">Input / Output (Data Display / Entry)</text>

    <!-- Database -->
    <path d="M 25 210 L 25 228 C 25 233, 85 233, 85 228 L 85 210 Z" fill="#fef3c7" stroke="#d97706" stroke-width="1.5"/>
    <ellipse cx="55" cy="210" rx="30" ry="6" fill="#fde68a" stroke="#d97706" stroke-width="1.5"/>
    <text x="105" y="222" fill="#334155" font-size="12" font-weight="600">Database (SQL Server .mdf Store)</text>
  </g>

</svg>'''
    with open(r"e:\EXPENSOO_VS2010\Diagrams\Complete_System_Flowchart.svg", "w", encoding="utf-8") as f:
        f.write(svg)
    print("Saved Complete_System_Flowchart.svg")

if __name__ == '__main__':
    create_user_dfd_svg()
    create_admin_dfd_svg()
    create_flowchart_svg()
