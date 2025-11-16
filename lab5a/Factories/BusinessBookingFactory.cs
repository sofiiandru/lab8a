using lab5a.Models;
using lab5a.Models.Billing;
using lab5a.Models.ServicePackages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Factories
{
    internal class BusinessBookingFactory : IBookingConfigurationFactory
    {
        public Room CreateRoom(int id, int capacity, double pricePerNight)
        {
            return new SuiteRoom(id, capacity, pricePerNight);
        }

        public ServicePackage CreateServicePackage()
        {
            return new AllInclusivePackage();
        }

        public Billing CreateBilling()
        {
            return new CorporateAccountBilling();
        }
    }
}
