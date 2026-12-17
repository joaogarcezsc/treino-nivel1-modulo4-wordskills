using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class CalculateKey
    {
        public static void Sum(List<Dictionary<string, int>> framesList)
        {
            Dictionary<string, int> framesSum = new Dictionary<string, int>()
            {
                ["M1"] = 0,
                ["M2"] = 0,
                ["M3"] = 0
            };

            foreach (var frame in framesSum)
            {
                foreach (var itemFrame in framesList)
                {
                    if (itemFrame.TryGetValue(frame.Key, out int valor))
                    {
                        framesSum[frame.Key] += valor;
                    }
                }
                Console.WriteLine($"[{frame.Key}] " + framesSum[frame.Key]);
            }
        }

        public static void Med(List<Dictionary<string, int>> framesList)
        {
            Dictionary<string, int> framesMed = new Dictionary<string, int>()
            {
                ["M1"] = 0,
                ["M2"] = 0,
                ["M3"] = 0
            };

            foreach (var frame in framesMed)
            {
                int sum = 0;
                int qnt = 0;
                foreach (var itemFrame in framesList)
                {
                    if (itemFrame.TryGetValue(frame.Key, out int valor))
                    {
                        sum += valor;
                        qnt++;
                    }
                }
                if(qnt > 0 && sum > 0)
                {
                    framesMed[frame.Key] = sum / qnt;
                }
                else
                {
                    framesMed[frame.Key] = 0;
                }
                
            }

            foreach (var frame in framesMed)
            {
                Console.WriteLine(frame); 
            }
        }

        public static void CriticProportion(Dictionary<string, List<int>> mov)
        {
            double highestValue = 0;

            foreach (var item in mov)
            {
                double proportion = 0;
                
                if((double)(item.Value)[0] != 0 && (item.Value)[1] != 0)
                {
                    proportion = (double)(item.Value)[0] / (item.Value)[1];
                }
                
                if(proportion > highestValue)
                {
                    highestValue = proportion;
                }
            }

            Console.WriteLine("The Critic Proportion is: " + highestValue.ToString("F4"));
        }
    }
}
