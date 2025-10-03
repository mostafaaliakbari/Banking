//using System;
//using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        [StringLength(16, MinimumLength = 16)]
        public string SourceCardNumber { get; set; }

        [Required]
        [StringLength(16, MinimumLength = 16)]
        public string DestinationCardNumber { get; set; }

        public float Amount { get; set; }

        public DateTime TransactionDate { get; set; }

        public bool IsSuccessful { get; set; }
    }
}
