using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TreinoNivel1.Services
{
    public static class TaskNumberList
    {
        public static void Task(List<int> numbersList)
        {
            if (numbersList.Any(number => number > 15))
            {
                Console.WriteLine("In NumberList exist a number greater than 15");
            }
            else
            {
                Console.WriteLine("In NumberList not exist a number greater than 15");
            }

            if (numbersList.All(number => number >= 0))
            {
                Console.WriteLine("In NumberList every numbers is positive");
            }
            else
            {
                Console.WriteLine("In NumberList not every numbers is positive");
            }

            string numbersGreaterThan10 = "In NumberList not exist a number greater than 10";
            int cont = 0;
            foreach (var number in numbersList.Where(number => number > 10).ToList())
            {
                cont++;
                if (cont == 1)
                {
                    numbersGreaterThan10 = "";
                }
                numbersGreaterThan10 += number.ToString() + ", ";
            }
            Console.WriteLine("In NumberList the numbers  " + numbersGreaterThan10 + "greater than 10");

            string doubledNumbers = "";
            foreach (var number in numbersList)
            {
                doubledNumbers += (number * 2).ToString() + ", ";
            }
            Console.WriteLine("This is doubled numbers from NumberList  " + doubledNumbers);
        }
    }
}
