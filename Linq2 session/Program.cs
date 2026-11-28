using LINQ1;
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


            #region Question 2

            var page2 = ProductList.Skip((1) * 5).Take(5);

            foreach (var product in page2)
            {
                Console.WriteLine($"Product ID: {product.ProductID}, Product Name: {product.ProductName}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion


            #region Question 3

            var price = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            foreach (var product in price)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            }
            Console.WriteLine("--------------------------------------------------------------------------------");

            #endregion

        }
    }
}
