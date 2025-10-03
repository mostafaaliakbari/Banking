//using ConsoleApp1.Service;
//using ConsoleApp1.Entities;



//namespace ConsoleApp1.Interface.IService
//{
//    public interface ITransferService
//    {
//        TransferResult Transfer(string sourceCardNumber, string destinationCardNumber, float amount);
//        List<Transaction> GetTransactions(string cardNumber);
//        float GetBalance(string cardNumber);
//    }
//}

using ConsoleApp1.Entities;
using ConsoleApp1.Service;
using System.Collections.Generic;

namespace ConsoleApp1.Interface.IService
{
    public interface ITransferService
    {
        TransferResult Transfer(string sourceCardNumber, string destinationCardNumber, float amount);
        List<Transaction> GetTransactions(string cardNumber);
        float GetBalance(string cardNumber);
    }
}
