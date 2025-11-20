using IH = ConsoleHelpers.InputHelpers;
using OH = ConsoleHelpers.OutputHelpers;
using System.Text;
using MortgageCalculatorLogic;
using MortgageCalculations;
using System.Threading.Tasks;

namespace MortgageLoanCalculator;

public class Program
{
    public static async Task Main()
    {
        int userChoice = MainMenu();
        await HandleMenuChoiceAsync(userChoice);
    }

    public static int MainMenu()
    {
        string welcomeString = "Welcome to the Mortgage Calculator!";
        string welcomePrompt = "Please choose from the above menu:";
        List<string> welcomeMenuOptions = new List<string>
        {
            "Estimate monthly payment",
            "Apply for a home loan",
            //"Estimate Taxes",
            //"Estimate home owner's insurance",
            //"Estimate Origination Fee",
            //"Estimate Closing Costs",
            //"Determine Loan Insurance Requirement",
            //"Calculate Equity",
            "Quit"
        };


        System.Console.WriteLine(OH.BoxedListWithTitle(welcomeString, welcomeMenuOptions));
        int userChoice = IH.GetInputAsInt(welcomePrompt, 1, welcomeMenuOptions.Count, true);
        return userChoice;
    }

    private static async Task<bool> HandleMenuChoiceAsync(int userChoice)
    {
        switch (userChoice)
        {
            // Estimate monthly payment
            case 1:
                MonthlyPaymentCalc();
                return true;

            // Apply for a home loan
            case 2:

                return true;

            // Quit
            case 3:
                return true;
            default:
                return true;
        }
    }

    public static MortgageCalculations.MortgageVariables GetLoanDetails()
    {
        List<string> mortgageRFIs = new List<string>
        {
            "Home Price",
            "Down Payment",
            "Loan Term (Years)",
            "Interest Rate",
            "Payments per Year (default is 12)",
            "Homeowner's Association fee (default is 0)",
            "Ready to calculate!",
            "Return to main menu",
            "Quit"
        };

        string prompt1 = "In order to calcuate a monthly payment estimate, I need some numbers.";
        string prompt2 = "Please provide the requested info. When complete, enter 'Ready to Calculate'";
        bool isWaiting = true;
        var mortgage = new MortgageCalculations.MortgageVariables();
        mortgage.PmtPerYear = 12;
        mortgage.FeeHOA = 0;
        // {
        //     HomePrice = 200000,
        //     DownPayment = 40000,
        //     InterestRate = 0.05,
        //     PmtPerYear = 12,
        //     Term = 30
        // };
        //int counter = 0;
        while (isWaiting)
        {
            System.Console.WriteLine(OH.BoxedListWithTitle(prompt1, mortgageRFIs));
            int userChoice = IH.GetInputAsInt(prompt2, 1, mortgageRFIs.Count, false);
            // StringBuilder
            StringBuilder sb = new StringBuilder();
            switch (userChoice)
            {
                // Home Price
                case 1:
                    mortgage.HomePrice = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[0]}:", 0, double.MaxValue, true);
                    sb.AppendLine($"You entered home price of '{mortgage.HomePrice:C2}'.");
                    System.Console.WriteLine(sb);
                    break;
                case 2:
                    // Down Payment
                    mortgage.DownPayment = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[1]}:", 0, double.MaxValue, true);
                    sb.AppendLine($"You entered down payment of '{mortgage.DownPayment:C2}'.");
                    System.Console.WriteLine(sb);
                    break;
                case 3:
                    // Loan Term
                    mortgage.Term = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[2]}:", 0, 30, true);
                    sb.AppendLine($"You entered term of '{mortgage.Term}' years.");
                    System.Console.WriteLine(sb);
                    break;
                case 4:
                    // Interest Rate
                    mortgage.InterestRate = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[3]}:", 0, 50, true) / 100;
                    sb.AppendLine($"You entered interest rate of '{mortgage.InterestRate:P3}'.");
                    System.Console.WriteLine(sb);
                    break;
                case 5:
                    //Payments per Year
                    mortgage.PmtPerYear = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[4]}:", 0, 48, true);
                    sb.AppendLine($"You entered payments per year of '{mortgage.PmtPerYear}'.");
                    System.Console.WriteLine(sb);
                    break;
                case 6:
                    //HOA
                    mortgage.PmtPerYear = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[4]}:", 0, 48, true);
                    sb.AppendLine($"You entered payments per year of '{mortgage.PmtPerYear}'.");
                    System.Console.WriteLine(sb);
                    break;
                case 7:
                    // Ready to calculate    
                    // if missing data
                    if (mortgage.HomePrice == 0)
                    {
                        System.Console.WriteLine("Missing 'Home Price'");
                        break;
                    }
                    else if (mortgage.InterestRate == 0)
                    {
                        System.Console.WriteLine("Missing 'Interest Rate'");
                        break;
                    }
                    else if (mortgage.Term == 0)
                    {
                        System.Console.WriteLine("Missing 'Loan Term'");
                        break;
                    }
                    else
                    {
                        MonthlyPaymentCalc();
                        break;
                    }
                case 8:
                    // Return to main menu
                    MainMenu();
                    break;
                case 9:
                    // Quit
                    break;
                default:
                    break;
            }
        }
    }
    public static double MonthlyPaymentCalc()
    {
        double payment = 0;
        var principal = mortgage.HomePrice - mortgage.DownPayment;
        payment = MortgageCalculatorLogic.MortgageCalculations.MonthlyPaymentPI(principal, mortgage.InterestRate, mortgage.PmtPerYear, mortgage.Term);
        isWaiting = false;
        //delete me
        System.Console.WriteLine(payment);
        return payment;
    }

    public static string ApplyForLoan()
    {
        //input annual salary
        string prompt = "What is your annual salary?";
        double userAnnualSalary = IH.GetInputAsDouble(prompt, 0, double.MaxValue, true) / 12;
        double paymentPI = MonthlyPaymentCalc();

        // origin fee

        // taxes and closing costs

        // loan insurance requirement

        // loan approved or denied

        // suggestion

        // payment breakdown


    }
}
