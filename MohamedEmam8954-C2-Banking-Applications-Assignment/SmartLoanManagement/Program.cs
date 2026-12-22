
using System;
using System.Globalization;
using System.Text;

// ==================================
// Story 2.1 - Application Input
// ==================================

// 1. Application Date
Console.Write("Enter Application Date (DD/MM/YYYY): ");
string appDateInput = Console.ReadLine();
DateOnly applicationDate = DateOnly.ParseExact(appDateInput, "dd/MM/yyyy");

// 2. Full Name
Console.Write("Enter Full Name: ");
string fullName = Console.ReadLine();

// 3. National ID
Console.Write("Enter National ID: ");
string nationalId = Console.ReadLine();

// 4. Email
Console.Write("Enter Email: ");
string email = Console.ReadLine();

// 5. Date of Birth
Console.Write("Enter Date of Birth (DD/MM/YYYY): ");
string dateOfBirthInput = Console.ReadLine();
DateOnly dateOfBirth = DateOnly.ParseExact(dateOfBirthInput, "dd/MM/yyyy");

// 6. Employment Start Date
Console.Write("Enter Employment Start Date (DD/MM/YYYY): ");
string startDateInput = Console.ReadLine();
DateOnly startDate = DateOnly.ParseExact(startDateInput, "dd/MM/yyyy");

// 7. Monthly Net Income
Console.Write("Enter Monthly Net Income: ");
decimal monthlyNetIncome = decimal.Parse(Console.ReadLine());

// 8. Monthly Living Expenses
Console.Write("Enter Monthly Living Expenses: ");
decimal monthlyLivingExpenses = decimal.Parse(Console.ReadLine());

// 9. Existing Monthly Debt Payments
Console.Write("Enter Existing Monthly Debt Payments: ");
decimal existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine());

// 10. Requested Amount
Console.Write("Enter Requested Amount: ");
decimal requestedAmount = decimal.Parse(Console.ReadLine());

// 11. Duration in Months
Console.Write("Enter Duration in Months: ");
int durationInMonths = int.Parse(Console.ReadLine());

// 12. Annual Interest Rate
Console.Write("Enter Annual Interest Rate: ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine());


// ==================================
// Validation
// ==================================

// 1. National ID must contain exactly 14 digits

bool validNationalId = true;

if (nationalId.Length != 14)
{
    validNationalId = false;
}
else
{
    for (int i = 0; i < nationalId.Length; i++)
    {
        if (nationalId[i] < '0' || nationalId[i] > '9')
        {
            validNationalId = false;
            break;
        }
    }
}

if (!validNationalId)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

// 2. Date of Birth
if (dateOfBirth > applicationDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}

// 3. Employment Start Date
if (startDate > applicationDate)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}

// 4. Employment Start Date vs Date of Birth
if (startDate < dateOfBirth)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}

// 5. Monthly Net Income
if (monthlyNetIncome <= 0)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}

// 6. Monthly Living Expenses
if (monthlyLivingExpenses < 0)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}

// 7. Existing Monthly Debt Payments
if (existingMonthlyDebtPayments < 0)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

// 8. Requested Amount
if (requestedAmount <= 0)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

// 9. Duration
if (durationInMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

// 10. Annual Interest Rate
if (annualInterestRate < 0)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}


// ==================================
// Process Customer Information
// ==================================

// Format Full Name
fullName = fullName.Trim().ToLower();

string formattedFullName =
    CultureInfo.CurrentCulture.TextInfo.ToTitleCase(fullName);

// Format Email
email = email.Trim().ToLower();

string[] emailParts = email.Split('@');
string emailProvider = emailParts[1];

// Mask National ID
string secretNationalId = "**********" + nationalId.Substring(10);

// Customer Reference
string customerReference =
    "LN-" + applicationDate.ToString("yyyyMMdd") + "-" + nationalId.Substring(10);

// Calculate Age
int age = applicationDate.Year - dateOfBirth.Year;

if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month &&
     applicationDate.Day < dateOfBirth.Day))
{
    age--;
}

// Calculate Employment Duration
int employmentMonths =
    (applicationDate.Year - startDate.Year) * 12
    + applicationDate.Month - startDate.Month;

if (applicationDate.Day < startDate.Day)
{
    employmentMonths--;
}


// ==================================
// Story 2.3 - Financing Plans
// ==================================

// Monthly Interest Rate
decimal monthlyRate = annualInterestRate / 100m / 12m;


// ==================================
// Flat Interest Plan
// ==================================

// Total Interest
decimal flatTotalInterest = Math.Round(
    requestedAmount * annualInterestRate * durationInMonths / 1200m,
    2,
    MidpointRounding.AwayFromZero
);

// Monthly Installment
decimal flatInstallment = Math.Round(
    (requestedAmount + flatTotalInterest) / durationInMonths,
    2,
    MidpointRounding.AwayFromZero
);

// Total Repayment
decimal flatTotalRepayment =
    requestedAmount + flatTotalInterest;


// ==================================
// Reducing Balance Plan
// ==================================

// Calculate (1 + r)^n
decimal factor = 1m;

for (int i = 0; i < durationInMonths; i++)
{
    factor *= (1m + monthlyRate);
}

// Monthly Installment
decimal reducingBalanceInstallment;

if (monthlyRate == 0)
{
    reducingBalanceInstallment = Math.Round(
        requestedAmount / durationInMonths,
        2,
        MidpointRounding.AwayFromZero
    );
}
else
{
    reducingBalanceInstallment = Math.Round(
        requestedAmount * monthlyRate * factor / (factor - 1m),
        2,
        MidpointRounding.AwayFromZero
    );
}

// Calculate Total Interest Using Monthly Schedule
decimal openingBalance = requestedAmount;
decimal reducingBalanceTotalInterest = 0m;

for (int month = 1; month <= durationInMonths; month++)
{
    decimal monthlyInterest = Math.Round(
        openingBalance * monthlyRate,
        2,
        MidpointRounding.AwayFromZero
    );

    reducingBalanceTotalInterest += monthlyInterest;

    decimal payment = reducingBalanceInstallment;

    if (month == durationInMonths)
    {
        payment = openingBalance + monthlyInterest;
    }

    decimal principal = payment - monthlyInterest;

    decimal closingBalance = openingBalance - principal;

    openingBalance = closingBalance;
}

// Total Repayment
decimal reducingBalanceTotalRepayment =
    requestedAmount + reducingBalanceTotalInterest;


// ==================================
// Story 2.2 - Financial Assessment
// ==================================

// 1. Disposable Income Before Financing
decimal disposableIncome =
    monthlyNetIncome
    - monthlyLivingExpenses
    - existingMonthlyDebtPayments;

// 2. Current Debt-to-Income Ratio
decimal currentDTI =
    (existingMonthlyDebtPayments / monthlyNetIncome) * 100m;

// 3. Total Monthly Debt After Financing
decimal totalMonthlyDebt =
    existingMonthlyDebtPayments + reducingBalanceInstallment;

// 4. Updated Debt-to-Income Ratio
decimal updatedDTI =
    (totalMonthlyDebt / monthlyNetIncome) * 100m;

// 5. Remaining Monthly Income
decimal remainingMonthlyIncome =
    monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebt;


// ==================================
// Story 2.3 - Plan Comparison
// ==================================

decimal installmentDifference = Math.Abs(
    flatInstallment - reducingBalanceInstallment
);

decimal interestDifference = Math.Abs(
    flatTotalInterest - reducingBalanceTotalInterest
);

decimal repaymentDifference = Math.Abs(
    flatTotalRepayment - reducingBalanceTotalRepayment
);

// Lower Total Cost
string lowerCostPlan;

if (flatTotalRepayment < reducingBalanceTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else if (reducingBalanceTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else
{
    lowerCostPlan = "Both plans cost the same";
}


// ==================================
// Story 2.4 - Eligibility
// ==================================

bool isEligible = true;

StringBuilder rejectionReasons = new StringBuilder();

// 1. Customer Age
if (age < 21 || age > 60)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Customer age must be between 21 and 60 years."
    );
}

// 2. Monthly Net Income
if (monthlyNetIncome < 5000m)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Monthly net income must be at least 5,000.00 EGP."
    );
}

// 3. Employment Duration
if (employmentMonths < 6)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Employment duration must be at least 6 completed months."
    );
}

// 4. Financing Duration
if (durationInMonths < 6 || durationInMonths > 60)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Financing duration must be between 6 and 60 months."
    );
}

// 5. Requested Financing Amount
if (requestedAmount > 500000m)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Requested financing amount must not exceed 500,000.00 EGP."
    );
}

// 6. Updated DTI
if (updatedDTI > 40m)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Updated debt-to-income ratio must not exceed 40.00%."
    );
}

// 7. Remaining Monthly Income
if (remainingMonthlyIncome < 2000m)
{
    isEligible = false;
    rejectionReasons.AppendLine(
        "Remaining monthly income must be at least 2,000.00 EGP."
    );
}

// Approval Decision
string decision;

if (isEligible)
{
    decision = "APPROVED";
}
else
{
    decision = "REJECTED";
}


// ==================================
// Risk Assessment
// ==================================

string riskLevel;

if (updatedDTI <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDTI <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDTI <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}


// ==================================
// Story 2.6 - Final Financing Report
// ==================================

Console.WriteLine();
Console.WriteLine(new string('=', 100));
Console.WriteLine("              SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine(new string('=', 100));

Console.WriteLine($"{"Customer Reference",-38}: {customerReference}");
Console.WriteLine($"{"Application Date",-38}: {applicationDate:dd/MM/yyyy}");

Console.WriteLine(new string('-', 100));


// ==================================
// Customer Profile
// ==================================

Console.WriteLine("CUSTOMER PROFILE");

Console.WriteLine($"{"Full Name",-38}: {formattedFullName}");
Console.WriteLine($"{"National ID",-38}: {secretNationalId}");
Console.WriteLine($"{"Email",-38}: {email}");
Console.WriteLine($"{"Email Provider",-38}: {emailProvider}");
Console.WriteLine($"{"Date of Birth",-38}: {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"{"Age",-38}: {age} years");
Console.WriteLine($"{"Employment Start Date",-38}: {startDate:dd/MM/yyyy}");
Console.WriteLine($"{"Employment Duration",-38}: {employmentMonths} months");

Console.WriteLine(new string('-', 100));


// ==================================
// Requested Financing
// ==================================

Console.WriteLine("REQUESTED FINANCING");

Console.WriteLine($"{"Financing Amount",-38}: {requestedAmount:F2} EGP");
Console.WriteLine($"{"Financing Duration",-38}: {durationInMonths} months");
Console.WriteLine($"{"Annual Interest Rate",-38}: {annualInterestRate:F2}%");

Console.WriteLine(new string('-', 100));


// ==================================
// Financial Position
// ==================================

Console.WriteLine("FINANCIAL POSITION");

Console.WriteLine($"{"Monthly Net Income",-38}: {monthlyNetIncome:F2} EGP");
Console.WriteLine($"{"Monthly Living Expenses",-38}: {monthlyLivingExpenses:F2} EGP");
Console.WriteLine($"{"Existing Monthly Debt Payments",-38}: {existingMonthlyDebtPayments:F2} EGP");

Console.WriteLine($"{"Disposable Income Before Financing",-38}: {disposableIncome:F2} EGP");
Console.WriteLine($"{"Current Debt-to-Income Ratio",-38}: {currentDTI:F2}%");
Console.WriteLine($"{"Total Monthly Debt After Financing",-38}: {totalMonthlyDebt:F2} EGP");
Console.WriteLine($"{"Updated Debt-to-Income Ratio",-38}: {updatedDTI:F2}%");
Console.WriteLine($"{"Remaining Monthly Income",-38}: {remainingMonthlyIncome:F2} EGP");

Console.WriteLine(new string('-', 100));


// ==================================
// Financing Plans Comparison
// ==================================

Console.WriteLine("FINANCING PLANS COMPARISON");

Console.WriteLine(
    $"{"EGP",-32} {"Flat Interest",20} {"Reducing Balance",22} {"Difference",18}"
);

Console.WriteLine(
    $"{"Monthly Installment",-32} {flatInstallment,20:F2} {reducingBalanceInstallment,22:F2} {installmentDifference,18:F2}"
);

Console.WriteLine(
    $"{"Total Interest",-32} {flatTotalInterest,20:F2} {reducingBalanceTotalInterest,22:F2} {interestDifference,18:F2}"
);

Console.WriteLine(
    $"{"Total Repayment",-32} {flatTotalRepayment,20:F2} {reducingBalanceTotalRepayment,22:F2} {repaymentDifference,18:F2}"
);

Console.WriteLine($"{"Lower Total Cost",-38}: {lowerCostPlan}");

Console.WriteLine(new string('-', 100));


// ==================================
// Risk and Eligibility
// ==================================

Console.WriteLine("RISK AND ELIGIBILITY");

Console.WriteLine($"{"Risk Classification",-38}: {riskLevel}");
Console.WriteLine($"{"Application Decision",-38}: {decision}");

if (!isEligible)
{
    Console.WriteLine();
    Console.WriteLine("REJECTION REASONS");
    Console.WriteLine(rejectionReasons.ToString());
}

Console.WriteLine(new string('-', 100));


// ==================================
// Story 2.5 - Repayment Schedule
// ==================================

if (isEligible)
{
    DateOnly firstPaymentDate = applicationDate.AddMonths(1);

    DateOnly finalPaymentDate =
        applicationDate.AddMonths(durationInMonths);

    Console.WriteLine($"{"First Payment Date",-38}: {firstPaymentDate:dd/MM/yyyy}");
    Console.WriteLine($"{"Final Payment Date",-38}: {finalPaymentDate:dd/MM/yyyy}");

    Console.WriteLine(new string('-', 100));

    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");

    Console.WriteLine(
        $"{"No.",4} {"Due Date",-12} {"Opening Balance",18} {"Payment",12} {"Interest",12} {"Principal",12} {"Closing Balance",18}"
    );

    openingBalance = requestedAmount;

    decimal totalScheduleInterest = 0m;
    decimal totalSchedulePayment = 0m;

    for (int month = 1; month <= durationInMonths; month++)
    {
        // Due Date
        DateOnly dueDate = applicationDate.AddMonths(month);

        // Monthly Interest
        decimal monthlyInterest = Math.Round(
            openingBalance * monthlyRate,
            2,
            MidpointRounding.AwayFromZero
        );

        // Monthly Payment
        decimal payment = reducingBalanceInstallment;

        // Final Payment
        if (month == durationInMonths)
        {
            payment = openingBalance + monthlyInterest;
        }

        // Principal
        decimal principal = payment - monthlyInterest;

        // Closing Balance
        decimal closingBalance = openingBalance - principal;

        if (month == durationInMonths)
        {
            closingBalance = 0m;
        }

        // Totals
        totalScheduleInterest += monthlyInterest;
        totalSchedulePayment += payment;

        // Print Schedule Row
        Console.WriteLine(
            $"{month,4} " +
            $"{dueDate,-12:dd/MM/yyyy} " +
            $"{openingBalance,18:F2} " +
            $"{payment,12:F2} " +
            $"{monthlyInterest,12:F2} " +
            $"{principal,12:F2} " +
            $"{closingBalance,18:F2}"
        );

        // Next Month Opening Balance
        openingBalance = closingBalance;
    }

    Console.WriteLine(new string('-', 100));

    Console.WriteLine($"{"Total Interest",-38}: {totalScheduleInterest:F2} EGP");
    Console.WriteLine($"{"Total Repayment",-38}: {totalSchedulePayment:F2} EGP");
}

Console.WriteLine(new string('=', 100));

Console.WriteLine("End of Financing Report");

Console.ReadKey();
