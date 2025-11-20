

namespace MortgageCalculatorLogic;

public class MortgageCalculations
{
    public static double MonthlyPaymentPI(double principal, double interestRate, double pmtPerYear, double term)
    {    

        //monthly amortization
        double amortRate = 12;    
         // r
         double calc1 = interestRate/amortRate;
         
         // (1+r)
         double calc2 = 1+calc1;
         
         // (1+r)^n
         double calc3 = Math.Pow(calc2,pmtPerYear*term);
         
         // r(1+r)^n
         double calc4 = calc1 * calc3;
         
         // (1+r)^n - 1
         double calc5 = calc3 -1;

        // [r(1+r)^n] / [(1+r)^n - 1]
        double calc6 = calc4/calc5;
        
        // monthly payment
        double payment = principal*calc6;
        System.Console.WriteLine($"Based on a principal of {principal:C2}, " +
                                     $"interest rate of {interestRate:P3}, " +
                                     $"payments per year {pmtPerYear}, " +
                                     $"and term of {term} years, " +
                                     $"the calculated principle and interest payment is {payment:C2}.");
        
        return payment;

    }
}
