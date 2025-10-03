
//using ConsoleApp1.Entities;
//using ConsoleApp1.Interface.IRepo;
//using ConsoleApp1.Interface.IService;
//using ConsoleApp1.Service;
//using System.Collections.Generic;
//using System.Linq;

//namespace ConsoleApp1.Service
//{
//    public class CardService : ICardService
//    {
//        private readonly ICardRepository _cardRepository;
//        private readonly Dictionary<string, int> _failedAttempts = new Dictionary<string, int>();

//        public CardService(ICardRepository cardRepository)
//        {
//            _cardRepository = cardRepository;
//        }

//        AuthenticationResult ICardService.AuthenticateUser(string cardNumber, string password)
//        {
//            // Validate card number format
//            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length != 16 || !cardNumber.All(char.IsDigit))
//            {
//                return new AuthenticationResult
//                {
//                    IsSuccess = false,
//                    Message = "Invalid card number format"
//                };
//            }

//            var card = _cardRepository.GetByCardNumber(cardNumber);

//            if (card == null)
//            {
//                return new AuthenticationResult
//                {
//                    IsSuccess = false,
//                    Message = "Card not found"
//                };
//            }

//            if (!card.IsActive)
//            {
//                return new AuthenticationResult
//                {
//                    IsSuccess = false,
//                    Message = "Card is blocked"
//                };
//            }

//            // Check failed attempts
//            if (!_failedAttempts.ContainsKey(cardNumber))
//            {
//                _failedAttempts[cardNumber] = 0;
//            }

//            if (card.Password != password)
//            {
//                _failedAttempts[cardNumber]++;
//                int attemptsRemaining = 3 - _failedAttempts[cardNumber];

//                if (_failedAttempts[cardNumber] >= 3)
//                {
//                    BlockCard(cardNumber);
//                    _failedAttempts.Remove(cardNumber);
//                    return new AuthenticationResult
//                    {
//                        IsSuccess = false,
//                        Message = "Card has been blocked due to too many failed attempts"
//                    };
//                }

//                return new AuthenticationResult
//                {
//                    IsSuccess = false,
//                    Message = $"Invalid password. {attemptsRemaining} attempts remaining",
//                    AttemptsRemaining = attemptsRemaining
//                };
//            }

//            // Successful authentication
//            _failedAttempts.Remove(cardNumber);
//            return new AuthenticationResult
//            {
//                IsSuccess = true,
//                Message = "Authentication successful"
//            };
//        }


//            void ICardService.BlockCard(string cardNumber)
//        {
//                var card = _cardRepository.GetByCardNumber(cardNumber);
//                if (card != null)
//                {
//                    card.IsActive = false;
//                    _cardRepository.Update(card);
//                    _cardRepository.SaveChanges();
//                }
//            }

//            Card ICardService.GetCardByNumber(string cardNumber)
//        {
//                return _cardRepository.GetByCardNumber(cardNumber);
//            }

//            bool ICardService.ValidateCard(string cardNumber)
//        {
//                if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length != 16 || !cardNumber.All(char.IsDigit))
//                    return false;

//                var card = _cardRepository.GetByCardNumber(cardNumber);
//                return card != null && card.IsActive;
//            }
//        }
//    }
//}
using ConsoleApp1.Entities;
using ConsoleApp1.Interface.IRepo;
using ConsoleApp1.Interface.IService;
using ConsoleApp1.Service;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1.Service
{
    public class CardService : ICardService
    {
        private readonly ICardRepository _cardRepository;
        private readonly Dictionary<string, int> _failedAttempts = new Dictionary<string, int>();

        public CardService(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        
        public AuthenticationResult AuthenticateUser(string cardNumber, string password)
        {
            // Validate card number format
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length != 16 ||!cardNumber.All(char.IsDigit))
            {
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Message = "Invalid card number format"
                };
            }

            var card = _cardRepository.GetByCardNumber(cardNumber);

            if (card == null)
            {
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Message = "Card not found"
                };
            }

            if (!card.IsActive)
            {
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Message = "Card is blocked"
                };
            }

            // Check failed attempts
            if (!_failedAttempts.ContainsKey(cardNumber))
            {
                _failedAttempts[cardNumber] = 0;
            }

            if (card.Password != password)
            {
                _failedAttempts[cardNumber]++;
                int attemptsRemaining = 3 - _failedAttempts[cardNumber];

                if (_failedAttempts[cardNumber] >= 3)
                {
                    BlockCard(cardNumber);
                    _failedAttempts.Remove(cardNumber);
                    return new AuthenticationResult
                    {
                        IsSuccess = false,
                        Message = "Card has been blocked due to too many failed attempts"
                    };
                }

                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Message = $"Invalid password. {attemptsRemaining} attempts remaining",
                    AttemptsRemaining = attemptsRemaining
                };
            }

            // Successful authentication
            _failedAttempts.Remove(cardNumber);
            return new AuthenticationResult
            {
                IsSuccess = true,
                Message = "Authentication successful",
                Card = card
            };
        }

        public void BlockCard(string cardNumber)
        {
            var card = _cardRepository.GetByCardNumber(cardNumber);
            if (card != null)
            {
                card.IsActive = false;
                _cardRepository.Update(card);
                _cardRepository.SaveChanges();
            }
        }

        public Card GetCardByNumber(string cardNumber)
        {
            return _cardRepository.GetByCardNumber(cardNumber);
        }

        public bool ValidateCard(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length != 16 || !cardNumber.All(char.IsDigit))
                return false;

            var card = _cardRepository.GetByCardNumber(cardNumber);
            return card != null && card.IsActive;
        }

        // اضافه کردن متد گمشده
        public void ResetFailedAttempts(string cardNumber)
        {
            if (_failedAttempts.ContainsKey(cardNumber))
            {
                _failedAttempts.Remove(cardNumber);
            }
        }
    }
}
