using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.ServicePackages
{
    internal abstract class ServicePackage
    {
        public abstract string Name { get; }
        public abstract double Price { get; }
    }
}
