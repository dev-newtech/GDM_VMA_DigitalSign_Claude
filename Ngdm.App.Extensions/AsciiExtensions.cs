using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    public static class AsciiExtensions
    {

        public static int ToAsciiCode(this string nValue)
        {
            char[] chars = nValue.ToCharArray();
            int nbBytes = System.Text.Encoding.UTF8.GetByteCount(chars);
            if (nbBytes == 1)
            {
                Byte byteVal = System.Text.Encoding.UTF8.GetBytes(chars)[0];
                return Convert.ToInt32(byteVal.ToString());
            }
            else
                return 0;

        }
        public static string ToAsciiChar(this int nValue)
        {
            char character = (char)nValue;
            return character.ToString();

        }
      
    }
}
