using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.Billing
{
    internal class PayOnArrivalBilling : Billing
    {
        public override string Name => "Оплата при заселенні";

        public override void Pay(double amount)
        {
            Console.WriteLine($"Оплата {amount} грн буде здійснена при заселенні.");
        }
    }
}
