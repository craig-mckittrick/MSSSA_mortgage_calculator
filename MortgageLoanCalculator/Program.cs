using IH = ConsoleHelpers.InputHelpers;
using OH = ConsoleHelpers.OutputHelpers;
using MortgageCalculatorLogic;
namespace MortgageLoanCalculator;

public class Program
{
    public static void Main(string[] args)
    {
        var mcl = new MortgageCalculations();
        Console.WriteLine("Hello, World!");

        //get the values - clearly this is not right!
        var apr = IH.GetInputAsDouble("What is your favorite number?", 0.0, 100.0, false);

        var result = mcl.CalculateInterest(apr);
        Console.WriteLine(OH.BoxedMessageWithTitle("Your Favorite Number Sqaured", $"{apr} * {apr} = {result}", 80));
    }
}
