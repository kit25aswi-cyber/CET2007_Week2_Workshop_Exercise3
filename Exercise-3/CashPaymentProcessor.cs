using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
		public class CashPaymentProcessor : IPaymentProcessor
		{
			public void ProcessPayment(double amount, string reference)
			{
				Console.WriteLine(
					$"Paid £{amount:F2} in cash for {reference}");
			}
		}
}
