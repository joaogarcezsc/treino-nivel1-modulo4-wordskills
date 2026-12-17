using Desafio1.Models;
using Desafio1.Services;

Movement M1 = new Movement("M1", 1800);
Movement M2 = new Movement("M2", 1900);
Movement M3 = new Movement("M3", 1500);

Dictionary<Movement, int> frame1 = new Dictionary<Movement, int>()
{
    [M1]= 540,
    [M2]= 300
};

Dictionary<Movement, int> frame2 = new Dictionary<Movement, int>()
{
    [M1] = 600,
    [M3] = 450
};

Dictionary<Movement, int> frame3 = new Dictionary<Movement, int>()
{
    [M2] = 320,
    [M3] = 300
};

List<Dictionary<Movement, int>> listFrames = new List<Dictionary<Movement, int>>() {frame1, frame2, frame3};

Dictionary<string, int> framesSum = FrameServices.ContMov(listFrames);
Dictionary<string, double> framesProp = FrameServices.ContProp(listFrames);

Dictionary<string, List<string>> phases = new Dictionary<string, List<string>>()
{
    ["P1"] = new List<string>() { "M1", "M2" },
    ["P2"] = new List<string>() { "M3" }
};
Dictionary<string, double> framesCriticalPosition = FrameServices.ContCriticalPosition(listFrames, phases);

foreach (var frame in framesSum)
{
    Console.WriteLine($"Frames Avarage: {frame.Key}: {frame.Value}");
}
foreach (var frame in framesProp)
{
    Console.WriteLine($"Frames Proportion: {frame.Key}: {frame.Value.ToString("F4")}");
}
foreach (var frame in framesCriticalPosition)
{
    Console.WriteLine($"Phase: {frame.Key}: {frame.Value.ToString("F4")}");
}

