using System.Text;

class StringCompression
{
    static void Main()
    {
        RunUnitTests();
        
        Console.WriteLine("Для выхода ввести exit");
        
        while (true)
        {
            Console.Write("Ввод:");
            string? input = Console.ReadLine();
            if (input?.ToLower() == "exit" || input is null) break;
            if (input.IndexOfAny("0123456789".ToCharArray()) == -1)
            {
                string compressed = Compress(input);
                Console.WriteLine($"Сжато: {compressed}");
            }
            else
            {
                string decompressed = Decompress(input);
                Console.WriteLine($"Распаковано: {decompressed}");
            }
        }
    }
    
    static string Compress(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        
        var compressed = new StringBuilder();
        int count = 1;
        
        for (int i = 1; i <= input.Length; i++)
        {
            if (i < input.Length && input[i] == input[i - 1])
            {
                count++;
            }
            else
            {
                compressed.Append(input[i - 1]);
                if (count > 1) compressed.Append(count);
                count = 1;
            }
        }
        
        return compressed.ToString();
    }
    
    static string Decompress(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        
        var decompressed = new StringBuilder();
        int i = 0;
        
        while (i < input.Length)
        {
            char c = input[i++];
            int count = 0;
            
            while (i < input.Length && char.IsDigit(input[i]))
            {
                count = count * 10 + (input[i++] - '0');
            }
            decompressed.Append(new string(c, count == 0 ? 1 : count));
        }
        
        return decompressed.ToString();
    }
    static void RunUnitTests()
    {
        Console.WriteLine("Unit tests");
        var tests = new (string input, string expected, string type)[]
        {
            ("aaabbcccc", "a3b2c4", "compress"),
            ("abcd", "abcd", "compress"),
            ("aabbaa", "a2b2a2", "compress"),
            ("a", "a", "compress"),
            ("", "", "compress"),
            ("aaaaaaaaaa", "a10", "compress"),
            ("aaabbbcccaaa", "a3b3c3a3", "compress"),
            ("aaaaaaaaaaaaaa", "a14", "compress"),
            (new string('a', 100), "a100", "compress"),
            ("a3b2c4", "aaabbcccc", "decompress"),
            ("abcd", "abcd", "decompress"),
            ("a10b20c30", new string('a', 10) + new string('b', 20) + new string('c', 30), "decompress"),
            ("aaabbbcccdddeeefff","", "fullcycle")
        };
        foreach (var (input, expected, type) in tests)
        {
            bool ok = type switch
            {
                "compress" => Compress(input) == expected,
                "decompress" => Decompress(input) == expected,
                "fullcycle" => Decompress(Compress(input)) == input,
                _ => false
            };
            Console.WriteLine($"{(ok ? "ok" : "error")} {type}: \"{input}\" -> " +
                            $"\"{(type == "fullcycle" ? Compress(input) : expected)}\"");
        }
    }
}