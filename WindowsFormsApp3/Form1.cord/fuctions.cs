using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp3
{
    internal static class MyFunctions
    {
        //int 두 개 받은 뒤 몫과 나머지 리턴
        public static int[] DivideInts(int x, int y)
        {
            int[] result = new int[2];

            result[0] = x / y;
            result[1] = x % y;

            return result;
        }
    }
}
