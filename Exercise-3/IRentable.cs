using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
		public interface IRentable
		{
			double CalculateCost(int days);

			void Rent(int days);
		}
	}
