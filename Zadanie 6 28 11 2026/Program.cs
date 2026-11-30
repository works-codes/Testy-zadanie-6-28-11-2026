namespace Zadanie_6_28_11_2026
{
    internal class Program
{
        static void Main(string[] args)
        { }
        }
    }
public class ShoppingCart
{
    private readonly List<decimal> _prices = new List<decimal>();

    public void AddProduct(string name, decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentException("Cena produktu musi być większa od zera.", nameof(price));
        }

        _prices.Add(price);
    }

    public decimal GetTotalPrice()
    {
        return _prices.Sum();
    }

}