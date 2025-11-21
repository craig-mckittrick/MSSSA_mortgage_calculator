using IH = ConsoleHelpers.InputHelpers;
using OH = ConsoleHelpers.OutputHelpers;
using System.Text;
using MortgageCalculatorLogic;
using MortgageCalculations;
using System.Threading.Tasks;

namespace MortgageLoanCalculator;

public class Program
{
    public static MortgageCalculations.MortgageVariables Mortgage { get; set; }
        = new MortgageCalculations.MortgageVariables();

    public static async Task Main(string[] args)
    {
        int userChoice = MainMenu();
        await HandleMenuChoiceAsync(userChoice);
    }

    public static int MainMenu()
    {
        var program = new Program();
        string welcomeString = "Welcome to the Mortgage Calculator!";
        string welcomePrompt = "Please choose from the above menu:";
        List<string> welcomeMenuOptions = new List<string>
        {
            "Apply for a home loan",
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
            // Apply for a home loan
            case 1:
                ApplyForLoan();
                return true;
            // Quit
            case 2:
                return true;
            default:
                return true;
        }
    }

    public static MortgageCalculations.MortgageVariables GetLoanDetails(MortgageCalculations.MortgageVariables mortgage)
    {
        List<string> mortgageRFIs = new List<string>
        {
            "Home Price",
            "Down Payment",
            "Loan Term (Years)",
            "Interest Rate",
            "Payments per Year (default is 12)",
            "Monthly HOA fee (default is 0)",
            "Ready to calculate!",
            "Return to main menu",
            "Quit"
        };

        string prompt1 = "In order to calcuate a monthly payment estimate, I need some numbers.";
        string prompt2 = "Please provide the requested info. When complete, enter 'Ready to Calculate'";
        bool isWaiting = true;
        mortgage.HomePrice = 400000;
        mortgage.DownPayment = 0;
        mortgage.InterestRate = .05;
        mortgage.Term = 30;
        mortgage.PmtPerYear = 12;
        mortgage.FeeHOAMonthly = 0;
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
                    mortgage.FeeHOAMonthly = IH.GetInputAsDouble($"Please enter a {mortgageRFIs[5]}:", 0, 48, true);
                    sb.AppendLine($"You entered HOA fee of '{mortgage.FeeHOAMonthly:C2}'.");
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
                        isWaiting = false;
                        return mortgage;
                    }
                case 8:
                    // Return to main menu
                    MainMenu();
                    isWaiting = false;
                    break;
                case 9:
                    // Quit
                    System.Console.WriteLine("Quitting program...");
                    isWaiting = false;
                    break;
            }
        }
        return mortgage;
    }
    public static double MonthlyPaymentCalc(double principal)
    {
        double payment = 0;
        if (Mortgage.HomePrice == 0 || Mortgage.InterestRate == 0 || Mortgage.Term == 0)
        {
            System.Console.WriteLine("Unable to calculate due to missing information.");
            return 0;
        }
        else
        {
            payment = MortgageCalculatorLogic.MortgageCalculations.MonthlyPaymentPI(principal, Mortgage.InterestRate, Mortgage.PmtPerYear, Mortgage.Term);
            return payment;
        }
    }

    public static void ApplyForLoan()
    {
        //input annual salary
        string prompt = "What is your annual salary?";
        double userAnnualSalary = IH.GetInputAsDouble(prompt, 0, double.MaxValue, true);
        double userMonthlySalary = userAnnualSalary / 12;

        //get loan details
        Mortgage = GetLoanDetails(Mortgage);

        //pre principal
        double prePrincipal = Mortgage.HomePrice - Mortgage.DownPayment;

        // origin fee
        double originFeePercent = 0.01;
        double originFee = prePrincipal * originFeePercent;

        // closing costs
        double closingCosts = 2500;

        //principal 
        double principal = prePrincipal + closingCosts + originFee;
        double paymentPI = MonthlyPaymentCalc(principal);

        // taxes
        double taxPercent = .0125;
        double taxFee = Mortgage.HomePrice * taxPercent;
        double taxFeeMonthly = taxFee / 12;

        // homeowner's insurance
        double homeownerInsurancePercent = .0075;
        double homeownerInsuranceFee = Mortgage.HomePrice * homeownerInsurancePercent;
        double homeownerInsuranceFeeMonthly = homeownerInsuranceFee / 12;

        // loan insurance requirement
        double loanInsurancePercent = .1;
        double loanInsuranceFeePercent = .01;
        bool loanInsuranceRequired = Mortgage.DownPayment < loanInsurancePercent * prePrincipal;
        double loanInsuranceFee = prePrincipal * loanInsuranceFeePercent;
        double loanInsuranceFeeMonthly = 0;

        if (loanInsuranceRequired == true)
        {
            loanInsuranceFeeMonthly = loanInsuranceFee / 12;
        }

        // total monthly payment
        double totalMontlyPayment = paymentPI + Mortgage.FeeHOAMonthly + taxFeeMonthly + homeownerInsuranceFeeMonthly + loanInsuranceFeeMonthly;

        // loan approved or denied
        double loanApprovalPercent = 0.25;
        bool loanApproval = userMonthlySalary * loanApprovalPercent > totalMontlyPayment;
        double incomePaymentDifference = totalMontlyPayment - userMonthlySalary;
        string approvalString = "Congratulations, your loan has been approved!";
        string denialString = "We are sad to inform you that your loan request has been denied.";
        string denialReasonString = $"The monthly payment required ({totalMontlyPayment}) exceeds your monthly income ({userMonthlySalary}) by {incomePaymentDifference}.";
        string downpaymentSuggestionString = $"We recommend you increase your downpayment.";
        string searchNewHomeString = "We recommend you find a more affordable house.";
        string loanDetails = $"Based on a principal of {principal:C2}, interest rate of {Mortgage.InterestRate:P3}, " +
                                    $"payments per year {Mortgage.PmtPerYear}, and term of {Mortgage.Term} years, " +
                                    $"the calculated principle and interest payment is {paymentPI:C2}. " +
                                    $"\n\nThe summary of fees is shown below: " +
                                    $"\nLoan origination fee: {originFee:C2}" +
                                    $"\nTax fee monthly: {taxFeeMonthly:C2}" +
                                    $"\nHomeowner's insurance fee monthly: {homeownerInsuranceFeeMonthly:C2} " +
                                    $"\nHOA fee monthly: {Mortgage.FeeHOAMonthly:C2}" +
                                    $"\nLoan insurance fee monthly: {loanInsuranceFeeMonthly:C2}" +
                                    $"\n\nTotal monthly payment: {totalMontlyPayment:C2}";

        if (loanApproval == true)
        {
            System.Console.WriteLine(approvalString);
            // payment breakdown
            System.Console.WriteLine(loanDetails);
        }
        else
        {
            System.Console.WriteLine(denialString);
            System.Console.WriteLine(loanDetails);
          
           // suggestion if 20% downpayment does not yield total payment below 25% monthly income, find more affordable home; else more downpayment
            double twentyPercentDownpayment = 0.2 * prePrincipal;
            double newPrePrincipal = prePrincipal - twentyPercentDownpayment;
            double newPrincipal = newPrePrincipal + (originFeePercent * newPrePrincipal) + closingCosts;
            double newPayment = MortgageCalculatorLogic.MortgageCalculations.MonthlyPaymentPI(newPrincipal, Mortgage.InterestRate, Mortgage.PmtPerYear, Mortgage.Term);
            if (twentyPercentDownpayment < loanInsurancePercent * newPrePrincipal)
            {
                loanInsuranceFeeMonthly = newPrePrincipal * loanInsuranceFeePercent;;
            }
            else
            {
                loanInsuranceFeeMonthly=0;
            }
            double newTotalMonthlyPayment = newPayment + Mortgage.FeeHOAMonthly + taxFeeMonthly + homeownerInsuranceFeeMonthly + loanInsuranceFeeMonthly;
            bool increaseDownpaymentSolution = newTotalMonthlyPayment < loanApprovalPercent * userMonthlySalary;
            if (increaseDownpaymentSolution)
            {
                System.Console.WriteLine(downpaymentSuggestionString);
            }
            else
            {
                System.Console.WriteLine(searchNewHomeString);
            }
        }
    }
}
