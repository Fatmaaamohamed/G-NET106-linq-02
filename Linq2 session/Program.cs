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


            #region Question 4

            var SeaFoodInStock = ProductList.Where(p => p.Category == "Seafood" ).All(p=>p.UnitsInStock > 0);

            foreach (var product in ProductList.Where(p => p.Category == "Seafood"))
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Units In Stock: {product.UnitsInStock}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");

            #endregion


            #region Question 5

            int[] ids = { 3, 9, 13, 18 };

            bool has9 = ids.Contains(9);
           Console.WriteLine($"Does the array contain 9? {has9}");

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion



            #region Question 6
            var groupbyCategory = ProductList.GroupBy(p => p.Category);

            foreach (var group in groupbyCategory)
            {
                Console.WriteLine($"Category: {group.Key}, Product Count: {group.Count()}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion


            #region Question 7


            var groupbyCategoryNames = ProductList.GroupBy(p => p.Category)
                                                .Select(g => new
                                                {
                                                    Category = g.Key,
                                                    ProductNames = g.Select(p => p.ProductName)
                                                });

            foreach (var group in groupbyCategoryNames)
            {
                Console.WriteLine($"Category: {group.Category}");
                foreach (var productName in group.ProductNames)
                {
                    Console.WriteLine($"Product Name: {productName}");
                }
            }

            Console.WriteLine("--------------------------------------------------------------------------------");

            #endregion



            #region Question 8
            var categoriesWithMoreThan3Products = ProductList.GroupBy(p => p.Category)
                                                            .Where(p => p.Count() > 3)
                                                            .Select(p => p.Key);

            Console.WriteLine("Categories with more than 3 products:");
            foreach (var category in categoriesWithMoreThan3Products)
            {
                Console.WriteLine($"Category: {category}");
            }

            #endregion

        }
    }
}
