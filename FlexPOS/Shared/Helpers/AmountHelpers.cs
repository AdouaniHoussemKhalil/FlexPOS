namespace FlexPOS.Shared.Helpers
{
    public static class AmountHelpers
    {
        public static string GetFormattedAmount(decimal amount, string currencySymbol, bool symbolOnLeft = true)
        {
            string formattedAmount = amount.ToString("N2");
            return symbolOnLeft ? $"{currencySymbol}{formattedAmount}" : $"{formattedAmount}{currencySymbol}";
        }

        public static decimal CalculateDiscountAmount(decimal initialAmount, decimal discountRate)
        {
            return initialAmount * discountRate;
        }

        public static (string amount, bool) GetRemainingAmount(decimal givenAmount,decimal amount ,string currencySymbol)
        {
            if (givenAmount <= amount)
            {
                return (amount: $"{amount - givenAmount} {currencySymbol}", true);
            }

            return (amount: $"{givenAmount - amount} {currencySymbol}", false);
        }
    }
}
