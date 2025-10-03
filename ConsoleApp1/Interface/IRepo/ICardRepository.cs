using ConsoleApp1.Entities;


namespace ConsoleApp1.Interface.IRepo
{
    public interface ICardRepository
    {
        Card GetByCardNumber(string cardNumber);
        void Update(Card card);
        void Add(Card card);
        bool SaveChanges();
    }
}
