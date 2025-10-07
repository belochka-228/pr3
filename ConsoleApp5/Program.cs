using System;
using System.Collections.Generic;

namespace TextAnalyzer
{
    class Program
    {
        // Список для хранения статистики всех текстов
        static List<TextStats> allStats = new List<TextStats>();

        // Словарь с русскими союзами (для продвинутой части)
        static string[] conjunctions = { "и", "а", "но", "или", "да", "либо", "ни", "не", "что", "чтобы" };

        static void Main(string[] args)
        {
            Console.WriteLine("Практическая работа 3 - Анализатор текста");
            Console.WriteLine("==========================================");

            // Главный цикл программы
            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                // Обработка выбора пользователя
                if (choice == "1")
                {
                    AnalyzeText();
                }
                else if (choice == "2")
                {
                    ShowAllStats(); //анализ статистики
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Выход из программы...");
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный выбор! Попробуйте снова.");
                }
            }
        }

        // Показ главного меню
        static void ShowMenu()
        {
            Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1 - Анализ нового текста");
            Console.WriteLine("2 - Показать статистику по всем текстам");
            Console.WriteLine("3 - Выход");
            Console.Write("Ваш выбор: ");
        }

        // Основная функция анализа текста
        static void AnalyzeText()
        {
            Console.WriteLine("\n=== АНАЛИЗ ТЕКСТА ===");

            // Получаем текст от пользователя
            string text = GetTextFromUser();
            if (text == null) return; // Если пользователь передумал

            // Создаем объект для статистики
            TextStats stats = new TextStats();
            stats.OriginalText = text;

            // Выполняем все анализы
            AnalyzeBasicStats(text, stats);
            AnalyzeLetters(text, stats);
            AnalyzeWordStats(text, stats);
            AnalyzeAdvancedStats(text, stats);

            // Сохраняем статистику
            allStats.Add(stats);

            // Показываем результаты
            ShowCurrentStats(stats);

            // Предлагаем удалить буквы (продвинутая часть)
            ProcessLetterRemoval(stats);
        }

        // Получение текста от пользователя
        static string GetTextFromUser()
        {
            string text = "";

            while (true)
            {
                Console.WriteLine("Введите текст (минимум 100 символов):");
                Console.WriteLine("(введите 'отмена' для возврата в меню)");
                Console.Write("> ");

                text = Console.ReadLine();

                // Проверяем, не хочет ли пользователь отменить
                if (text.ToLower() == "отмена")
                {
                    return null;
                }

                // Проверяем длину текста
                if (text.Length >= 100)
                {
                    break;
                }
                else
                {
                    Console.WriteLine($"Ошибка: текст слишком короткий! Введено {text.Length} символов, нужно минимум 100.");
                }
            }

            return text;
        }
        // Анализ основной статистики
        static void AnalyzeBasicStats(string text, TextStats stats)
        {
            // Подсчет слов (простой способ)
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '\t', '\n', '\r' },
                                      StringSplitOptions.RemoveEmptyEntries);
            stats.WordCount = words.Length;

            // Подсчет предложений (по знакам препинания)
            int sentences = 0;
            foreach (char c in text)
            {
                if (c == '.' ⠺⠟⠞⠺⠵⠺⠟⠺⠺⠟ c == '?')
                {
                    sentences++;
                }
            }
            stats.SentenceCount = sentences;
        }

        // Анализ букв (гласные/согласные)
        static void AnalyzeLetters(string text, TextStats stats)
        {
            // Русские гласные буквы
            string vowels = "аеёиоуыэюяaeiou";
            // Русские согласные буквы
            string consonants = "бвгджзйклмнпрстфхцчшщbcdfghjklmnpqrstvwxyz";

            int vowelCount = 0;
            int consonantCount = 0;

            // Словарь для частоты букв
            Dictionary<char, int> frequency = new Dictionary<char, int>();

            // Проходим по каждому символу текста
            foreach (char c in text.ToLower())
            {
                // Пропускаем не-буквы
                if (!char.IsLetter(c)) continue;

                // Подсчет гласных и согласных
                if (vowels.Contains(c.ToString()))
                {
                    vowelCount++;
                }
                else if (consonants.Contains(c.ToString()))
                {
                    consonantCount++;
                }

                // Подсчет частоты букв
                if (frequency.ContainsKey(c))
                {
                    frequency[c]++;
                }
                else
                {
                    frequency[c] = 1;
                }
            }

            stats.VowelCount = vowelCount;
            stats.ConsonantCount = consonantCount;
            stats.LetterFrequency = frequency;
        }

        // Анализ статистики по словам
        static void AnalyzeWordStats(string text, TextStats stats)
        {
            // Разбиваем текст на слова
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '\t', '\n', '\r' },
                                      StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0)
            {
                stats.ShortestWord = "";
                stats.LongestWord = "";
                return;
            }

            // Ищем самое короткое и самое длинное слово
            string shortest = words[0];
            string longest = words[0];

            foreach (string word in words)
            {
                // Самое короткое слово
                if (word.Length < shortest.Length)
                {
                    shortest = word;
                }

                // Самое длинное слово
                if (word.Length > longest.Length)
                {
                    longest = word;
                }
            }

            stats.ShortestWord = shortest;
            stats.LongestWord = longest;
        }

        // Продвинутая статистика (без союзов и чисел)
        static void AnalyzeAdvancedStats(string text, TextStats stats)
        {
            // Разбиваем текст на слова
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '\t', '\n', '\r' },
                                      StringSplitOptions.RemoveEmptyEntries);
            int countWithoutConjunctions = 0;

            foreach (string word in words)
            {
                string lowerWord = word.ToLower();
                bool isConjunction = false;
                bool isNumber = true;

                // Проверяем, является ли слово союзом
                foreach (string conj in conjunctions)
                {
                    if (lowerWord == conj)
                    {
                        isConjunction = true;
                        break;
                    }
                }

                // Проверяем, является ли слово числом
                foreach (char c in word)
                {
                    if (!char.IsDigit(c))
                    {
                        isNumber = false;
                        break;
                    }
                }

                // Если не союз и не число - считаем словом
                if (!isConjunction && !isNumber)
                {
                    countWithoutConjunctions++;
                }
            }

            stats.WordCountWithoutConjunctions = countWithoutConjunctions;
        }

        // Обработка удаления букв (продвинутая часть)
        static void ProcessLetterRemoval(TextStats originalStats)
        {
            Console.WriteLine("\n=== УДАЛЕНИЕ БУКВ ===");
            Console.Write("Введите буквы для удаления (без пробелов): ");
            string lettersToRemove = Console.ReadLine().ToLower();

            if (string.IsNullOrEmpty(lettersToRemove))
            {
                Console.WriteLine("Буквы для удаления не введены.");
                return;
            }

            // Удаляем буквы из текста
            string modifiedText = originalStats.OriginalText;
            foreach (char letter in lettersToRemove)
            {
                modifiedText = modifiedText.Replace(letter.ToString(), "");
                modifiedText = modifiedText.Replace(char.ToUpper(letter).ToString(), "");
            }

            Console.WriteLine($"\nТекст после удаления букв '{lettersToRemove}':");
            Console.WriteLine(modifiedText);

            // Создаем новую статистику для модифицированного текста
            TextStats newStats = new TextStats();
            newStats.OriginalText = modifiedText;
            newStats.LettersRemoved = lettersToRemove;

            // Пересчитываем статистику
            AnalyzeBasicStats(modifiedText, newStats);
            AnalyzeLetters(modifiedText, newStats);
            AnalyzeWordStats(modifiedText, newStats);
            AnalyzeAdvancedStats(modifiedText, newStats);

            // Сохраняем и показываем новую статистику
            allStats.Add(newStats);
            Console.WriteLine("\n=== СТАТИСТИКА ПОСЛЕ УДАЛЕНИЯ БУКВ ===");
            ShowCurrentStats(newStats);
        }

        // Показ текущей статистики
        static void ShowCurrentStats(TextStats stats)
        {
            Console.WriteLine("\n=== РЕЗУЛЬТАТЫ АНАЛИЗА ===");
            Console.WriteLine($"Количество слов: {stats.WordCount}");
            Console.WriteLine($"Количество слов (без союзов и чисел): {stats.WordCountWithoutConjunctions}");
            Console.WriteLine($"Самое короткое слово: '{stats.ShortestWord}'");
            Console.WriteLine($"Самое длинное слово: '{stats.LongestWord}'");
            Console.WriteLine($"Количество предложений: {stats.SentenceCount}");
            Console.WriteLine($"Количество гласных букв: {stats.VowelCount}");
            Console.WriteLine($"Количество согласных букв: {stats.ConsonantCount}");

            // Показ частоты букв
            Console.WriteLine("\nЧастота букв:");
            if (stats.LetterFrequency != null)
            {
                foreach (var pair in stats.LetterFrequency)
                {
                    Console.WriteLine($"  {pair.Key}: {pair.Value} раз");
                }
            }

            if (!string.IsNullOrEmpty(stats.LettersRemoved))
            {
                Console.WriteLine($"Удаленные буквы: {stats.LettersRemoved}");
            }
        }

        // Показ статистики по всем текстам
        static void ShowAllStats()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ПО ВСЕМ ТЕКСТАМ ===");

            if (allStats.Count == 0)
            {
                Console.WriteLine("Статистика отсутствует. Сначала проанализируйте текст.");
                return;
            }

            for (int i = 0; i < allStats.Count; i++)
            {
                Console.WriteLine($"\n--- Текст #{i + 1} ---");
                if (allStats[i].OriginalText.Length > 50)
                {
                    Console.WriteLine($"Текст: {allStats[i].OriginalText.Substring(0, 50)}...");
                }
                else
                {
                    Console.WriteLine($"Текст: {allStats[i].OriginalText}");
                }
                Console.WriteLine($"Слов: {allStats[i].WordCount}, Предложений: {allStats[i].SentenceCount}");

                if (!string.IsNullOrEmpty(allStats[i].LettersRemoved))
                {
                    Console.WriteLine($"(модифицирован, удалены: {allStats[i].LettersRemoved})");
                }
            }
        }
    }

    // Класс для хранения статистики по тексту
    class TextStats
    {
        public string OriginalText { get; set; }           // Исходный текст
        public int WordCount { get; set; }                 // Количество слов
        public int WordCountWithoutConjunctions { get; set; } // Слов без союзов и чисел
        public string ShortestWord { get; set; }           // Самое короткое слово
        public string LongestWord { get; set; }            // Самое длинное слово
        public int SentenceCount { get; set; }             // Количество предложений
        public int VowelCount { get; set; }                // Количество гласных
        public int ConsonantCount { get; set; }            // Количество согласных
        public Dictionary<char, int> LetterFrequency { get; set; } // Частота букв
        public string LettersRemoved { get; set; }         // Удаленные буквы (для модиф. текста)
    }
}
//TextStats класс - хранит всю статистику по одному тексту
//allStats список - сохраняет историю всех анализов
//GetTextFromUser() - получает текст от пользователя с проверкой длины

// Проверяем длину текста
//if (text.Length >= 100) // должно быть минимум 100 символов

//AnalyzeBasicStats() - подсчет слов и предложений

// Разбиваем текст на слова по разделителям
//string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '\t', '\n', '\r' },
//                          StringSplitOptions.RemoveEmptyEntries);

//AnalyzeLetters() - анализ букв(гласные / согласные / частота)

// Проверяем каждую букву - гласная или согласная
//if (vowels.Contains(c.ToString())) - гласные
//else if (consonants.Contains(c.ToString())) - согласные

//AnalyzeAdvancedStats() - продвинутый анализ (исключает союзы и числа)

// Проверяем три условия:
//// 1. Не союз? 2. Не число? 3. Тогда считаем словом
//if (!isConjunction && !isNumber)
//{
//    countWithoutConjunctions++;
//}

//ProcessLetterRemoval() - удаляет указанные буквы и пересчитывает статистику

// Удаляем каждую букву из текста
//modifiedText = modifiedText.Replace(letter.ToString(), "");

