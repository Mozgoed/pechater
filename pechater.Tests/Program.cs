using System;
using System.Collections.Generic;
using System.Text;

namespace pechater.Tests
{
    class Program
    {
        static int passed = 0;
        static int failed = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Running pechater Tests ===\n");
            
            RunKeyboardLayoutTests();
            RunBase64Tests();
            
            Console.WriteLine("\n=== Test Summary ===");
            Console.WriteLine("Passed: " + passed);
            Console.WriteLine("Failed: " + failed);
            Console.WriteLine("Total:  " + (passed + failed));
            
            if (failed > 0)
            {
                Console.WriteLine("\nSOME TESTS FAILED!");
                Environment.ExitCode = 1;
            }
            else
            {
                Console.WriteLine("\nALL TESTS PASSED!");
            }
            
        }

        static void RunKeyboardLayoutTests()
        {
            Console.WriteLine("--- Keyboard Layout Tests ---");
            
            var ruToEn = new pechater.keys(pechater.Lang.ru);
            var enToRu = new pechater.keys(pechater.Lang.en);
            
            // Basic letters
            Assert("RuToEn: й -> q", ruToEn.getChar('й', pechater.Lang.en), 'q');
            Assert("RuToEn: ц -> w", ruToEn.getChar('ц', pechater.Lang.en), 'w');
            Assert("RuToEn: у -> e", ruToEn.getChar('у', pechater.Lang.en), 'e');
            Assert("RuToEn: к -> r", ruToEn.getChar('к', pechater.Lang.en), 'r');
            Assert("RuToEn: е -> t", ruToEn.getChar('е', pechater.Lang.en), 't');
            Assert("RuToEn: н -> y", ruToEn.getChar('н', pechater.Lang.en), 'y');
            Assert("RuToEn: г -> u", ruToEn.getChar('г', pechater.Lang.en), 'u');
            Assert("RuToEn: ш -> i", ruToEn.getChar('ш', pechater.Lang.en), 'i');
            Assert("RuToEn: щ -> o", ruToEn.getChar('щ', pechater.Lang.en), 'o');
            Assert("RuToEn: з -> p", ruToEn.getChar('з', pechater.Lang.en), 'p');
            Assert("RuToEn: х -> [", ruToEn.getChar('х', pechater.Lang.en), '[');
            Assert("RuToEn: ъ -> ]", ruToEn.getChar('ъ', pechater.Lang.en), ']');
            Assert("RuToEn: ф -> a", ruToEn.getChar('ф', pechater.Lang.en), 'a');
            Assert("RuToEn: ы -> s", ruToEn.getChar('ы', pechater.Lang.en), 's');
            Assert("RuToEn: в -> d", ruToEn.getChar('в', pechater.Lang.en), 'd');
            Assert("RuToEn: а -> f", ruToEn.getChar('а', pechater.Lang.en), 'f');
            Assert("RuToEn: п -> g", ruToEn.getChar('п', pechater.Lang.en), 'g');
            Assert("RuToEn: р -> h", ruToEn.getChar('р', pechater.Lang.en), 'h');
            Assert("RuToEn: о -> j", ruToEn.getChar('о', pechater.Lang.en), 'j');
            Assert("RuToEn: л -> k", ruToEn.getChar('л', pechater.Lang.en), 'k');
            Assert("RuToEn: д -> l", ruToEn.getChar('д', pechater.Lang.en), 'l');
            Assert("RuToEn: ж -> ;", ruToEn.getChar('ж', pechater.Lang.en), ';');
            Assert("RuToEn: э -> '", ruToEn.getChar('э', pechater.Lang.en), '\'');
            Assert("RuToEn: я -> z", ruToEn.getChar('я', pechater.Lang.en), 'z');
            Assert("RuToEn: ч -> x", ruToEn.getChar('ч', pechater.Lang.en), 'x');
            Assert("RuToEn: с -> c", ruToEn.getChar('с', pechater.Lang.en), 'c');
            Assert("RuToEn: м -> v", ruToEn.getChar('м', pechater.Lang.en), 'v');
            Assert("RuToEn: и -> b", ruToEn.getChar('и', pechater.Lang.en), 'b');
            Assert("RuToEn: т -> n", ruToEn.getChar('т', pechater.Lang.en), 'n');
            Assert("RuToEn: ь -> m", ruToEn.getChar('ь', pechater.Lang.en), 'm');
            Assert("RuToEn: б -> ,", ruToEn.getChar('б', pechater.Lang.en), ',');
            Assert("RuToEn: ю -> .", ruToEn.getChar('ю', pechater.Lang.en), '.');
            Assert("RuToEn: . -> /", ruToEn.getChar('.', pechater.Lang.en), '/');
            
            // Uppercase
            Assert("RuToEn: Й -> Q", ruToEn.getChar('Й', pechater.Lang.en), 'Q');
            Assert("RuToEn: Ц -> W", ruToEn.getChar('Ц', pechater.Lang.en), 'W');
            Assert("RuToEn: Ф -> A", ruToEn.getChar('Ф', pechater.Lang.en), 'A');
            
            // Special chars
            Assert("RuToEn: ё -> `", ruToEn.getChar('ё', pechater.Lang.en), '`');
            Assert("RuToEn: Ё -> ~", ruToEn.getChar('Ё', pechater.Lang.en), '~');
            Assert("RuToEn: № -> #", ruToEn.getChar('№', pechater.Lang.en), '#');
            
            // Non-cyrillic returns as-is
            Assert("RuToEn: 1 -> 1", ruToEn.getChar('1', pechater.Lang.en), '1');
            Assert("RuToEn: @ -> @", ruToEn.getChar('@', pechater.Lang.en), '@');
            Assert("RuToEn: space -> space", ruToEn.getChar(' ', pechater.Lang.en), ' ');
            
            // En to Ru
            Assert("EnToRu: q -> й", enToRu.getChar('q', pechater.Lang.ru), 'й');
            Assert("EnToRu: w -> ц", enToRu.getChar('w', pechater.Lang.ru), 'ц');
            Assert("EnToRu: a -> ф", enToRu.getChar('a', pechater.Lang.ru), 'ф');
            Assert("EnToRu: z -> я", enToRu.getChar('z', pechater.Lang.ru), 'я');
            
            // Round-trip Ru->En->Ru
            string originalRu = "привет мир";
            string converted = "";
            foreach (char c in originalRu) converted += ruToEn.getChar(c, pechater.Lang.en);
            string back = "";
            foreach (char c in converted) back += enToRu.getChar(c, pechater.Lang.ru);
            Assert("RoundTrip Ru->En->Ru", back, originalRu);
            
            // Round-trip En->Ru->En
            string originalEn = "hello world";
            converted = "";
            foreach (char c in originalEn) converted += enToRu.getChar(c, pechater.Lang.ru);
            back = "";
            foreach (char c in converted) back += ruToEn.getChar(c, pechater.Lang.en);
            Assert("RoundTrip En->Ru->En", back, originalEn);
        }

        static void RunBase64Tests()
        {
            Console.WriteLine("\n--- Base64 Tests ---");
            Assert("btoa Latin-1", JavaScriptBase64.Btoa("ÿ"), "/w==");
            Assert("atob unpadded", JavaScriptBase64.Atob("/w"), "ÿ");
            Assert("atob whitespace", JavaScriptBase64.Atob("Y Q==\n"), "a");
            try
            {
                JavaScriptBase64.Btoa("Я");
                AssertFail("btoa should reject non-Latin-1 characters");
            }
            catch (FormatException)
            {
                AssertPass("btoa rejects non-Latin-1 characters");
            }
            
            // Simple string
            string input = "Hello World";
            string encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
            string decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            Assert("ToBase64: Hello World", encoded, "SGVsbG8gV29ybGQ=");
            Assert("FromBase64: Hello World", decoded, "Hello World");
            Assert("RoundTrip: Hello World", decoded, input);
            
            // Cyrillic
            input = "Привет мир";
            encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            Assert("ToBase64: Cyrillic", encoded, "0J/RgNC40LLQtdGCINC80LjRgA==");
            Assert("FromBase64: Cyrillic", decoded, "Привет мир");
            Assert("RoundTrip: Cyrillic", decoded, input);
            
            // Empty string
            input = "";
            encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            Assert("ToBase64: Empty", encoded, "");
            Assert("FromBase64: Empty", decoded, "");
            Assert("RoundTrip: Empty", decoded, input);
            
            // Special chars
            input = "\n\t\r\"\'\\";
            encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            Assert("RoundTrip: Special chars", decoded, input);
            
            // Long string
            input = new string('A', 10000);
            encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            Assert("RoundTrip: Long string (10k)", decoded, input);
            AssertTrue("Encoded longer than original", encoded.Length > input.Length);
            
            // Invalid base64 throws
            try
            {
                JavaScriptBase64.DecodeBytes("This is not valid base64!!!");
                AssertFail("Invalid Base64 should throw FormatException");
            }
            catch (FormatException)
            {
                AssertPass("Invalid Base64 throws FormatException");
            }
        }

        static void Assert(string name, object actual, object expected)
        {
            if (Equals(actual, expected))
            {
                Console.WriteLine("  [PASS] " + name);
                passed++;
            }
            else
            {
                Console.WriteLine("  [FAIL] " + name + ": expected '" + expected + "', got '" + actual + "'");
                failed++;
            }
        }

        static void AssertTrue(string name, bool condition)
        {
            if (condition)
            {
                Console.WriteLine("  [PASS] " + name);
                passed++;
            }
            else
            {
                Console.WriteLine("  [FAIL] " + name + ": expected true");
                failed++;
            }
        }

        static void AssertPass(string name)
        {
            Console.WriteLine("  [PASS] " + name);
            passed++;
        }

        static void AssertFail(string name)
        {
            Console.WriteLine("  [FAIL] " + name);
            failed++;
        }
    }
}

