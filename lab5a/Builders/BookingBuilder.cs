using lab5a.Models;
using lab5a.Models.ServicePackages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Builders
{
    internal class BookingBuilder
    {
        private Room _room;
        private GuestInfo _guest;
        private DateOnly _startDate;
        private DateOnly _endDate;
        private List<ServicePackage> _services = new List<ServicePackage>();

        public BookingBuilder SetRoom(Room room) 
        { 
            _room = room; 
            return this; 
        }
        public BookingBuilder SetClient(GuestInfo guest) 
        { 
            _guest = guest; 
            return this; 
        }
        public BookingBuilder SetDates(DateOnly start, DateOnly end) 
        { 
            _startDate = start; 
            _endDate = end; 
            return this; 
        }
        public BookingBuilder AddService(ServicePackage service) 
        { 
            _services.Add(service); 
            return this; 
        }

        public Booking Build()
        {
            var booking = new Booking(_room, _startDate, _endDate)
            {
                Guest = _guest,
                Services = _services 
            };
            return booking;
        }
    }
}
