int correctPin= 1234;
int attempts = 3;
bool isUserEnterCorrectPassword = false;
Console.WriteLine("Welcome to the ATM. Please enter your PIN:");


while(attempts!=0)
{
    string inputPin = Console.ReadLine();
    bool CustomerPassword = int.TryParse(inputPin, out int userPin);
    if (CustomerPassword&&correctPin==userPin)
    {
        isUserEnterCorrectPassword = true;
        break;

    }
    else
    {
        attempts--;
        Console.WriteLine($"Remaining Number of Attempts is :{attempts}");

    }

}

if(attempts==0)
{
    Console.WriteLine("you Reach to the possible attempts ");
    Console.WriteLine("Acessed Blocked!");

}
else
{
    decimal minWithDrawal = 100;
    decimal MaxWithDrawal = 5000;
    decimal dayLimitWithDrawal = 100000;
    int atmBalance = 7000;
    int notes200 = 20;
    int notes100 = 30;
    decimal openingBalance = 15000m;
    decimal totalDeposit = 0m;

    while(true)
    {

        Console.WriteLine("_____ Atm Menu _________\n");
        Console.WriteLine(" 1- Balance  \n 2- Withdraw Cash \n 3- Deposit Cash \n 4- Exit");
        Console.WriteLine("choose number from menu with operation you Want");
        string intputNumber = Console.ReadLine();
        bool validNumber = int.TryParse(intputNumber, out int ChoosedNumber);
        if (validNumber)
        {
            if (ChoosedNumber == 1)
            {
                Console.WriteLine($"your Balance is : {openingBalance}");
            }
            else if (ChoosedNumber == 2)
            {   

              

                Console.Write("Enter the withdrawal amount: ");
                string input = Console.ReadLine();
                int userInput = int.Parse(input);
                if(userInput<minWithDrawal)
                {
                    Console.Write("Your withdrawal amount must be greater Than 100");

                }
                else if(userInput>MaxWithDrawal)
                {
                    Console.Write("Your withdrawal amount must be less than 5000");
                }else if(userInput>dayLimitWithDrawal)
                {
                    Console.Write("Daily withdrawal limit exceeded.");
                }else if(userInput>atmBalance)
                {
                    Console.Write("Insufficient funds in the ATM.");
                }
                else
                {
                    if(userInput %100==0)
                    {
                        int calcnotes200 = userInput / 200;
                        int calcnotes100 = (userInput - (calcnotes200 * 200)) / 100;
                        openingBalance = openingBalance - userInput;
                        notes200 -= calcnotes200;
                        notes100 -= calcnotes100;
                        Console.Write($"Take: {calcnotes200}*200 , {calcnotes100}*100");

                    }
                    else
                    {
                        Console.Write("Please enter an amount that is a multiple of 100 EGP (e.g., 100, 200, 300, 400).");
                    }
                }
             






            }
            else if (ChoosedNumber == 3)
            {
              

            }
            else if(ChoosedNumber==4)
            {
                Console.WriteLine("Thanks for using Atm");
                break;
            }
            else
            {
                Console.WriteLine("Please Enter Number from Range 1:4");

            }

        }
    }
   
}



