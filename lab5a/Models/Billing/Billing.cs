using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.Billing
{
    internal abstract class Billing
    {
        public abstract string Name { get; }
        public abstract void Pay(double amount);
    }
}
