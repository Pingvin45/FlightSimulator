using System;
using System.IO;

namespace FlightSimulator
{
    /// <summary>
    /// Обеспечивает взаимодействие пользователя с тренажером
    /// посредством консольного меню.
    /// </summary>
    internal class Program
    {
        // Имя файла сохранения
        private const string FileName = "flight.json";

        /// <summary>
        /// Точка входа в программу.
        /// Обеспечивает запуск тренажера и обработку
        /// команд пользователя.
        /// </summary>
        static void Main()
        {
            Aircraft aircraft = StartFlight();

            FlightController controller = new FlightController(aircraft);

            InstrumentPanel panel = new InstrumentPanel(aircraft);

            while (true)
            {
                Console.Clear();

                Console.WriteLine("Тренажёр для обучения пилотов самолётов");
                Console.WriteLine();
                Console.WriteLine(panel);
                Console.WriteLine();

                PrintMenu();

                Console.Write("Выберите действие: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Некорректный ввод");
                    WaitForInput();
                    continue;
                }

                switch (choice)
                {
                    case 0:
                        if (SaveFlight(aircraft))
                        {
                            return;
                        }
                        break;

                    case 8:
                        SaveFlight(aircraft);
                        break;

                    case 9:
                        aircraft = new Aircraft();
                        controller = new FlightController(aircraft);
                        panel = new InstrumentPanel(aircraft);
                        continue;

                    default:
                        if (Enum.IsDefined(typeof(FlightCommand), choice))
                        {
                            if (aircraft.IsFlightOver)
                            {
                                Console.WriteLine("Полет завершен. " + "Начните новый полет");
                            }
                            else
                            {
                                controller.Execute((FlightCommand)choice);
                                continue;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Недопустимая команда");
                        }
                        break;
                }

                WaitForInput();
            }
        }

        /// <summary>
        /// Обеспечивает начало нового полета или восстановление
        /// ранее сохраненного состояния самолета.
        /// </summary>
        /// <returns>
        /// Новый или восстановленный объект самолета.
        /// </returns>
        private static Aircraft StartFlight()
        {
            if (File.Exists(FileName))
            {
                while (true)
                {
                    Console.WriteLine("Обнаружен сохраненный полет");
                    Console.WriteLine("1. Продолжить сохраненный полет");
                    Console.WriteLine("2. Начать новый полет");
                    Console.Write("Выберите действие: ");

                    string? choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            try
                            {
                                return FlightStorage.Load(FileName);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Ошибка загрузки: " + ex.Message);
                                Console.WriteLine("Будет начат новый полет");
                                WaitForInput();
                                return new Aircraft();
                            }

                        case "2":
                            return new Aircraft();

                        default:
                            Console.WriteLine("Некорректный ввод. Повторите попытку");
                            WaitForInput();
                            Console.Clear();
                            break;
                    }
                }
            }

            return new Aircraft();
        }

        /// <summary>
        /// Выполняет сохранение текущего состояния самолета
        /// и выводит результат операции в консоль.
        /// </summary>
        /// <param name="aircraft">
        /// Объект самолета, состояние которого необходимо сохранить.
        /// </param>
        /// <returns>
        /// True при успешном сохранении, иначе False.
        /// </returns>
        private static bool SaveFlight(IAircraft aircraft)
        {
            try
            {
                FlightStorage.Save(aircraft, FileName);
                Console.WriteLine("Состояние полета сохранено");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка сохранения: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Выводит в консоль список доступных команд управления.
        /// </summary>
        private static void PrintMenu()
        {
            Console.WriteLine("1. Увеличить тягу двигателя");
            Console.WriteLine("2. Уменьшить тягу двигателя");
            Console.WriteLine("3. Увеличить тангаж");
            Console.WriteLine("4. Уменьшить тангаж");
            Console.WriteLine("5. Крен влево");
            Console.WriteLine("6. Крен вправо");
            Console.WriteLine("7. Продолжить полет без изменения управления");
            Console.WriteLine("8. Сохранить состояние полета");
            Console.WriteLine("9. Начать новый полет");
            Console.WriteLine("0. Сохранить и выйти");
        }

        /// <summary>
        /// Приостанавливает выполнение программы
        /// до нажатия пользователем любой клавиши.
        /// </summary>
        private static void WaitForInput()
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для продолжения");
            Console.ReadKey(true);
        }
    }
}