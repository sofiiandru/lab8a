using lab5a.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Factories
{
    internal class RoomFactory
    {
        public Room CreateRoom(string type, int id, int capacity, double pricePerNight)
        {
            return type.ToLower() switch
            {
                "standard" => new StandardRoom(id, capacity, pricePerNight),
                "suite" => new SuiteRoom(id, capacity, pricePerNight),
                _ => throw new ArgumentException($"Невідомий тип кімнати: {type}")
            };
        }
    }
}
