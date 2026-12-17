using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class LocateKey
    {
        public static int Locate(string key, Dictionary<string, int> dictionary)
        {
            if(dictionary.TryGetValue(key, out int valor))
            {
                return valor;
            }

            return 0;
        }
    }
}
