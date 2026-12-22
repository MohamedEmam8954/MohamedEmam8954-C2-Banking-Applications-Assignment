# MohamedEmam8954-C2-Banking-Applications-Assignment

A C# Fundamentals assignment from the .NET Diploma – Cycle 1.

This repository contains two independent console applications developed using **C# and .NET 10**. Both applications simulate real-world banking operations and business scenarios, focusing on problem-solving, validation, calculations, and applying C# fundamentals.

## Projects Overview

| Project                          | Description                                                                                                                                                                        |
| -------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Bank ATM System**              | Simulates an ATM session where customers can authenticate, check their balance, withdraw cash, deposit banknotes, and review a session summary.                                    |
| **Smart Loan Management System** | Simulates a loan application and financing assessment process, including customer information, financial calculations, loan eligibility, risk evaluation, and repayment schedules. |

---

# 1. Bank ATM System

A console-based ATM simulation that allows one customer to perform banking operations during a single session.

### Features

**1. Customer Authentication**

- Customers authenticate using a PIN.
- The correct PIN is `1234`.
- Three attempts are allowed.
- Access is blocked after three incorrect attempts.

**2. ATM Services**

- Check account balance.
- Withdraw cash.
- Deposit cash.
- Exit the application.
- The menu remains available until the customer chooses to exit.

**3. Cash Withdrawal**

The withdrawal process follows specific banking rules:

- Minimum withdrawal: 100 EGP.
- Maximum withdrawal per transaction: 5,000 EGP.
- Daily withdrawal limit: 10,000 EGP.
- Withdrawal amounts must be multiples of 100.
- The ATM starts with:
  - 20 banknotes of 200 EGP.
  - 30 banknotes of 100 EGP.
- The ATM prioritizes 200 EGP banknotes before 100 EGP banknotes.
- A withdrawal is rejected if the ATM cannot provide the exact amount.
- Rejected transactions do not change the account balance, daily withdrawal total, or ATM cash inventory.

**4. Cash Deposit**

- Customers specify the number of banknotes they want to deposit.
- Banknotes are processed one at a time.
- Only 100 EGP and 200 EGP banknotes are accepted.
- Invalid banknotes are rejected without stopping the remaining deposit process.
- A single deposit cannot exceed 20,000 EGP.
- Accepted banknotes increase both the account balance and the ATM cash inventory.

**5. Session Summary**

When the customer exits, the application displays:

- Opening balance.
- Total withdrawn amount.
- Total deposited amount.
- Final balance.
- Balance status: Increased, Decreased, or Unchanged.

---

# 2. Smart Loan Management System

A console-based loan management application designed to help financing officers process customer applications, calculate financing options, evaluate eligibility, and generate a detailed financing report.

The application processes one loan application per run.

### Features

**1. Loan Application and Customer Information**

The application collects 12 inputs:

- Application date.
- Full name.
- National ID.
- Email address.
- Date of birth.
- Employment start date.
- Monthly net income.
- Monthly living expenses.
- Existing monthly debt payments.
- Requested loan amount.
- Loan duration in months.
- Annual interest rate.

**2. Customer Information Processing**

- Trims unnecessary spaces from customer names and email addresses.
- Formats customer names using title case.
- Converts email addresses to lowercase.
- Extracts the email provider.
- Masks the National ID and displays only its last four digits.
- Generates a unique customer reference using the application date and the last four National ID digits.
- Calculates the customer's age in completed years.
- Calculates employment duration in completed months.

**3. Input Validation**

The application validates customer and financing information before proceeding.

Validation includes:

- National ID must contain exactly 14 digits.
- Date of birth cannot be after the application date.
- Employment start date cannot be after the application date.
- Employment start date cannot be earlier than date of birth.
- Monthly net income must be greater than zero.
- Monthly living expenses cannot be negative.
- Existing monthly debt payments cannot be negative.
- Requested loan amount must be greater than zero.
- Loan duration must be greater than zero.
- Annual interest rate cannot be negative.

The application reports the first validation error and stops processing.

**4. Financial Assessment**

The application calculates:

- Disposable income.
- Current Debt-to-Income (DTI) ratio.
- Proposed monthly loan installment.
- Total monthly debt payments after financing.
- Updated DTI ratio.
- Remaining monthly income after expenses and debt payments.

**5. Loan Calculation and Comparison**

The application calculates financing using two different interest methods:

**Flat Interest Method**

- Calculates total interest based on the original loan amount.
- Calculates the fixed monthly installment.
- Calculates the total repayment amount.

**Reducing Balance Method**

- Calculates the monthly installment using the reducing balance formula.
- Calculates monthly interest based on the remaining loan balance.
- Calculates principal repayment.
- Determines the total interest and total repayment amount.

The application compares both methods based on:

- Monthly installment.
- Total interest.
- Total repayment amount.
- Lower total financing cost.

All monetary calculations are rounded to two decimal places using the specified rounding rules.

**6. Loan Eligibility and Risk Assessment**

Loan approval is based on seven eligibility criteria:

| Criterion                | Requirement                 |
| ------------------------ | --------------------------- |
| Customer Age             | 21–60 years                 |
| Monthly Net Income       | At least 5,000 EGP          |
| Employment Duration      | At least 6 completed months |
| Loan Duration            | 6–60 months                 |
| Requested Amount         | Maximum 500,000 EGP         |
| Updated DTI              | Maximum 40%                 |
| Remaining Monthly Income | At least 2,000 EGP          |

The application identifies all failed eligibility criteria and provides rejection reasons.

It also assigns a risk level based on the updated DTI ratio:

| Updated DTI         | Risk Level   |
| ------------------- | ------------ |
| Up to 20%           | Low          |
| Above 20% up to 30% | Medium       |
| Above 30% up to 40% | High         |
| Above 40%           | Unacceptable |

**7. Repayment Schedule**

For approved applications, the application generates a complete reducing balance repayment schedule.

Each monthly payment includes:

- Payment number.
- Due date.
- Opening balance.
- Monthly payment.
- Interest amount.
- Principal amount.
- Closing balance.

The schedule handles monthly date calculations and adjusts due dates when a month does not contain the original payment day.

The final payment is adjusted when necessary to ensure that the remaining loan balance reaches exactly 0.00 EGP.

**8. Financing Report**

The application generates a detailed financing report containing:

- Customer Profile.
- Employment and Income.
- Financing Request.
- Financial Assessment.
- Flat Interest Calculation.
- Reducing Balance Calculation.
- Financing Comparison.
- Eligibility Evaluation.
- Risk Assessment.
- Repayment Schedule for approved applications.

Rejected applications display the relevant eligibility results and rejection reasons.

---

# 3. C# and .NET Concepts Practiced

Throughout both applications, several C# fundamentals and built-in .NET features were applied.

### Core C# Fundamentals

- Variables and data types.
- `string`, `int`, `decimal`, and `bool`.
- Arithmetic and comparison operators.
- Conditional statements (`if`, `else`, `switch`).
- Loops (`while`, `for`).
- Console input and output.
- Type conversion and parsing.

### String Handling

- String trimming and normalization.
- Case conversion.
- String interpolation.
- String formatting.
- `StringBuilder` for constructing formatted output.

### Date and Time

- `DateOnly` for date-only values.
- Date parsing and formatting.
- Date comparison and arithmetic.
- Calculating completed years and months.
- Handling monthly payment dates.

### Numeric Operations

- `decimal` for financial calculations.
- `Math.Round()` for monetary rounding.
- Percentage calculations.
- Financial formulas and installment calculations.

### Built-in .NET Features

- `CultureInfo` for culture-aware text and formatting operations.
- `DateOnly` for handling application and repayment dates.
- `StringBuilder` for efficient string construction.

### Problem-Solving and Business Logic

- Input validation.
- Business rule implementation.
- Transaction state management.
- Financial calculations.
- Eligibility and risk evaluation.
- Generating structured console reports.

---

# 4. Project Structure

```text
MohamedEmam8954-C2-Banking-Applications-Assignment/
│
├── BankAtm/
│   ├── BankAtm.csproj
│   └── Program.cs
│
├── SmartLoanManagement/
│   ├── SmartLoanManagement.csproj
│   └── Program.cs
│
├── .gitignore
├── LinkedIn.md
└── README.md
```

Each application is independent and has its own project file and entry point.

---

# 5. Technologies Used

- **Language:** C#
- **Framework:** .NET 10
- **Application Type:** Console Applications
- **IDE:** Visual Studio
- **Version Control:** Git and GitHub

No external packages, databases, or file storage are required.

Both applications keep their data in memory during execution. Data is not persisted after the application closes.

---

# 6. How to Run

Make sure the .NET 10 SDK is installed.

### Run the Bank ATM System

```bash
dotnet run --project .\MohamedEmam8954-C2-Banking-Applications-Assignment\BankAtm\BankAtm.csproj
```

### Run the Smart Loan Management System

```bash
dotnet run --project .\MohamedEmam8954-C2-Banking-Applications-Assignment\SmartLoanManagement\SmartLoanManagement.csproj
```

---

# 7. Assignment Approach

The assignment was completed incrementally using a user-story-based workflow.

For each user story:

1. Understand the requirements and acceptance criteria.
2. Implement the required functionality.
3. Build and run the application.
4. Test expected scenarios and edge cases.
5. Commit the completed work.

The goal was not only to make the applications work, but also to strengthen C# fundamentals and understand how programming concepts can be applied to real-world business requirements.
