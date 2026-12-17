using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class ProportionalDivision
    {
        public static List<int> Division(List<double> values)
        {
            List<int> intValues = new List<int>();

            double totalValuesSum = 0;
            int intValuesSum = 0;

            Dictionary<int, double> greaterRest = new Dictionary<int, double>();

            int position = -1;
            foreach (var value in values)
            {
                position++;

                totalValuesSum += value;
                intValuesSum += (int)value;

                double rest = value - (int)value;
                greaterRest.Add(position, rest);

                intValues.Add((int)value);
            }

            double totalRest = totalValuesSum - intValuesSum;
            int remaining = (int)totalRest;

            var orderedRest = greaterRest.OrderByDescending(x => x.Value).ToList();

            foreach (var item in orderedRest)
            {
                if(remaining > 0)
                {
                    intValues[item.Key] += 1;
                }
                else
                {
                    break;
                }
                remaining--;
            }

            return intValues;
        }
    }
}
