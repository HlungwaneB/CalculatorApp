namespace CalculatorApp.Models;

public static class Repository
{
    private static List<Calc> calculators = new List<Calc>()
    {
             new Calc("1001", "Casio", "fx-991EX", 552),
             new Calc("1002", "Casio", "fx-991ES PLUS", 417),
             new Calc("1003", "Texas Instruments", "TI-30XS MultiView", 300),
             new Calc("1004", "Sharp", "EL-W535T", 422),
             new Calc("1005", "HP", "300s+", 315),
             new Calc("1006", "Canon", "F-789SGA", 605),
             new Calc("1007", "Casio", "fx-82MS", 240),
             new Calc("1008", "Texas Instruments", "TI-36X Pro", 400),
             new Calc("1009", "Sharp", "EL-W506T", 640),
             new Calc("1010", "CTIfree", "UL-991ES PLUS", 417)
    };

    public static IEnumerable<Calc> Calculators
    {
        get { return calculators; }
    }
    public static void AddCalculator(Calc calc)
    {
        calculators.Add(calc);

    }

    public static Calc? GetBySerialNr(string serialNr)
    {
        return Calculators.FirstOrDefault(c => c.SerialNr == serialNr);
    }
    public static void RemoveCalculator(string serialNr)
    {
        Calc? removeCalc = GetBySerialNr(serialNr);
        if (removeCalc != null)
        {
            calculators.Remove(removeCalc);
        }
    }
    public static void UpdateCalculator(Calc updatedCalc)
    {
        Calc? existingCalculator = GetBySerialNr(updatedCalc.SerialNr);

        if (existingCalculator != null)
        {
            existingCalculator.Make = updatedCalc.Make;
            existingCalculator.Model = updatedCalc.Model;
            existingCalculator.Functions = updatedCalc.Functions;
        }
    }

}
