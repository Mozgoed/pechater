using System;
using System.Text;
using System.Text.RegularExpressions;

namespace pechater
{
    internal static class JavaScriptBase64
    {
        internal static string Btoa(string input)
        {
            var bytes = new byte[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] > byte.MaxValue)
                {
                    throw new FormatException("Допустимы только символы от U+0000 до U+00FF.");
                }

                bytes[i] = (byte)input[i];
            }

            return Convert.ToBase64String(bytes);
        }

        internal static string Atob(string input)
        {
            return Encoding.GetEncoding(28591).GetString(DecodeBytes(input));
        }

        internal static byte[] DecodeBytes(string input)
        {
            string base64 = Regex.Replace(input, "[ \t\n\f\r]", string.Empty);
            int remainder = base64.Length % 4;
            if (remainder != 0)
            {
                // A final group may omit padding entirely, but partial padding is invalid.
                if (remainder == 1 || base64.IndexOf('=') >= 0)
                {
                    throw new FormatException("Некорректная строка Base64.");
                }

                base64 = base64.PadRight(base64.Length + 4 - remainder, '=');
            }

            return Convert.FromBase64String(base64);
        }
    }
}
