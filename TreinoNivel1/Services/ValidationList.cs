using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class ValidationList
    {
        public static List<string> Validation(string? id)
        {
            List<string> erroList = new List<string>();

            if (string.IsNullOrWhiteSpace(id))
            {
                erroList.Add("empty-id");
            }

            if(id != null && id.Length > 8)
            {
                erroList.Add("id-too-long");
            }

            return erroList;
        }
    }
}
