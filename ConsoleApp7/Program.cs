// See https://aka.ms/new-console-template for more information

Console.WriteLine("welcome to the safeBoda ride system");
while(true)
{
    Console.WriteLine("\nplease choos an option:");
    Console.WriteLine("1. register a Derver");
    Console.WriteLine("2. register a passenger");
    Console.WriteLine("3. Exit");

    string userInput = Console.ReadLine();

    switch (userInput)
    {
        case "1":
            Console.WriteLine("you chose to register a new drive.");
            break;
        case "2":
            Console.WriteLine("you chose to register a new passenger.");
            break;
        case "3":
            Console.WriteLine("Exiting the application");
            break;
        default:
            Console.WriteLine("Invalid option. please try again.");
            break;
    }
}