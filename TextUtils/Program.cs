using System.Text;

namespace TextUtils;
{
    class Program
    {
        public static int a(string t)
        {
            if (string.IsNullOrEmpty(t)) return 0;
            int c = 0;
            bool p = false;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == ' ' || t[i] == '\t' || t[i] == '\n')
                {
                    if (!p) c++;
                    p = true;
                }
                else
                {
                    p = false;
                }
            }

            if (!p) c++;
            return c;
        }

        public static string b(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            var w = t.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            string m = "";
            foreach (var ww in w)
            {
                if (ww.Length > m.Length) m = ww;
            }

            return m;
        }

        public static Dictionary<char, int> c(string t)
        {
            var d = new Dictionary<char, int>();
            foreach (char ch in t)
            {
                if (d.ContainsKey(ch)) d[ch]++;
                else d[ch] = 1;
            }

            return d;
        }

        public static string d(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            StringBuilder r = new StringBuilder();
            bool p = false;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == ' ')
                {
                    if (!p)
                    {
                        r.Append(t[i]);
                        p = true;
                    }
                }
                else
                {
                    r.Append(t[i]);
                    p = false;
                }
            }

            return r.ToString().Trim();
        }

        public static string e(string t, int x)
        {
            if (x == 1) return t.ToUpper();
            else if (x == 2) return t.ToLower();
            else return t;
        }

        public static string f(string t, int l = 80)
        {
            if (string.IsNullOrEmpty(t)) return "";

            var w = t.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var lines = new List<string>();
            var currentLine = new List<string>();
            int currentLength = 0;

            foreach (var word in w)
            {
                if (currentLength + word.Length + currentLine.Count <= l)
                {
                    currentLine.Add(word);
                    currentLength += word.Length;
                }
                else
                {
                    if (currentLine.Count > 0)
                    {
                        lines.Add(string.Join(" ", currentLine));
                    }

                    currentLine = new List<string> { word };
                    currentLength = word.Length;
                }
            }

            if (currentLine.Count > 0)
            {
                lines.Add(string.Join(" ", currentLine));
            }

            var result = new List<string>();
            foreach (var line in lines)
            {
                var words = line.Split(' ');
                if (words.Length == 1)
                {
                    result.Add(words[0]);
                }
                else
                {
                    int totalSpaces = l - words.Sum(w => w.Length);
                    int spaceBetween = totalSpaces / (words.Length - 1);
                    int extraSpaces = totalSpaces % (words.Length - 1);

                    StringBuilder alignedLine = new StringBuilder(words[0]);
                    for (int i = 1; i < words.Length; i++)
                    {
                        int spaces = spaceBetween + (i <= extraSpaces ? 1 : 0);
                        alignedLine.Append(new string(' ', spaces));
                        alignedLine.Append(words[i]);
                    }

                    result.Add(alignedLine.ToString());
                }
            }

            return string.Join("\n", result);
        }

        public static object DoEverything(string text, int operation, int param = 0)
        {
            switch (operation)
            {
                case 1: return a(text);
                case 2: return b(text);
                case 3: return c(text);
                case 4: return d(text);
                case 5: return e(text, param);
                case 6: return f(text, param);
                default: return "Неверная операция";
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Устаревшая система TextUtils ===");

            string sampleText =
                "Это   пример   текста   с   лишними   пробелами   и   разными   словами   разной   длины";

            int wordCount = a(sampleText);
            string longestWord = b(sampleText);
            var charFrequency = c(sampleText);
            string cleanedText = d(sampleText);
            string upperText = e(sampleText, 1);

            Console.WriteLine($"Текст: {sampleText}");
            Console.WriteLine($"Слов: {wordCount}");
            Console.WriteLine($"Самое длинное слово: {longestWord}");
            Console.WriteLine("Частота символов:");
            foreach (var kvp in charFrequency)
            {
                if (kvp.Value > 1)
                {
                    Console.WriteLine($"  '{kvp.Key}': {kvp.Value}");
                }
            }

            Console.WriteLine($"Очищенный текст: {cleanedText}");
            Console.WriteLine($"В верхнем регистре: {upperText}");

            string lorem =
                "Это длинный текст который нужно выровнять по ширине чтобы он выглядел красиво и аккуратно на экране";
            string aligned = f(lorem, 50);
            Console.WriteLine("\nВыровненный текст:");
            Console.WriteLine(aligned);

            Console.WriteLine($"\nЧерез DoEverything: {DoEverything(sampleText, 1)}");

            Console.ReadLine();
        }
    }
}
