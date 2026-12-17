using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class TotalPhasesSemaforo
    {
        public static double Calculator(int TotalPhases, int LostTimePerPhase, int MinCycle, int MaxCycle, List<double> proportions)
        {
            double L = TotalPhases * LostTimePerPhase;
            double Y = 0;
            foreach (var item in proportions)
            {
                Y += item;
            }

            double C = 0;

            if(Y < 1)
            {
                C = (1.5 * L + 5) / (1 - Y);
                if(C > MaxCycle)
                {
                    C = MaxCycle;
                }
                else if(C < MinCycle)
                {
                    C = MinCycle;
                }
            }
            else
            {
                C = MaxCycle;
            }

            return C;
        }
    }
}
