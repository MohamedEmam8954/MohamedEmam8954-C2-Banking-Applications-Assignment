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
   
    Console.WriteLine("Menu");
}



