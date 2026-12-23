namespace SlotMachine
{
    /// <summary>All reel symbols. Payouts increase with rarity/value.</summary>
    public enum SlotSymbol { Cherry, Bell, Bar, Seven }

    public static class SlotSymbolExtensions
    {
        /// <summary>Win payout = bet x multiplier when all 3 reels match.</summary>
        public static int GetPayoutMultiplier(this SlotSymbol symbol) => symbol switch
        {
            SlotSymbol.Cherry => 5,
            SlotSymbol.Bell => 10,
            SlotSymbol.Bar => 20,
            SlotSymbol.Seven => 50,
            _ => 0,
        };
    }
}
