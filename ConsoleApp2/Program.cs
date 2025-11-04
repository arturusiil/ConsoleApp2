namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Игра квест(О НЕТ Я ПОТЕРЯЛСЯ В ЛЕСУ)\n");
            short health = 100;
            short stamina = 100;

            // объявление перемен выбора первой части истории
            short choise_on_start = 0;
            short choise_on_midl = 0;
            short choise_on_rasvilka = 0;
            short choise_on_third = 0;

            // объявление рандома йоу
            Random random = new Random();
            int chance_to_survive = random.Next(1, 101);

            bool foundWay = false;

            do
            {
                Console.WriteLine($"\nВаше здоровье: {health}");
                Console.WriteLine($"Ваша стамина: {stamina}");
                Console.WriteLine("1 - Ждать помощи");
                Console.WriteLine("2 - Искать путь");
                Console.WriteLine("0 - Выйти из игры");

                //первый выбор
                choise_on_start = Convert.ToInt16(Console.ReadLine());

                switch (choise_on_start)
                {
                    case 1:
                        if (chance_to_survive <= 40)
                        {
                            Console.WriteLine("Вам повезло! Спасатели нашли вас!");
                            stamina = 0;
                            foundWay = true;
                        }
                        else
                        {
                            stamina -= 15;
                            Console.WriteLine("Вы прождали час, но никто не пришел...");
                        }
                        chance_to_survive = random.Next(1, 101);
                        break;

                    case 2:
                        Console.WriteLine("Вы отправились на поиски пути...");
                        stamina -= 20;
                        Console.WriteLine("Вы дошли до развилки в лесу, по центру замечаете большой дуб с неразборчивой засечкой на нем. На развилке есть три пути: влево(1), вправо(2) и вперед(3). Выберите путь");

                        //второй выбор
                        choise_on_midl = Convert.ToInt16(Console.ReadLine());

                        // Первая развилка
                        switch (choise_on_midl)
                        {
                            case 1:
                                Console.WriteLine("Вы шли по левому пути примерно 15 минут, прежде чем в кустах что то зашуршало, ваш путь преградил волк, он готовится атаковать.\nБежать(1), дать сдачи(2)");
                                //encounter             
                                choise_on_rasvilka = Convert.ToInt16(Console.ReadLine());
                                if (choise_on_rasvilka == 1)
                                {
                                    // переброс шанса
                                    chance_to_survive = random.Next(1, 101);
                                    if (chance_to_survive <= 40)
                                    {
                                        stamina -= 20;
                                        Console.WriteLine("Каким-то чудом вы сумели убежать от разъярённого волка. Вы пришли обратно на развилку");
                                    }
                                    else
                                    {
                                        health -= 30;
                                        Console.WriteLine("Волк догнал вас и сильно ранил! Вы чудом убежали обратно на развилку");
                                    }
                                }
                                else if (choise_on_rasvilka == 2)
                                {
                                    chance_to_survive = random.Next(1, 101);
                                    if (chance_to_survive <= 50)
                                    {
                                        Console.WriteLine("Вы победили волка! Но потратили много сил...");
                                        stamina -= 25;
                                        health -= 10;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Волк оказался сильнее! Вы получили серьезные раны!");
                                        health -= 40;
                                        stamina -= 15;
                                    }
                                }
                                break;

                            case 2:
                                Console.WriteLine("Вы пошли направо...");
                                stamina -= 15;
                                Console.WriteLine("Вы дошли до следующей развилки! Опять три пути: влево(1), вправо(2) и вперед(3)");

                                choise_on_third = Convert.ToInt16(Console.ReadLine());

                                // Вторая развилка
                                if (choise_on_third == 1)
                                {
                                    Console.WriteLine("Вы пошли налево...");
                                    stamina -= 10;
                                    Console.WriteLine("Вы дошли до третьей развилки! Снова три пути: влево(1), вправо(2) и вперед(3)");

                                    short finalChoice = Convert.ToInt16(Console.ReadLine());

                                    // Третья развилка
                                    if (finalChoice == 3)
                                    {
                                        Console.WriteLine("Вы пошли вперед...");
                                        stamina -= 10;
                                        Console.WriteLine("ПОЗДРАВЛЯЮ! ВЫ НАШЛИ ВЫХОД ИЗ ЛЕСА!");
                                        foundWay = true;
                                        stamina = 0;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Тупик! Пришлось вернуться обратно...");
                                        stamina -= 15;
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Тупик! Пришлось вернуться обратно...");
                                    stamina -= 15;
                                }
                                break;

                            case 3:
                                Console.WriteLine("Вы пошли вперед...");
                                stamina -= 15;
                                Console.WriteLine("Тупик! Пришлось вернуться обратно на развилку...");
                                break;

                            default:
                                Console.WriteLine("Вы заблудились еще сильнее! Пришлось вернуться...");
                                stamina -= 20;
                                break;
                        }
                        break;

                    case 0:
                        Console.WriteLine("Вы сдались...");
                        stamina = 0;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                if (health <= 0)
                {
                    Console.WriteLine("Вы умерли от полученных ран...");
                    break;
                }

            } while (stamina > 0 && !foundWay && choise_on_start != 0);

            if (foundWay)
            {
                Console.WriteLine("\nПОБЕДА! Вы успешно выбрались из леса!");
            }
            else if (health <= 0)
            {
                Console.WriteLine("\nИгра окончена. Вы не смогли выжить в лесу.");
            }
            else
            {
                Console.WriteLine("\nИгра окончена. Вы не смогли найти выход.");
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}