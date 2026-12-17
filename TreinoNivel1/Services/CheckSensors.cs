using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TreinoNivel1.Models;

namespace TreinoNivel1.Services
{
    public static class CheckSensors
    {
        public static int Check(List<Sensor>? list)
        {
            List<Sensor>? checklist = list ?? new List<Sensor>();
            //if(checklist == null)
            //{
            //    checklist = new List<Sensor>();
            //}
            return checklist.Count;
        }
    }
}
