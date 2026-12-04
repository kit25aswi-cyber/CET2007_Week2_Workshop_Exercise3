using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{

		public class Vehicle
		{
			public string Make;
			public string Model;

			public Vehicle(string make, string model)
			{
				Make = make;
				Model = model;
			}

			public void ShowBasicInfo()
			{
				Console.WriteLine("Make: " + Make);
				Console.WriteLine("Model: " + Model);
			}
		}
}
