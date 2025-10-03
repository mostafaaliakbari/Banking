//using System;
//using System.Linq;
//using ConsoleApp1.Entities;
//using ConsoleApp1.inferastructure;
//using ConsoleApp1.Repository;
//using ConsoleApp1.Service;
//using System;
//using System.Linq;
//using ConsoleApp1.Interface.IRepo;
//using ConsoleApp1.Interface.IService;
using ConsoleApp1.Entities;
using ConsoleApp1.inferastructure;
using ConsoleApp1.Interface.IRepo;
using ConsoleApp1.Interface.IService;
using ConsoleApp1.Repository;
using ConsoleApp1.Service;
using System;
using System.Linq;

// Initialize database and services
var context = new AppDbContext();
context.Database.EnsureCreated();

// Initialize repositories and services
var cardRepository = new CardRepository(context);
var transactionRepository = new TransactionRepository(context);
var cardService = new CardService(cardRepository);
var transferService = new TransferService(cardRepository, transactionRepository, cardService);

// Add sample data if needed
if (!context.Cards.Any())
{
context.Cards.AddRange(
    new Card { CardNumber = "1234567890123456", HolderName = "Mostafa aliakbri", Balance = 1000000, Password = "1234", IsActive = true },
    new Card { CardNumber = "9876543210987654", HolderName = "Sara karimi", Balance = 500000, Password = "5678", IsActive = true },
    new Card { CardNumber = "1111222233334444", HolderName = "Mohammad Mehri", Balance = 2000000, Password = "1111", IsActive = true }
);
context.SaveChanges();
}

Card currentUser = null;

// Main application loop
while (true)
{
Console.Clear();
Console.WriteLine("=== Bank Login ===");

// Get card number
Console.Write("Enter Card Number (16 digits): ");
string cardNumber = Console.ReadLine();

// Get password
Console.Write("Enter Password: ");
string password = Console.ReadLine();

// Authenticate user
var authResult = cardService.AuthenticateUser(cardNumber, password);


if (authResult.IsSuccess)
{
currentUser = authResult.Card;
Console.WriteLine($"✅ Login successful! Welcome {currentUser.HolderName}");
Console.WriteLine("Press any key to continue...");
Console.ReadKey();
break;
}
else
{
Console.WriteLine($"❌ {authResult.Message}");
if (authResult.AttemptsRemaining > 0)
{
Console.WriteLine($"{authResult.AttemptsRemaining} attempts remaining.");
}
Console.WriteLine("Press any key to try again...");
Console.ReadKey();
}
}

// User menu after successful login
while (currentUser != null)
{
    Console.Clear();
    Console.WriteLine($"=== Welcome {currentUser.HolderName} ===");
    Console.WriteLine($"Balance: {currentUser.Balance} ");
    Console.WriteLine("=========================");
    Console.WriteLine("1. Transfer Money");
    Console.WriteLine("2. Show Transactions");
    Console.WriteLine("3. Exit");
    Console.WriteLine("=========================");
    Console.Write("Select option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            // Transfer Money
            Console.Clear();
            Console.WriteLine("=== Transfer Money ===");

            Console.Write("Destination Card Number: ");
            string destCardNumber = Console.ReadLine();

            Console.Write("Amount: ");
            if (!float.TryParse(Console.ReadLine(), out float amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                break;
            }

            var transferResult = transferService.Transfer(currentUser.CardNumber, destCardNumber, amount);

            if (transferResult.IsSuccess)
            {
                Console.WriteLine($"Transfer successful!");
                Console.WriteLine($"Transaction ID: {transferResult.TransactionId}");
                Console.WriteLine($"New Balance: {transferResult.NewBalance}");
                currentUser.Balance = transferResult.NewBalance;
            }
            else
            {
                Console.WriteLine($"Transfer failed: {transferResult.Message}");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;

        case "2":
    // Show Transactions
    Console.Clear();
    Console.WriteLine("=== Transaction History ===");

    var transactions = transferService.GetTransactions(currentUser.CardNumber);

    if (!transactions.Any())
    {
        Console.WriteLine("No transactions found.");
    }
    else
    {
        foreach (var transaction in transactions)
        {
            string type = transaction.SourceCardNumber == currentUser.CardNumber ? "SENT" : "RECEIVED";
            string otherCard = transaction.SourceCardNumber == currentUser.CardNumber ?
                transaction.DestinationCardNumber : transaction.SourceCardNumber;

            Console.WriteLine($"{type} | Card: {otherCard}");
            Console.WriteLine($"Amount: {transaction.Amount}  | Date: {transaction.TransactionDate}");
            Console.WriteLine($"Status: {(transaction.IsSuccessful ? "SUCCESS" : "FAILED")}");
            Console.WriteLine("────────────────────────────────");
        }
    }

    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
    break;

case "3":
    // Exit
    Console.WriteLine("Thank you for using our banking system!");
    return;

default:
    Console.WriteLine(" Invalid option!");
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey();
    break;
}
}