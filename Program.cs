using calculadoracleancode.Interfaces;
using calculadoracleancode.Operations;
using calculadoracleancode.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadoracleancode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var operations = new List<IOperation>
        {
            new Addition(),
            new Subtraction(),
            new Multiplication(),
            new Division()
        };

            var calculator = new CalculatorContext(operations);

            Console.WriteLine("=== Calculadora Clean Code com Strategy ===");
            Console.WriteLine("Operações disponíveis: ");
            foreach (var op in calculator.GetAvailableOperations())
                Console.WriteLine($"- {op}");

            Console.Write("\nDigite o nome da operação: ");
            var operationName = Console.ReadLine() ?? string.Empty;

            Console.Write("Digite o primeiro número: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite o segundo número: ");
            double b = Convert.ToDouble(Console.ReadLine());

            try
            {
                double result = calculator.Calculate(operationName, a, b);
                Console.WriteLine($"\nResultado: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }

    }
}
