using System;

namespace GuessTheNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===ДОБРО ПОЖАЛОВАТЬ В ИГРУ 'УГАДАЙ ЧИСЛО'!===");
            Console.WriteLine("\nКомпьютер загадал число от 1 до 100.");
            Console.WriteLine("Попробуйте угадать его за минимальное количество попыток!");
            Console.WriteLine();

            bool playAgain = true;

            while (playAgain)
            {
                PlayGame();
                Console.WriteLine();
                Console.Write("Хотите сыграть еще раз? (да/нет): ");
                string response = Console.ReadLine().ToLower();
                playAgain = (response == "да" || response == "д" || response == "yes" || response == "y");
                Console.WriteLine();
            }

            Console.WriteLine("Спасибо за игру! До свидания!");
            Console.ReadKey();
        }

        static void PlayGame()
        {
            Random random = new Random();
            int secretNumber = random.Next(1, 101);
            int attempts = 0;
            int maxAttempts = 10;
            bool guessed = false;

            Console.WriteLine($"У вас есть {maxAttempts} попыток!");

            while (attempts < maxAttempts && !guessed)
            {
                Console.Write($"Попытка {attempts + 1}. Введите ваше число: ");

                if (int.TryParse(Console.ReadLine(), out int userGuess))
                {
                    attempts++;

                    if (userGuess == secretNumber)
                    {
                        guessed = true;
                        Console.WriteLine($"\nПоздравляем! Вы угадали число {secretNumber} за {attempts} попыток!");

                        string rating;
                        if (attempts <= 3)
                            rating = "Отлично! Вы настоящий мастер!";
                        else if (attempts <= 6)
                            rating = "Хороший результат!";
                        else if (attempts <= 8)
                            rating = "Неплохо!";
                        else
                            rating = "Почти получилось! Попробуйте еще!";

                        Console.WriteLine(rating);
                    }
                    else if (userGuess < secretNumber)
                    {
                        Console.WriteLine("\nЗагаданное число БОЛЬШЕ вашего");

                        if (attempts >= maxAttempts - 2)
                        {
                            int difference = secretNumber - userGuess;
                            if (difference > 20)
                                Console.WriteLine("Подсказка: нужно увеличить число значительно!");
                            else if (difference > 10)
                                Console.WriteLine("Подсказка: нужно увеличить число немного!");
                            else
                                Console.WriteLine("Подсказка: вы очень близко, нужно чуть-чуть увеличить!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nЗагаданное число МЕНЬШЕ вашего");

                        if (attempts >= maxAttempts - 2)
                        {
                            int difference = userGuess - secretNumber;
                            if (difference > 20)
                                Console.WriteLine("Подсказка: нужно уменьшить число значительно!");
                            else if (difference > 10)
                                Console.WriteLine("Подсказка: нужно уменьшить число немного!");
                            else
                                Console.WriteLine("Подсказка: вы очень близко, нужно чуть-чуть уменьшить!");
                        }
                    }

                    int remainingAttempts = maxAttempts - attempts;
                    if (remainingAttempts > 0 && !guessed)
                    {
                        Console.WriteLine($"Осталось попыток: {remainingAttempts}");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");
                }

                Console.WriteLine();
            }

            if (!guessed)
            {
                Console.WriteLine($"К сожалению, вы не угадали. Загаданное число было: {secretNumber}");
                Console.WriteLine("Не расстраивайтесь! Попробуйте еще раз!");
            }
        }
    }
}