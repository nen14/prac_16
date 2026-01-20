//**************************************
//* Практическая работа №17            *
//* Выполнил: Щур А.В.,группа 2-ИСПД   *
//* Задание:Практическая работа 17     *
//**************************************

using System;
using System.Text.RegularExpressions;

namespace MechanicalProduct
{
    class MechanicalProduct
    {
        // Поля класса
        public string name;
        public string manufacturer;
        public double weight; // вес в кг
        public double power; // мощность в л.с.
        public int serviceLife; // срок службы в годах
        public MechanicalProduct()
        {
            name = "Не указано";
            manufacturer = "Не указано";
            weight = 0;
            power = 0;
            serviceLife = 0;
        }
        public void InputFromKeyboard()
        {
            do {
                try
                {
                    Console.WriteLine("=== Ввод данных о механическом изделии ===");
                    Console.Write("Введите наименование изделия: ");
                    name = Console.ReadLine();
                    Console.Write("Введите производителя: ");
                    manufacturer = Console.ReadLine();
                    Console.Write("Введите вес изделия (кг): ");
                    weight = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите мощность изделия (л.с.): ");
                    power = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Введите срок службы (лет): ");
                    serviceLife = Convert.ToInt32(Console.ReadLine());
                    break;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
            } while (true);
        }
        public void OutputToScreen()
        {
            Console.WriteLine("=== Информация о механическом изделии ===");
            Console.WriteLine($"Наименование: {name}");
            Console.WriteLine($"Производитель: {manufacturer}");
            Console.WriteLine($"Вес: {weight} кг");
            Console.WriteLine($"Мощность: {power} л.с.");
            Console.WriteLine($"Срок службы: {serviceLife} лет");

            // Выводим расчетный параметр
            double powerToWeightRatio = CalculatePowerToWeightRatio();
            Console.WriteLine($"Удельная мощность: {powerToWeightRatio} л.с./кг");
            Console.WriteLine();
        }

        public double CalculatePowerToWeightRatio()
        {
            if (weight > 0)
            {
                return Math.Round(power / weight, 2);
            }
            return 0;
        }
        public double CalculateTotalEnergy()
        {
            const double hoursPerYear = 8760; // среднее количество часов в году
            const double efficiencyCoefficient = 0.85; // коэффициент полезного действия

            return power * serviceLife * hoursPerYear * efficiencyCoefficient;
        }
        public string DeterminePowerCategory()
        {
            if (power < 10)
                return "Малая мощность";
            else if (power >= 10 && power < 100)
                return "Средняя мощность";
            else if (power >= 100 && power < 1000)
                return "Высокая мощность";
            else
                return "Очень высокая мощность";
        }
    }
    class Samoletik : MechanicalProduct
    {
        public Samoletik(string name, string manufacturer,double weight,double power, int serviceLife)
        {
            name = "Boeing 737";
            manufacturer = "Boeing";
            weight = 35000;
            power = 25000;
            serviceLife = 20;
            Console.WriteLine($"Информация про самолет: \nНазвание самолета:{name}" +
                $"\nПроизводитель: {manufacturer}" +
                $"\nВес: {weight}" +
                $"\nЛ.С: {power}" +
                $"\nСрок службы: {serviceLife}");
        }
    }
    class Mashinki : MechanicalProduct
    {
        public Mashinki(string name, string manufacturer, double weight, double power, int serviceLife)
        {
            name = "Koenigsegg Regera";
            manufacturer = "Koenigsegg";
            weight = 1590;
            power = 1782;
            serviceLife = 5;
            Console.WriteLine($"Информация про автомбиля: \nНазвание автомобиля:{name}" +
               $"\nПроизводитель: {manufacturer}" +
               $"\nВес: {weight}" +
               $"\nЛ.С: {power}" +
               $"\nСрок службы: {serviceLife}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            int work = 0;
            while (work == 0)
            {
                Console.Clear();
                Console.WriteLine("Здравствуйте!<3");
                Console.WriteLine("Программа для работы с классом 'Механическое изделие'\n");
                MechanicalProduct product = new MechanicalProduct();
                product.InputFromKeyboard();
                product.OutputToScreen();
                Console.WriteLine("Общая энергия: "+product.CalculateTotalEnergy());
                Console.WriteLine("Определение мощности: "+product.DeterminePowerCategory());
                Console.WriteLine("Информация сколько на кг л.с: "+product.CalculatePowerToWeightRatio());
                Console.WriteLine();
                Samoletik samoletik = new Samoletik(null,null,0,0,0);
                Console.WriteLine();
                Mashinki mashinki = new Mashinki(null,null,0,0,0);
 
                
                try
                {
                    Console.WriteLine("Завершить работу? 0 = Нет; 1 = Да");
                    work = Convert.ToInt32(Console.ReadLine());
                    }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                switch (work)
                    {
                        case 0:
                            Console.WriteLine("Работа повторяется");
                            break;
                        case 1:
                            Console.WriteLine("Работа завершена");
                            break;
                        default:
                            Console.WriteLine("Ты чё,тебя спросили 1 или 0");
                            break;
                    }
                Console.ReadKey();
            }
            }
        }
    }
