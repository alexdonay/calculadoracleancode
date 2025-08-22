using calculadoracleancode.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadoracleancode.Services
{
    public class CalculatorContext
    {
        private readonly Dictionary<string, IOperation> _operations;

        public CalculatorContext(IEnumerable<IOperation> operations)
        {
            _operations = operations.ToDictionary(op => op.Name.ToLower());
        }

        public double Calculate(string operationName, double a, double b)
        {
            if (!_operations.TryGetValue(operationName.ToLower(), out var operation))
                throw new ArgumentException("Operação inválida.");

            return operation.Execute(a, b);
        }

        public IEnumerable<string> GetAvailableOperations() => _operations.Keys;
    }
}
