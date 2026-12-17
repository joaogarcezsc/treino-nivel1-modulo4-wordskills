using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class CalculateProportion
    {
        public static void Calculate(int flow, int saturation)
        {
            double proportion = 0;
            
            if(saturation <= 0)
            {
                Console.WriteLine("Proportion is: " + proportion);
            }
            else
            {
                proportion =  Math.Round((double)flow / saturation, 4, MidpointRounding.AwayFromZero);
                Console.WriteLine("Proportion is: " + proportion.ToString("F4"));
            }
        }
    }
}
