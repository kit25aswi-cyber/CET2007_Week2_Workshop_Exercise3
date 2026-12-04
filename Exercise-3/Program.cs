using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// Create Car object
			Car car = new Car(
				"Toyota",
				"Corolla",
				"BA 1 PA 1234",
				50.00
			);

			// Display car information
			Console.WriteLine("===== CAR RENTAL SYSTEM =====");

			car.ShowFullInfo();

			// Ask for rental days
			Console.Write("\nEnter number of rental days: ");
			int days = Convert.ToInt32(Console.ReadLine());

			// Rent the car
			car.Rent(days);

			// Calculate total cost
			double totalCost = car.CalculateCost(days);

			Console.WriteLine("Total Cost: £" + totalCost.ToString("F2"));

			// Ask for payment type
			Console.WriteLine("\nChoose Payment Method:");
			Console.WriteLine("1. Card");
			Console.WriteLine("2. Cash");

			Console.Write("Enter your choice: ");
			int choice = Convert.ToInt32(Console.ReadLine());

			// Create payment processor
			IPaymentProcessor paymentProcessor;

			if (choice == 1)
			{
				paymentProcessor = new CardPaymentProcessor();
			}
			else if (choice == 2)
			{
				paymentProcessor = new CashPaymentProcessor();
			}
			else
			{
				Console.WriteLine("Invalid payment choice.");
				return;
			}

			// Process payment
			paymentProcessor.ProcessPayment(
				totalCost,
				car.RegistrationNumber
			);

			// Print receipt
			Console.WriteLine("\n===== RENTAL RECEIPT =====");
			Console.WriteLine("Car: " + car.Make + " " + car.Model);
			Console.WriteLine("Registration: " + car.RegistrationNumber);
			Console.WriteLine("Rental Days: " + days);
			Console.WriteLine("Total Amount: £" + totalCost.ToString("F2"));

			Console.WriteLine("\nThank you for renting with us!");
		}
	}
}
