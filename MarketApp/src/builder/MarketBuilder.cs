class MarketBuilder
{
    private Market market = new Market();

    public MarketBuilder AddStand(Stand stand)
    {
        market.AddStand(stand);
        return this;
    }

    public Market Build()
    {
        return market;
    }
}