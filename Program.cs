//*******************************************************************************************
//* Практическая работа №16                                                                 *
//* Выполнил: Абдуллаев Э.С., группа 2-ИСПд                                                 *
//* Задание:                                             *
//*******************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computingdevice
{
    public class Computingdevice
    {
        string name;
        double power;
        uint speed;

        public void input()
        {
            Console.Write("Название: ");
            name = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Название не может быть пустым!");
            }
            Console.Write("Мощность: ");
            power = Convert.ToDouble(Console.ReadLine());
            if (Double.TryParse(Console.ReadLine(), out power))
            {
                throw new ArgumentException("Мощность должна быть положительной!");
            }
            Console.Write("Скорость: ");
            speed = Convert.ToUInt32(Console.ReadLine());
            if (UInt32.TryParse(Console.ReadLine(), out speed))
            {
                throw new ArgumentException("Скорость должна быть положительной!");
            }
        }

        public void Output()
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                throw new InvalidOperationException("Введите данные!");
            }
            Console.Write($"Устройство: {name}");
            Console.Write($"\nМощность: {power} Вт");
            Console.Write($"\nСкорость: {speed} Операции/сек");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                while (true)
                {
                    Console.Clear();
                    Console.Title = "Практическая работа №14";
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Здравствуйте!");
                    Computingdevice computingdevice = new Computingdevice();
                    computingdevice.input();
                    computingdevice.Output();
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("\nВыберите действие:");
                    Console.WriteLine("1 - Новый поиск");
                    Console.WriteLine("0 - Выйти из программы");
                    Console.Write("Ваш выбор: ");
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Новый поиск...");
                            break;
                        case "0":
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            Console.WriteLine("Программа завершена.");
                            return;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            throw new Exception("Неверный выбор!");
                    }
                    Console.ReadKey();
                }
            }
            catch (ArgumentException Aex)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.WriteLine($"Произошла ошибка: {Aex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }
}