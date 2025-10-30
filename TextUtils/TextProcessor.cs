namespace TextUtils;
{
    public class TextProcessor
    {
        private int maxLineLength = 80;
        private int minWordLength = 3;

        public void ProcessText(string inputFile, string outputFile, int operation, bool saveToDb = false,
            bool sendEmail = false)
        {
            string text = File.ReadAllText(inputFile);

            string result;
            if (operation == 1) result = text.ToUpper();
            else if (operation == 2) result = text.ToLower();
            else result = text;

            File.WriteAllText(outputFile, result);

            if (saveToDb)
            {
                Console.WriteLine("Сохранинение в БД");
            }

            if (sendEmail)
            {
                Console.WriteLine("Email отправлен");
            }

            Log($"Обработано {inputFile} -> {outputFile}");
        }

        public int CountWords(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            return text.Split(' ').Length;
        }

        public int CountWords2(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            return text.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public string TransformText(string text, string operation)
        {
            if (operation == "upper") return text.ToUpper();
            else if (operation == "lower") return text.ToLower();
            else if (operation == "trim") return text.Trim();
            else return text;
        }

        private void Log(string message)
        {
            Console.WriteLine($"[LOG] {DateTime.Now}: {message}");
        }
    }
}  