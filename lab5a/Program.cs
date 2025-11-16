//Варіант 2: Система бронювання в готелі 
using lab5a.Builders;
using lab5a.Exceptions;
using lab5a.Factories;
using lab5a.Interfaces;
using lab5a.Models;
using lab5a.Models.RBAC;
using lab5a.Models.ServicePackages;
using lab5a.Services;
using lab5a.Strategies;
using System;

namespace lab5a
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створюємо дві фабрики: стандартну та бізнес
            IBookingConfigurationFactory standardFactory = new StandardBookingFactory();
            IBookingConfigurationFactory businessFactory = new BusinessBookingFactory();

            // Функція-конфігуратор, яка працює з будь-якою фабрикою
            void ConfigureBooking(IBookingConfigurationFactory factory, string type)
            {
                // Використовуємо BookingBuilder
                var bookingBuilder = new BookingBuilder()
                    .SetRoom(factory.CreateRoom(1, 2, 500))
                    .SetClient(new GuestInfo("Іван", "123456789", 30, "M"))
                    .SetDates(DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddDays(2)))
                    .AddService(factory.CreateServicePackage());

                var booking = bookingBuilder.Build();
                booking.Billing = factory.CreateBilling();

                // Вивід результату
                Console.WriteLine($"{type} бронювання успішно створено!");
                Console.WriteLine($"Кімната: {booking.Asset.GetType().Name}");
                Console.WriteLine($"Послуги: {booking.Services[0].Name} ({booking.Services[0].Price} грн)");
                Console.WriteLine($"Білінг: {booking.Billing.GetType().Name}");
                Console.WriteLine("-----------------------------");
            }

            // Демонструємо стандартне та бізнес бронювання
            ConfigureBooking(standardFactory, "Стандартне");
            ConfigureBooking(businessFactory, "Бізнес");

            Console.WriteLine("Демонстрація завершена. Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}