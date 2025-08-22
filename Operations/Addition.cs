using calculadoracleancode.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculadoracleancode.Operations
{
    public class Addition : IOperation
    {
        public string Name => "Adição";

        public double Execute(double a, double b) => a + b;
    }
}
