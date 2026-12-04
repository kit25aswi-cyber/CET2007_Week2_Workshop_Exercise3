using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
		public class CardPaymentProcessor : IPaymentProcessor
		{
			public void ProcessPayment(double amount, string reference)
			{
				Console.WriteLine(
					$"Paid £{amount:F2} by card for {reference}");
			}
		}
}
