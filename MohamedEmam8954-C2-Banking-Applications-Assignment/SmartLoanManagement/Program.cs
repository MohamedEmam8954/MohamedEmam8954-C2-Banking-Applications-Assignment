
using System.Globalization;
using System.Text;

var secretNationId = new StringBuilder();

/// Application Date
Console.Write("Enter Application Date: ");

string appDateInput = Console.ReadLine();

DateOnly applicationDate = DateOnly.ParseExact(appDateInput, "dd/MM/yyyy");



/// Enter Full Name
Console.Write("Enter Full Name: ");
string fullName = Console.ReadLine().Trim();
string ConvertFullNameToLower = fullName.ToLower();
string formatFullName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ConvertFullNameToLower);




/// Enter Email
Console.Write("Enter Email: ");
string email = Console.ReadLine().Trim();
string convertEmailTolowerCase = email.ToLower();
string[] provider = convertEmailTolowerCase.Split('@');



/// National Id
Console.Write("Enter National ID: ");
string NationalId = Console.ReadLine().Trim();
if (NationalId.Length != 14)
{
    Console.WriteLine("National Id Must Contain 14 Number");
}
else
{

    int index = 0;
    while (index != NationalId.Length)
    {
        if (index < 10)
            secretNationId.Append("*");
        else
            secretNationId.Append(NationalId[index]);
        index++;
    }

    Console.WriteLine(secretNationId);
}

/// Customer reference
string customerReference = "Ln-" + applicationDate.ToString("yyyyMMdd") + '-' + secretNationId.ToString().Substring(10);
Console.WriteLine(customerReference);


// Date of Birth
Console.Write("Enter Date of Birth: ");
string dateOfbrithInput = Console.ReadLine();
DateOnly dateOfbrith = DateOnly.ParseExact(dateOfbrithInput, "dd/MM/yyyy");
if(dateOfbrith> applicationDate)
{
    Console.Write("Error: Date of birth cannot be in the future.");

}



///  Employer Date
Console.Write("Enter Employment Start Date:  ");

string startDateInput = Console.ReadLine();

DateOnly startDate = DateOnly.ParseExact(startDateInput, "dd/MM/yyyy");

if(startDate>applicationDate)
{
    Console.Write("Error: Date of birth cannot be in the future.");

}

Console.Write("Enter Monthly Net Income: ");
string monthlyNetIncomeInput = Console.ReadLine();
decimal monthlyNetIncome = decimal.Parse(monthlyNetIncomeInput);

Console.Write("Enter Monthly Living Expenses: ");
string monthlyLivingExpensesInput = Console.ReadLine();
decimal monthlyLivingExpenses = decimal.Parse(monthlyLivingExpensesInput);

Console.Write("Enter Existing Monthly Debt Payments: ");
string existingMonthlyDebtPaymentsInput = Console.ReadLine();
decimal existingMonthlyDebtPayments = decimal.Parse(existingMonthlyDebtPaymentsInput);

Console.Write("Enter Requested Amount: ");
string requestedAmountInput = Console.ReadLine();
decimal requestedAmount = decimal.Parse(requestedAmountInput);

Console.Write("Enter Duration in Months: ");
string durationInMonthsInput = Console.ReadLine();
int durationInMonths = int.Parse(durationInMonthsInput);

Console.Write("Enter Annual Interest Rate: ");
string annualInterestRateInput = Console.ReadLine();
decimal annualInterestRate = decimal.Parse(annualInterestRateInput);





Console.ReadKey();