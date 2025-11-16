using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.ServicePackages
{
    internal class BasicServicePackage : ServicePackage
    {
        public override string Name => "Базові послуги (сніданок)";
        public override double Price => 200;
    }
}
