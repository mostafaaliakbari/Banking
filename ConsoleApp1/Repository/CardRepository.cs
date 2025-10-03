//using ConsoleApp1.Entities;
//using ConsoleApp1.inferastructure;
//using ConsoleApp1.Interface.IRepo;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.Generic;
//using System.Linq;
using ConsoleApp1.Entities;
using ConsoleApp1.inferastructure;
using ConsoleApp1.Interface.IRepo;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ConsoleApp1.Repository
{
    public class CardRepository : ICardRepository
    {
        private readonly AppDbContext _context;

        public CardRepository(AppDbContext context)
        {
            _context = context;
        }

        public Card GetByCardNumber(string cardNumber)
        {
            return _context.Cards
                .FirstOrDefault(c => c.CardNumber == cardNumber);
        }

        public void Update(Card card)
        {
            _context.Cards.Update(card);
        }

        public void Add(Card card)
        {
            _context.Cards.Add(card);
        }

        public bool SaveChanges()
        {
            return _context.SaveChanges() > 0;
        }
    }
}
