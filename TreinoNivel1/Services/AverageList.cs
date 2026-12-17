using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace TreinoNivel1.Services
{
    public static class AverageList
    {
        public static double Calculate(List<int>? listNumbers)
        {
            if (listNumbers == null)
            {
                listNumbers = new List<int>();
            }

            if(listNumbers.Count == 0)
            {
                return 0;
            }

            int tot = 0;
            foreach (var number in listNumbers)
             {
              tot += number;
             }

            return (double)tot / listNumbers.Count;
        }
    }
}
