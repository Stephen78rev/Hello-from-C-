// See https://aka.ms/new-console-template for more informationConsole.WriteLine("Hello, everybody!");


/*Console.WriteLine("Please eanter your first name: ");
string firstName = Console.ReadLine();

Console.WriteLine("Please eanter your last name: ");
string lastName = Console.ReadLine();


Console.WriteLine("Hello " + firstName + " " + lastName + " it's nice to meet you");*/


using BethanysPieShopHRM;
using System.ComponentModel.Design;
using static System.Net.Mime.MediaTypeNames;

bool repeat = true;
while (repeat)
{
    Console.Clear();
    Console.WriteLine("please select a number to perform the corasponding opperation ");
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Subtract");
    Console.WriteLine("3. Multiply");
    Console.WriteLine("4. Divide");
    Console.WriteLine("5. Exit");
    var consoleInput = Console.ReadLine();
    int userSelection;
    double result = 0;
    if (double.TryParse(consoleInput, out double input))
    {
        userSelection = Convert.ToInt32(input); 
    }
    else
    {
        userSelection = 6;
    }

    switch (userSelection)
    {
        case 1:
            Console.WriteLine("we will now add two numbers together");
            result = Utilities.SelectNumbers(userSelection);
            Console.Clear();
            break;
        case 2:
            Console.WriteLine("we will now subtract two numbers");
            result = Utilities.SelectNumbers(userSelection);
            Console.Clear();
            break;
        case 3:
            Console.WriteLine("we will now multiply two numbers");
            result = Utilities.SelectNumbers(userSelection);
            Console.Clear();
            break;
        case 4:
            Console.WriteLine("we will now devide two numbers");
            result = Utilities.SelectNumbers(userSelection);
            Console.Clear();
            break;
        case 5:
            Console.Clear();
            repeat = false;
            
            break;
        default:
            Console.Clear();
            Console.WriteLine("Please make a valid selection from the options available");
            break;
    }
    
}






