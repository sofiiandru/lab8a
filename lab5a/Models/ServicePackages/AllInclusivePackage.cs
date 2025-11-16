using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.ServicePackages
{
    internal class AllInclusivePackage : ServicePackage
    {
        public override string Name => "Все включено";
        public override double Price => 500;
    }
}
