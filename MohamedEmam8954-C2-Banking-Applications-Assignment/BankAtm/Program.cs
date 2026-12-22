
int correctPin = 1234;
int attempts = 3;
bool isUserEnterCorrectPassword = false;

Console.WriteLine("Welcome to the ATM. Please enter your PIN:");

while (attempts != 0)
{
    string inputPin = Console.ReadLine();
    bool CustomerPassword = int.TryParse(inputPin, out int userPin);

    if (CustomerPassword && correctPin == userPin)
    {
        isUserEnterCorrectPassword = true;
        break;
    }
    else
    {
        attempts--;
        Console.WriteLine($"Attempts left: {attempts}");
    }
}

if (!isUserEnterCorrectPassword)
{
    Console.WriteLine("You reached the maximum number of attempts.");
    Console.WriteLine("Access Blocked!");
}
else
{
    decimal minWithDrawal = 100;
    decimal MaxWithDrawal = 5000;
    decimal dayLimitWithDrawal = 6000;
    decimal dailyWithdrawn = 0;

    int maxDeposit = 1000;
    decimal totalDeposit = 0;

    int notes200 = 20;
    int notes100 = 30;
    int atmBalance = (notes200 * 200) + (notes100 * 100);

    decimal currentBalance = 15000m;
    decimal openingBalance = 15000m;

    while (true)
    {
        Console.WriteLine("\n_____ ATM Menu _____");
        Console.WriteLine("1- Balance");
        Console.WriteLine("2- Withdraw Cash");
        Console.WriteLine("3- Deposit Cash");
        Console.WriteLine("4- Exit");

        Console.Write("Choose a number from the menu: ");

        string intputNumber = Console.ReadLine();
        bool validNumber = int.TryParse(intputNumber, out int ChoosedNumber);

        if (validNumber)
        {
            if (ChoosedNumber == 1)
            {
                Console.WriteLine($"Your Balance is: {openingBalance} EGP");
            }
            else if (ChoosedNumber == 2)
            {
                Console.Write("Enter the withdrawal amount: ");

                string input = Console.ReadLine();
                bool isValidAmount = int.TryParse(input, out int userInput);

                if (!isValidAmount)
                {
                    Console.WriteLine("Please enter a valid amount.");
                }
                else if (userInput < minWithDrawal)
                {
                    Console.WriteLine("Your withdrawal amount must be at least 100 EGP.");
                }
                else if (userInput > MaxWithDrawal)
                {
                    Console.WriteLine("Your withdrawal amount cannot exceed 5000 EGP.");
                }
                else if (userInput % 100 != 0)
                {
                    Console.WriteLine("Please enter an amount that is a multiple of 100 EGP.");
                }
                else if (userInput > openingBalance)
                {
                    Console.WriteLine("Insufficient balance.");
                }
                else if (userInput > atmBalance)
                {
                    Console.WriteLine("Insufficient funds in the ATM.");
                }
                else if (userInput > dayLimitWithDrawal - dailyWithdrawn)
                {
                    Console.WriteLine("Daily withdrawal limit exceeded.");
                }
                else
                {
                    int calcnotes200 = userInput / 200;
                    int calcnotes100 = (userInput - (calcnotes200 * 200)) / 100;

                    if (calcnotes200 > notes200)
                    {
                        calcnotes200 = notes200;
                        calcnotes100 = (userInput - (calcnotes200 * 200)) / 100;
                    }

                    if (calcnotes100 > notes100)
                    {
                        Console.WriteLine("The ATM cannot dispense this exact amount.");
                    }
                    else
                    {
                        openingBalance -= userInput;
                        dailyWithdrawn += userInput;

                        notes200 -= calcnotes200;
                        notes100 -= calcnotes100;

                        atmBalance = (notes200 * 200) + (notes100 * 100);

                        Console.WriteLine($"Take: {calcnotes200} * 200 EGP, {calcnotes100} * 100 EGP");
                        Console.WriteLine($"Remaining Balance: {openingBalance} EGP");
                    }
                }
            }
            else if (ChoosedNumber == 3)
            {
                decimal depositAmount = 0;

                Console.Write("How many banknotes do you want to deposit? ");

                string intput = Console.ReadLine();
                bool isVaild = int.TryParse(intput, out int depositNumber);

                if (isVaild && depositNumber > 0)
                {
                    for (int i = 0; i < depositNumber; i++)
                    {
                        Console.WriteLine($"Enter your money {i + 1}:");

                        string userMoney = Console.ReadLine();
                        bool isAcceptedMoney = int.TryParse(userMoney, out int money);

                        if (!isAcceptedMoney)
                        {
                            Console.WriteLine("Rejected");
                        }
                        else if (money == 100 || money == 200)
                        {
                            if (depositAmount + money > maxDeposit)
                            {
                                Console.WriteLine("Deposit limit exceeded. ATM stopped accepting banknotes.");
                                break;
                            }

                            depositAmount += money;

                            if (money == 100)
                            {
                                notes100++;
                            }
                            else
                            {
                                notes200++;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Rejected");
                        }
                    }

                    if (depositAmount == 0)
                    {
                        Console.WriteLine("No deposit was made.");
                    }
                    else
                    {
                        totalDeposit += depositAmount;
                        openingBalance += depositAmount;

                        atmBalance = (notes200 * 200) + (notes100 * 100);

                        Console.WriteLine("Deposit Successful!");
                        Console.WriteLine($"Accepted Total: {depositAmount} EGP");
                        Console.WriteLine($"New Balance: {openingBalance} EGP");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid number of banknotes.");
                }
            }
            else if (ChoosedNumber == 4)
            {
                Console.WriteLine("\n===== SESSION SUMMARY =====");

                Console.WriteLine($"Opening Balance: {currentBalance} EGP");
                Console.WriteLine($"Total Withdrawn: {dailyWithdrawn} EGP");
                Console.WriteLine($"Total Deposited: {totalDeposit} EGP");
                Console.WriteLine($"Current Balance: {openingBalance} EGP");

                if (openingBalance > currentBalance)
                {
                    Console.WriteLine("Current Status: Increased");
                }
                else if (openingBalance < currentBalance)
                {
                    Console.WriteLine("Current Status: Decreased");
                }
                else
                {
                    Console.WriteLine("Current Status: Unchanged");
                }

                Console.WriteLine("Thanks for using ATM.");
                break;
            }
            else
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number from 1 to 4.");
        }
    }
}
