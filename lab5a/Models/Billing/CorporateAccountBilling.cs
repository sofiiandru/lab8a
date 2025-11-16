using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models.Billing
{
    internal class CorporateAccountBilling : Billing
    {
        public override string Name => "Корпоративний рахунок";

        public override void Pay(double amount)
        {
            Console.WriteLine($"Сума {amount} грн буде виставлена на корпоративний рахунок.");
        }
    }
}
