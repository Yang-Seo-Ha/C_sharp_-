using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    internal static class IF
    {
        static Random rand = new Random();
        public static bool CoinGame(bool guess )
        {
            int n = rand.Next(0, 2);
            bool coin = (n % 2 == 1);
           

            return guess == coin;

        }
    }
}
