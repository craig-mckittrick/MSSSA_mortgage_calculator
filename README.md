# MSSSA_mortgage_calculator

## Planning Steps

### Inputs
[] principal
[] annual interest rate
[] number of payments per year
[] term (number of years)
[] down payment
[] market value
[] HOA fee

## Logic and/or Calculations
[] origination fee (1% of principal)
[] taxes and closing costs combined ($2,500)
[] loan insurance requirement (<10% equity)
[] taxes (1.25%)
[] insurance (0.75%)
[] payment
[] loan approved or denied
[] suggestion: increase down payment or find more affordable home
[] payment breakdown

### Outputs
[] loan approved or denied
[] suggestion: increase down payment or find more affordable home
[] payment breakdown

### Test Solution
[] Test

### Verify Functional Requirements Are Met
[] Calculate for fixed-rate loan
[] Calculate terms for 15 or 30 years
[] Determine total loan value
- Purchase Price
- Down Payment
- Origination Fee 1%
- $2,500 for taxes and closing costs
[] Display equity
- Purchase Price
- Market Value
- Down Payment
[] Loan Insurance
- Required when equity below 10%
- Calculated at 1 percent of initial loan value divided evenly per year
[] HOA Fees
[] Escrow for taxes and insurance based on initial home value
- Taxes 1.25%
- Insurance 0.75%
[] Payment as percentage of buyer's monthly income
- Loan denied if above 25%
- Suggestion if denied (e.g., increase down payment or find more affordable home)
[] Correct Monthly Payment Breakdown
