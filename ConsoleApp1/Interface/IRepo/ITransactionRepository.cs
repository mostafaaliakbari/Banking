using ConsoleApp1.Entities;

namespace ConsoleApp1.Interface.IRepo
{
    public interface ITransactionRepository
    {
        void Add(Transaction transaction);
        List<Transaction> GetByCardNumber(string cardNumber);
        bool SaveChanges();
    }
}
