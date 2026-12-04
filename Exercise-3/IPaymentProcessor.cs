using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
		public interface IPaymentProcessor
		{
			void ProcessPayment(double amount, string reference);
		}
}
