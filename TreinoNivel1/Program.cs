using System.Collections.Generic;
using TreinoNivel1.Models;
using TreinoNivel1.Services;
using static System.Net.Mime.MediaTypeNames;

SignalCollor collor = SignalCollor.Yellow;
//Console.WriteLine(collor);

Sensor sensor1 = new Sensor("s1", 10);
Sensor sensor2 = new Sensor("s2", 20);
Sensor sensor3 = new Sensor("s3", 30);
Sensor sendor4 = new Sensor("s4", 40);

List<Sensor> listSensors = new List<Sensor>() { sensor1, sensor2, sensor3, sendor4 };

//Console.WriteLine(CheckSensors.Check(listSensors));
//Console.WriteLine(CheckSensors.Check(null));

List<string> textList = new List<string>() { "M1", "M2", "M1", "M3", "M2"};
HashSet<string> unicList = new HashSet<string>();

foreach (var item in textList)
{
    unicList.Add(item); 
}

//Console.WriteLine(unicList.Count);

Dictionary<string, int> speeds = new Dictionary<string, int>
{
    ["M1"] = 60,
    ["M2"] = 40
};

List<int> numbersList = new List<int>() { 5, 12, 18, 3 };
//TaskNumberList.Task(numbersList);


Dictionary<string, int> frameOne = new Dictionary<string, int>() 
{
    ["M1"] = 100,
    ["M2"] = 50
};

Dictionary<string, int> frameTwo = new Dictionary<string, int>()
{
    ["M1"] = 200
};

Dictionary<string, int> frameThree = new Dictionary<string, int>()
{
    ["M2"] = 70,
    ["M3"] = 30
};

List<Dictionary<string, int>> framesList = new List<Dictionary<string, int>>() { frameOne, frameTwo, frameThree };

//SumKey.Sum(framesList);

//CalculateProportion.Calculate(540, 1800);
//CalculateProportion.Calculate(300, 1900);
//CalculateProportion.Calculate(500, 0);

//CalculateKey.Med(framesList);

Dictionary<string, List<int>> movs = new Dictionary<string, List<int>>
{
    ["M1"] = new List<int>(){540, 1800},
    ["M2"] = new List<int>(){300, 1800 }
};

//CalculateKey.CriticProportion(movs);

double media = AverageList.Calculate(null);
//Console.WriteLine("Média: " + media);
media = AverageList.Calculate(new List<int>() { 2, 3 });
//Console.WriteLine("Média: " + media);
media = AverageList.Calculate(new List<int>());
//Console.WriteLine("Média: " + media);

List<double> proportions = new List<double>() {3.3, 3.4, 3.3};
List<int> intProportions = ProportionalDivision.Division(proportions);

foreach (var item in intProportions)
{
    //Console.WriteLine(item); 
}

double C = TotalPhasesSemaforo.Calculator(3, 4, 40, 120, new List<double>() { 0.30, 0.25, 0.20 });
//Console.WriteLine($"Valor de C: {C}\nValor de G: {C - 3 * 4}");

