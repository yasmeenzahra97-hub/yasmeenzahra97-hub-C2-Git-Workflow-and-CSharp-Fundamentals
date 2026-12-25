// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedValue = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedValue < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedValue > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedValue;
    decimal targetAchievement = netSales / monthlyTarget * 100m;

    decimal commissionRate = 0m;

    if (targetAchievement >= 150m)
    {
        commissionRate = 0.08m;
    }
    else if (targetAchievement >= 100m)
    {
        commissionRate = 0.05m;
    }
    else if (targetAchievement >= 50m)
    {
        commissionRate = 0.02m;
    }

    decimal originalCommission = netSales * commissionRate;

    decimal returnRate = 0m;

    if (grossSales > 0m)
    {
        returnRate = returnedValue / grossSales * 100m;
    }

    decimal commissionDeduction = 0m;

    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 0.5m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    decimal performanceBonus = 0m;

    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // ========== REPORT ==========
    Console.WriteLine("==================================================");
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name        : {employeeName}");
    Console.WriteLine($"Basic Salary         : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales          : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products    : {returnedValue:N2} EGP");
    Console.WriteLine($"Net Sales            : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target       : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement   : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate          : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate      : {commissionRate * 100m:N0}%");
    Console.WriteLine($"Original Commission  : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission     : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus    : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation   : {finalCompensation:N2} EGP");

    string performanceStatus = "Needs Improvement";

    if (targetAchievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50m)
    {
        performanceStatus = "Below Target";
    }

    Console.WriteLine($"Performance Status   : {performanceStatus}");
    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}