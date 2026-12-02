using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniGames
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine("            MINI-GAMES");
                Console.WriteLine("===================================");
                Console.WriteLine("1. Играть в Викторину");
                Console.WriteLine("2. Играть в Виселицу");
                Console.WriteLine("0. Выход из программы");
                Console.WriteLine("===================================");
                Console.Write("\nВыберите пункт (0, 1 или 2): ");

                string choice = Console.ReadLine();

                if (choice == "0")
                {
                    Console.WriteLine("Спасибо за игру! До свидания.");
                    break;
                }

                switch (choice)
                {
                    case "1":
                        StartQuiz();
                        break;
                    case "2":
                        StartHangman();
                        break;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите Enter, чтобы попробовать снова.");
                        Console.ReadLine();
                        break;
                }
            }
        }
        static void StartQuiz()
        {
            string[] questions = {
            "Магнус предавал?",
            "Победит ли Мистер П. Годжо Сатору?",
            "Столица Империума Человечества?",
            "Что выведет Console.WriteLine(6 + 7)?",
            "ЗА ИМПЕРАТОРА?"
            };

            string[][] options = {
            new string[] { "1) Да", "2) Да", "3) Да", "4) Естественно да" },
            new string[] { "1) Нет", "2) Без шансов для Годжо", "3) Может быть", "4) Наверное нет" },
            new string[] { "1) Краснодар", "2) Терра", "3) Белгород", "4) Макрагг" },
            new string[] { "1) СИКС СЭВЭН", "2) 67", "3) Ошибку", "4) 76" },
            new string[] { "1) FOR THE EMPEROR!!!", "2) Blood for the Blood God! Skulls for the Skull Throne!", "3) WAAAGH!", "4) Iron Within, Iron Without!" }
            };

            int[] correct = { 4, 2, 3, 1, 1 };
            int score = 0;

            Console.Clear();
            Console.WriteLine("         === ДОБРО ПОЖАЛОВАТЬ В ВИКТОРИНУ ===");
            Console.WriteLine("\nПравила: Вводите номер правильного ответа (от 1 до 4).\n");
            Console.WriteLine("Нажмите Enter, чтобы начать...");
            Console.ReadLine();

            for (int i = 0; i < questions.Length; i++)
            {
                Console.Clear();
                Console.WriteLine($"Вопрос {i + 1} из {questions.Length}:");
                Console.WriteLine(questions[i]);

                for (int j = 0; j < options[i].Length; j++) Console.WriteLine(options[i][j]);

                int userAnswer = 0;
                bool isValid = false;

                do
                {
                    Console.Write("\nВаш ответ: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out userAnswer) && userAnswer >= 1 && userAnswer <= 4)
                    {
                        isValid = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите число от 1 до 4.");
                    }

                } while (!isValid);

                if (userAnswer == correct[i])
                {
                    Console.WriteLine("Верно!");
                    score++;
                }
                else Console.WriteLine($"Неверно. Правильный ответ: {correct[i]}");

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
            }

            Console.Clear();
            double percentage = (double)score / questions.Length * 100;

            Console.WriteLine("=== ИГРА ОКОНЧЕНА ===");
            Console.WriteLine($"Правильных ответов: {score} из {questions.Length}");
            Console.WriteLine($"Процент: {Math.Round(percentage)}%");

            string title = "";
            if (percentage >= 90) title = "Гений (Истинный Сын Его)";
            else if (percentage >= 70) title = "Мастер (Заслуженный боевой Брат)";
            else if (percentage >= 40) title = "Знаток (Опытный Гвардеец)";
            else title = "Новичок (Сервитор)";

            Console.WriteLine($"Ваш титул: {title}!");
            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }
        static void StartHangman()
        {
            string[] words = { "Император", "Хаос", "Ксеносы", "Инквизиция", "Вера", "Космодесант", "Орки", "Друхии" };

            Random rnd = new Random();
            string secretWord = words[rnd.Next(words.Length)];
            char[] displayWord = new char[secretWord.Length];

            for (int i = 0; i < displayWord.Length; i++) displayWord[i] = '_';

            string[] gallows = {

            "",
            "+----+\n |   |\n     |\n     |\n     |\n     |\n======",
            "+----+\n |   |\n O   |\n     |\n     |\n     |\n======",
            "+----+\n |   |\n O   |\n |   |\n     |\n     |\n======",
            "+----+\n |   |\n O   |\n/|   |\n     |\n     |\n======",
            "+----+\n |   |\n O   |\n/|\\  |\n     |\n     |\n======",
            "+----+\n |   |\n O   |\n/|\\  |\n/ \\  |\n     |\n======"
            };

            int errors = 0;
            string usedLetters = "";

            Console.Clear();
            Console.WriteLine("    === ИГРА ВИСЕЛИЦА ===");
            Console.WriteLine($"Слово загадано! В нем {secretWord.Length} букв.");
            Console.WriteLine("\nНажмите Enter, чтобы начать...");
            Console.ReadLine();

            while (errors < 6 && Array.IndexOf(displayWord, '_') != -1)
            {
                Console.Clear();
                Console.WriteLine(gallows[errors]);
                Console.WriteLine();

                Console.WriteLine(string.Join(" ", displayWord));

                Console.WriteLine($"\nОшибок: {errors} из 6");
                Console.WriteLine($"Использованные буквы: {usedLetters}");

                Console.Write("\nВведите букву: ");
                string input = Console.ReadLine().ToUpper();

                if (input.Length != 1)
                {
                    Console.WriteLine("Ошибка: введите ровно одну букву. (Нажмите Enter)");
                    Console.ReadLine();
                    continue;
                }

                char letter = input[0];
                string russianAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
                if (!russianAlphabet.Contains(letter))
                {
                    Console.WriteLine("Ошибка: введите русскую букву. (Нажмите Enter)");
                    Console.ReadLine();
                    continue;
                }

                if (usedLetters.Contains(letter.ToString()))
                {
                    Console.WriteLine("Эта буква уже была. (Нажмите Enter)");
                    Console.ReadLine();
                    continue;
                }
                usedLetters += letter + " ";
                bool isCorrect = false;

                for (int i = 0; i < secretWord.Length; i++)
                {
                    if (char.ToUpper(secretWord[i]) == letter)
                    {
                        displayWord[i] = secretWord[i];
                        isCorrect = true;
                    }
                }
                if (!isCorrect)
                {
                    errors++;
                }
            }

            Console.Clear();
            Console.WriteLine(gallows[errors]);
            Console.WriteLine();
            Console.WriteLine(string.Join(" ", displayWord));

            if (Array.IndexOf(displayWord, '_') == -1)
            {
                Console.WriteLine($"\nПОБЕДА! Вы отгадали слово: {secretWord}");
            }
            else
            {
                Console.WriteLine($"\nПРОИГРЫШ. Загаданное слово было: {secretWord}");
            }

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }
    }
}
