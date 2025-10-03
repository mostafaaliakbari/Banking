using ConsoleApp1.Entities;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;


namespace ConsoleApp1.Service
{
    public class AuthenticationResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int AttemptsRemaining { get; set; } = 3;
        public Card Card { get; set; }
    }
}
