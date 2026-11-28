using static LINQ1.Source;
namespace Linq2_session
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            var top3 = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var product in top3)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");

            #endregion
        }
    }
}
