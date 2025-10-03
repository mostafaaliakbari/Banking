//using ConsoleApp1.Entities;
////using Microsoft.Identity.Client;
//using ConsoleApp1.Service; //new



//namespace ConsoleApp1.Interface.IService
//{
//    public interface ICardService
//    {
//        Card GetCardByNumber(string cardNumber);
//        AuthenticationResult AuthenticateUser(string cardNumber, string password);
//        void BlockCard(string cardNumber);
//        bool ValidateCard(string cardNumber);
//        void ResetFailedAttempts(string cardNumber);
//    }
//}
using ConsoleApp1.Entities;
using ConsoleApp1.Service;

namespace ConsoleApp1.Interface.IService
{
    public interface ICardService
    {
        Card GetCardByNumber(string cardNumber);
        AuthenticationResult AuthenticateUser(string cardNumber, string password);
        void BlockCard(string cardNumber);
        bool ValidateCard(string cardNumber);
        void ResetFailedAttempts(string cardNumber);
    }
}