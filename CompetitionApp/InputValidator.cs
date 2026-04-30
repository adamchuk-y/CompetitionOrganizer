using System.Dynamic;
namespace MyFirstApp;
public static class InputValidator
        {
            public static int GetValidInt(string prompt)
            {
                int result;
                Console.Write(prompt);
                
                while (!int.TryParse(Console.ReadLine(), out result))
                {
                    Console.WriteLine("Помилка! Будь ласка, введіть число.");
                    Console.Write(prompt);
                }
                return result;
            }
            public static float GetValidFloat(string prompt)
            {
                float result;
                Console.Write(prompt);

                while(!float.TryParse(Console.ReadLine(), out result))
                {
                    Console.WriteLine("Помилка! Будь ласка, введіть число.");
                    Console.Write(prompt);
                }
                return result; 
                }
        }