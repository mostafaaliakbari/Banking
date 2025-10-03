//using System;
//using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace ConsoleApp1.Entities
{
    public class Card
    {
        [Key]
        [StringLength(16, MinimumLength = 16)]
        public string CardNumber { get; set; }

        [Required]
        public string HolderName { get; set; }

        public float Balance { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public string Password { get; set; }
    }
}
