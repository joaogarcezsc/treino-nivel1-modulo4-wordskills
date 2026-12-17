using Desafio1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio1.Services
{
    public static class FrameServices
    {
        public static Dictionary<string, int> ContMov(List<Dictionary<Movement, int>>? listFrames)
        {
            Dictionary<string, int> framesSum = new Dictionary<string, int>()
            {
                ["M1"] = 0,
                ["M2"] = 0,
                ["M3"] = 0
            };
            if(listFrames != null)
            {
                foreach (var frame in listFrames)
                {
                    foreach (var item in frame)
                    {
                        framesSum[item.Key.Id]++;
                    }
                }
            }
            return framesSum;
        }

        public static Dictionary<string, int> ContMed(List<Dictionary<Movement, int>>? listFrames)
        {
            Dictionary<string, int> framesMed = new Dictionary<string, int>()
            {
                ["M1"] = 0,
                ["M2"] = 0,
                ["M3"] = 0
            };
            if(listFrames != null)
            {
                foreach (var frameMed in framesMed)
                {
                    int sum = 0;
                    int qnt = 0;
                    foreach (var frameOfFrameList in listFrames)
                    {
                        foreach (var frame in frameOfFrameList)
                        {
                            if(frame.Key.Id == frameMed.Key)
                            {
                                sum += frame.Value;
                                qnt++;
                            }
                        }
                    }
                    if (qnt > 0 && sum > 0)
                    {
                        framesMed[frameMed.Key] = sum / qnt;
                    }
                }
            }
            return framesMed;
        }

        public static Dictionary<string, double> ContProp(List<Dictionary<Movement, int>>? listFrames)
        {
            Dictionary<string, double> framesProp = new Dictionary<string, double>()
            {
                ["M1"] = 0,
                ["M2"] = 0,
                ["M3"] = 0
            };
            Dictionary<string, int> framesMed = FrameServices.ContMed(listFrames);
            List<Movement> moviments = new List<Movement>() { };
            if(listFrames != null)
            {
                foreach (var frame in listFrames)
                {
                    foreach (var frameMovimentKey in frame)
                    {
                        if (moviments.Contains(frameMovimentKey.Key))
                        {
                            continue;
                        }
                        else
                        {
                            moviments.Add(frameMovimentKey.Key);
                        }
                    }
                }
                foreach (var movement in moviments)
                {
                    framesProp[movement.Id] = Math.Round((double)framesMed[movement.Id] / movement.SaturationFlow, 4, MidpointRounding.AwayFromZero);
                }
            }
            return framesProp;
        }

        public static Dictionary<string, double> ContCriticalPosition(List<Dictionary<Movement, int>>? listFrames, Dictionary<string, List<string>>? phases)
        {
            Dictionary<string, double> PhaseCriticalPosition = new Dictionary<string, double>() { };

            if(phases != null)
            {
                foreach (var phase in phases)
                {
                    double criticalPositionValue = 0;
                    if (listFrames != null)
                    {
                        Dictionary<string, double> framesProp = FrameServices.ContProp(listFrames);
                        foreach (var movmentsOfPahase in phase.Value)
                        {
                            if (framesProp[movmentsOfPahase] > criticalPositionValue)
                            {
                                criticalPositionValue = framesProp[movmentsOfPahase];
                            }
                        }
                    }                 
                    PhaseCriticalPosition[phase.Key] = criticalPositionValue;
                }
            }
            return PhaseCriticalPosition;
        }
    }
}
