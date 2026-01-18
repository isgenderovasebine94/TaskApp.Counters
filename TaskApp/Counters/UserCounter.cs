using System;

namespace TaskApp.Counters
{
    public static class UserCounter
    {
        
        public static int TotalUsers { get; private set; }

        public static void RegisterUser()
        {
            TotalUsers++;
        }

        public static void ShowCount()
        {
            Console.WriteLine("Umumi user sayi: " + TotalUsers);
        }
    }
}

