namespace _4var.Models
{
    internal class PetrolCalculator
    {
        public decimal CalculatePetrol(decimal distance, decimal consumption)
        {
            return distance * consumption / 100m;
        }

        public decimal FinalPrice(decimal price, decimal distance, decimal consumption)
        {
            var cost = CalculatePetrol(distance, consumption);
            return cost * price;
        }
    }
}
