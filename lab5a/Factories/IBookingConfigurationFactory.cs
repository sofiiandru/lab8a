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
    internal interface IBookingConfigurationFactory
    {
        Room CreateRoom(int id, int capacity, double pricePerNight);
        ServicePackage CreateServicePackage();
        Billing CreateBilling();
    }
}
