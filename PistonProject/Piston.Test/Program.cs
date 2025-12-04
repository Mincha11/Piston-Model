using System;
using Piston.Model;

namespace Piston.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тест библиотеки Piston.Model ===\n");

            try
            {
                
                var piston = new PistonParameters();
                
                Console.WriteLine("1. Параметры по умолчанию:");
                piston.PrintInfo();
                Console.WriteLine();

                
                Console.WriteLine("2. Меняем D на 120мм:");
                piston.DiameterD = 120f;
                piston.PrintInfo();
                Console.WriteLine();

                Console.WriteLine("3. Меняем d на 70мм:");
                piston.Diameterd = 70f;
                piston.PrintInfo();
                Console.WriteLine();

                Console.WriteLine("4. Меняем H на 100мм (h автоматом станет 50мм):");
                piston.HeightH = 100f;
                piston.PrintInfo();
                Console.WriteLine();

                Console.WriteLine("5. Пробуем неправильные значения:");
                try
                {
                   
                    piston.Diameterd = 150f;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }

            Console.WriteLine("\n=== Тест завершен ===");
            Console.ReadKey();
        }
    }
}
