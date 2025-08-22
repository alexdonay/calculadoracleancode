using calculadoracleancode.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadoracleancode.Operations
{
    public class Subtraction : IOperation
    {
        public string Name => "Subtração";

        public double Execute(double a, double b) => a - b;
    }
}
