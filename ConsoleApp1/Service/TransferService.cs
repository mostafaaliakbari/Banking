////using ConsoleApp1.Entities;
////using ConsoleApp1.Interface.IRepo;
////using ConsoleApp1.Interface.IService;
////using ConsoleApp1.Service;
////using System;
////using System.Collections.Generic;


////namespace ConsoleApp1.Service
////{
////    public class TransferService : ITransferService
////    {
////        private readonly ICardRepository _cardRepository;
////        private readonly ITransactionRepository _transactionRepository;
////        private readonly ICardService _cardService;

////        public TransferService(
////            ICardRepository cardRepository,
////            ITransactionRepository transactionRepository,
////            ICardService cardService)
////        {
////            _cardRepository = cardRepository;
////            _transactionRepository = transactionRepository;
////            _cardService = cardService;
////        }

////        public TransferResult Transfer(string sourceCardNumber, string destinationCardNumber, float amount)
////        {
////            // Input validation
////            if (amount <= 0)
////            {
////                return new TransferResult
////                {
////                    IsSuccess = false,
////                    Message = "Amount must be greater than zero"
////                };
////            }

////            // Validate card numbers
////            if (!_cardService.ValidateCard(sourceCardNumber))
////            {
////                return new TransferResult
////                {
////                    IsSuccess = false,
////                    Message = "Invalid source card number"
////                };
////            }

////            if (!_cardService.ValidateCard(destinationCardNumber))
////            {
////                return new TransferResult
////                {
////                    IsSuccess = false,
////                    Message = "Invalid destination card number"
////                };
////            }

////            if (sourceCardNumber == destinationCardNumber)
////            {
////                return new TransferResult
////                {
////                    IsSuccess = false,
////                    Message = "Source and destination cards cannot be the same"
////                };
////            }

////            // Get cards
////            var sourceCard = _cardRepository.GetByCardNumber(sourceCardNumber);
////            var destinationCard = _cardRepository.GetByCardNumber(destinationCardNumber);

////            // Check balance
////            if (sourceCard.Balance < amount)
////            {
////                return new TransferResult
////                {
////                    IsSuccess = false,
////                    Message = "Insufficient balance"
////                };
////            }

////            try
////            {
////                // Perform transfer
////                sourceCard.Balance -= amount;
////                destinationCard.Balance += amount;

////                // Update cards
////                _cardRepository.Update(sourceCard);
////                _cardRepository.Update(destinationCard);

////                // Create transaction record
////                var transaction = new Transaction
////                {
////                    SourceCardNumber = sourceCardNumber,
////                    DestinationCardNumber = destinationCardNumber,
////                    Amount = amount,
////                    TransactionDate = DateTime.Now,
////                    IsSuccessful = true
////                };

////                _transactionRepository.Add(transaction);

////                // Save all changes
////                bool cardsSaved = _cardRepository.SaveChanges();
////                bool transactionSaved = _transactionRepository.SaveChanges();

////                if (cardsSaved && transactionSaved)
////                {
////                    return new TransferResult
////                    {
////                        IsSuccess = true,
////                        Message = "Transfer completed successfully",
////                        TransactionId = transaction.TransactionId
////                    };
////                }
////                else
////                {
////                    return new TransferResult
////                    {
////                        IsSuccess = false,
////                        Message = "Failed to save transaction"
////                    };
////                }
////            }
////            catch (Exception ex)
////            {
////                // Create failed transaction record
////                var failedTransaction = new Transaction
////                {
////                    SourceCardNumber = sourceCardNumber,
////                    DestinationCardNumber = destinationCardNumber,
////                    Amount = amount,
////                    TransactionDate = DateTime.Now,
////                    IsSuccessful = false
////                };

////                _transactionRepository.Add(failedTransaction);
////                _transactionRepository.SaveChanges();

////                return new TransferResult
////                {
////                    IsSuccess = false,
////                    Message = $"Transfer failed: {ex.Message}"
////                };
////            }
////        }

////        public List<Transaction> GetTransactions(string cardNumber)
////        {
////            if (!_cardService.ValidateCard(cardNumber))
////                return new List<Transaction>();

////            return _transactionRepository.GetByCardNumber(cardNumber);
////        }
////    }
////}
//using ConsoleApp1.Interface.IRepo;
//using ConsoleApp1.Interface.IService;
//using ConsoleApp1.Entities;
//using System;
//using System.Collections.Generic;

//namespace ConsoleApp1.Service
//{
//    public class TransferService : ITransferService
//    {
//        private readonly ICardRepository _cardRepository;
//        private readonly ITransactionRepository _transactionRepository;
//        private readonly ICardService _cardService;

//        public TransferService(
//            ICardRepository cardRepository,
//            ITransactionRepository transactionRepository,
//            ICardService cardService)
//        {
//            _cardRepository = cardRepository;
//            _transactionRepository = transactionRepository;
//            _cardService = cardService;
//        }

//        public TransferResult Transfer(string sourceCardNumber, string destinationCardNumber, float amount)
//        {
//            // Input validation
//            if (amount <= 0)
//            {
//                return new TransferResult
//                {
//                    IsSuccess = false,
//                    Message = "Amount must be greater than zero"
//                };
//            }

//            // Validate card numbers
//            if (!_cardService.ValidateCard(sourceCardNumber))
//            {
//                return new TransferResult
//                {
//                    IsSuccess = false,
//                    Message = "Invalid source card number"
//                };
//            }

//            if (!_cardService.ValidateCard(destinationCardNumber))
//            {
//                return new TransferResult
//                {
//                    IsSuccess = false,
//                    Message = "Invalid destination card number"
//                };
//            }

//            if (sourceCardNumber == destinationCardNumber)
//            {
//                return new TransferResult
//                {
//                    IsSuccess = false,
//                    Message = "Source and destination cards cannot be the same"
//                };
//            }

//            // Get cards
//            var sourceCard = _cardRepository.GetByCardNumber(sourceCardNumber);
//            var destinationCard = _cardRepository.GetByCardNumber(destinationCardNumber);

//            // Check balance
//            if (sourceCard.Balance < amount)
//            {
//                return new TransferResult
//                {
//                    IsSuccess = false,
//                    Message = "Insufficient balance"
//                };
//            }

//            try
//            {
//                // Perform transfer
//                sourceCard.Balance -= amount;
//                destinationCard.Balance += amount;

//                // Update cards
//                _cardRepository.Update(sourceCard);
//                _cardRepository.Update(destinationCard);

//                // Create transaction record
//                var transaction = new Transaction
//                {
//                    SourceCardNumber = sourceCardNumber,
//                    DestinationCardNumber = destinationCardNumber,
//                    Amount = amount,
//                    TransactionDate = DateTime.Now,
//                    IsSuccessful = true
//                };

//                _transactionRepository.Add(transaction);

//                // Save all changes
//                bool cardsSaved = _cardRepository.SaveChanges();
//                bool transactionSaved = _transactionRepository.SaveChanges();

//                if (cardsSaved && transactionSaved)
//                {
//                    return new TransferResult
//                    {
//                        IsSuccess = true,
//                        Message = "Transfer completed successfully",
//                        TransactionId = transaction.TransactionId,
//                        NewBalance = sourceCard.Balance
//                    };
//                }







using ConsoleApp1.Entities;
using ConsoleApp1.Interface.IRepo;
using ConsoleApp1.Interface.IService;
using ConsoleApp1.Service;
using System;
using System.Collections.Generic;

namespace ConsoleApp1.Service
{
    public class TransferService : ITransferService
    {
        private readonly ICardRepository _cardRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ICardService _cardService;

        public TransferService(
            ICardRepository cardRepository,
            ITransactionRepository transactionRepository,
            ICardService cardService)
        {
            _cardRepository = cardRepository;
            _transactionRepository = transactionRepository;
            _cardService = cardService;
        }

        public TransferResult Transfer(string sourceCardNumber, string destinationCardNumber, float amount)
        {
            // Input validation
            if (amount <= 0)
            {
                return new TransferResult
                {
                    IsSuccess = false,
                    Message = "Amount must be greater than zero"
                };
            }

            // Validate card numbers
            if (!_cardService.ValidateCard(sourceCardNumber))
            {
                return new TransferResult
                {
                    IsSuccess = false,
                    Message = "Invalid source card number"
                };
            }

            if (!_cardService.ValidateCard(destinationCardNumber))
            {
                return new TransferResult
                {
                    IsSuccess = false,
                    Message = "Invalid destination card number"
                };
            }

            if (sourceCardNumber == destinationCardNumber)
            {
                return new TransferResult
                {
                    IsSuccess = false,
                    Message = "Source and destination cards cannot be the same"
                };
            }

            // Get cards
            var sourceCard = _cardRepository.GetByCardNumber(sourceCardNumber);
            var destinationCard = _cardRepository.GetByCardNumber(destinationCardNumber);

            // Check balance
            if (sourceCard.Balance < amount)
            {
                return new TransferResult
                {
                    IsSuccess = false,
                    Message = "Insufficient balance"
                };
            }

            try
            {
                // Perform transfer
                sourceCard.Balance -= amount;
                destinationCard.Balance += amount;

                // Update cards
                _cardRepository.Update(sourceCard);
                _cardRepository.Update(destinationCard);

                // Create transaction record
                var transaction = new Transaction
                {
                    SourceCardNumber = sourceCardNumber,
                    DestinationCardNumber = destinationCardNumber,
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    IsSuccessful = true
                };

                _transactionRepository.Add(transaction);

                // Save all changes
                bool cardsSaved = _cardRepository.SaveChanges();
                bool transactionSaved = _transactionRepository.SaveChanges();

                if (cardsSaved && transactionSaved)
                {
                    return new TransferResult
                    {
                        IsSuccess = true,
                        Message = "Transfer completed successfully",
                        TransactionId = transaction.TransactionId,
                        NewBalance = sourceCard.Balance
                    };
                }
                else
                {
                    return new TransferResult
                    {
                        IsSuccess = false,
                        Message = "Failed to save transaction"
                    };
                }
            }
            catch (Exception ex)
            {
                // Create failed transaction record
                var failedTransaction = new Transaction
                {
                    SourceCardNumber = sourceCardNumber,
                    DestinationCardNumber = destinationCardNumber,
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    IsSuccessful = false
                };

                _transactionRepository.Add(failedTransaction);
                _transactionRepository.SaveChanges();

                return new TransferResult
                {
                    IsSuccess = false,
                    Message = $"Transfer failed: {ex.Message}"
                };
            }
        }

        // اضافه کردن متد گمشده GetTransactions
        public List<Transaction> GetTransactions(string cardNumber)
        {
            if (!_cardService.ValidateCard(cardNumber))
                return new List<Transaction>();

            return _transactionRepository.GetByCardNumber(cardNumber);
        }

        // اضافه کردن متد گمشده GetBalance
        public float GetBalance(string cardNumber)
        {
            var card = _cardRepository.GetByCardNumber(cardNumber);
            return card?.Balance ?? 0;
        }
    }
}
