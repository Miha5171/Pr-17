//***********************************************************
//* Практическая работа № 17                                *
//* Выполнил:Разумов М. И., группы 2-ИСП                    *
//* Задание: составить  программу работы линейного алгоритма*
//***********************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr_16
{
    internal class ComputingDevice
    {
        abstract class Complex//Родитель
        {
            private int internalMemory;//закрытые поля
            public int InternalMemory//публичные свойства для контролируемого доступа
            { get; set; }
            public Complex(int internalMemory)//параметризованный конструктор
            {
                Console.WriteLine("Сработал конструктор");
                InternalMemory = internalMemory;
            }
            ~Complex()
            {
                Console.WriteLine("Сработал деструктор. Объект будет уничтожен!");
            }
            public void PrintInfo(int internalMemoryb)//метод для изменения данных
            {
                InternalMemory = internalMemoryb;
            }
            protected abstract int Translation();
            public virtual void PrintInfo()//метод для вывода данных
            {
                Console.WriteLine("Расчёт видео памяти");
                if (InternalMemory == 512)
                    Console.WriteLine("Ну норм но надолго не хватит.");
                else if (InternalMemory >= 256)
                    Console.WriteLine("Этого очень мало!");
                else if (InternalMemory >= 1)
                    Console.WriteLine($"Ооооо, этого хватит на долго!");
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("Расчёт памяти");
                Console.WriteLine($"Перевод из теробайт в гигабайты: {Translation()}");
            }
        }
        class Razshchod : Complex//Наследник
        {
            public Razshchod(int internalMemory) : base(internalMemory)
            {
                InternalMemory = internalMemory;//изменение состояния
            }
            ~Razshchod()
            {
                Console.WriteLine("Объект количество вашей памяти будет уничтожен!");
            }
            protected override int Translation()//Метод
            {
                int kelobai;
                if (InternalMemory < 256)
                    kelobai = InternalMemory * 1024;
                else
                    kelobai = InternalMemory;
                return kelobai;
            }

        }
        static void Main(string[] args)
        {
            double repetitionCycle, loopForContinuationOrTermination;
            repetitionCycle = 0;
            while (repetitionCycle < 1)
            {
                double inputRepetition = -1;
                Console.Clear();
                Console.Title = "Практическая работа № 17";
                Console.WriteLine("Здравствуйте.");
                Console.Write("Введите сколько у вас внутреней памяти(введите гб или тб!): ");
                while (inputRepetition < 0)
                {
                    try
                    {
                        if (!Int32.TryParse(Console.ReadLine(), out int internalMemoryb))//ввод данных
                            throw new Exception("Вы вели не верное значение! Попробуйте ещё:");
                        if (internalMemoryb <= 0)
                        {
                            throw new ArgumentException("Число должно быть натуральным (n > 0).");
                        }
                        else
                        {
                            Razshchod numeric = new Razshchod(internalMemoryb);
                            numeric.PrintInfo(internalMemoryb);
                            numeric.PrintInfo();
                            inputRepetition = 1;
                        }
                    }
                    catch (Exception ex)
                    {
                        HandleError(ex);
                    }
                }
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("Хотите запустить снова?");
                Console.WriteLine("Если да то введите 0, если нет введите 1 ");
                int check = -1;
                while (check < 0)
                {
                    try
                    {
                        loopForContinuationOrTermination = Convert.ToDouble(Console.ReadLine());
                        if (loopForContinuationOrTermination == 0)
                        {
                            repetitionCycle = 0;
                            check = 1;
                        }
                        else if (loopForContinuationOrTermination == 1)
                        {
                            repetitionCycle = 1;
                            check = 1;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Ошибка: нужно ввести 0 или 1.");
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }
                    catch (Exception ex)
                    {
                        HandleError(ex);
                    }
                    Console.ReadKey();
                }
            }

        }
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ResetColor();
        }
    }
}