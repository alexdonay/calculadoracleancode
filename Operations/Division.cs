using calculadoracleancode.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadoracleancode.Operations
{
    public class Division : IOperation
    {
        public string Name => "Divisão";

        public double Execute(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Não é possível dividir por zero.");
            return a / b;
        }
    }
}
