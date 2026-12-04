using System;


namespace Exercise_3
{
	public class Car : Vehicle, IRentable
	{
		public string RegistrationNumber;
		public double DailyRate;

		public Car(string make, string model,
				   string registrationNumber, double dailyRate)
			: base(make, model)
		{
			RegistrationNumber = registrationNumber;
			DailyRate = dailyRate;
		}

		public void ShowFullInfo()
		{
			Console.WriteLine("Make: " + Make);
			Console.WriteLine("Model: " + Model);
			Console.WriteLine("Registration: " + RegistrationNumber);
		}

		public double CalculateCost(int days)
		{
			return days * DailyRate;
		}

		public void Rent(int days)
		{
			Console.WriteLine(
				$"Car {RegistrationNumber} rented for {days} day(s).");
		}
	}
}