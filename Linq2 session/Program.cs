using LINQ1;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using static LINQ1.Source;
using static System.Runtime.InteropServices.JavaScript.JSType;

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


            #region Question 9
            Console.WriteLine("--------------------------------------------------------------------------------");
            Customer[] Customers = new Customer[]
           {
                new Customer
                {
                    CustomerID = "1",
                    Country = "Egypt",
                    Orders = new Order[0]
                },
                new Customer
                {
                    CustomerID = "2",
                    Country = "Egypt",
                    Orders = new Order[0]
                },
                new Customer
                {
                    CustomerID = "3",
                    Country = "USA",
                    Orders = new Order[0]
                }
           };

            var Country = from c in Customers
                          group c by c.Country into countryGroup
                          select new
                          {
                              Country = countryGroup.Key,
                              Count = countryGroup.Count(),
                              TotalOrderValue = countryGroup.Sum(c => c.Orders.Sum(o => o.Total))
                          };

            foreach (var country in Country)
            {
                Console.WriteLine($"Country: {country.Country}, Customer Count: {country.Count}, Total Order Value: {country.TotalOrderValue}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion



            #region Question 10

            int totalUnits = ProductList.Sum(p => (int)p.UnitsInStock);    

            Console.WriteLine($"Total Units in Stock: {totalUnits}");

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion

            #region Question 11

            decimal max = ProductList.Max(p => p.UnitPrice);

            Console.WriteLine($"MOST EXPENSIVE product price: {max}");

            decimal min = ProductList.Min(p => p.UnitPrice);

            Console.WriteLine($"MOST CHEAPEST product price: {min}");

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion


            #region Question 12

            foreach (var c in ProductList.Select(p => p.Category).Distinct())
                Console.WriteLine(c);

            #endregion



            #region Question 13

            Console.WriteLine("--------------------------------------------------------------------------------");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            Console.WriteLine(string.Join(", ", setA.Except(setB)));
            #endregion


            #region Question 14

            Console.WriteLine("--------------------------------------------------------------------------------");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            Console.WriteLine(string.Join(", ",
          list1.Except(list2, StringComparer.OrdinalIgnoreCase)));

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion

            #region Question 15

            var productDict = ProductList.ToDictionary(p => p.ProductID);
            if (productDict.TryGetValue(18, out var p18))
                Console.WriteLine($"{p18.ProductID}: {p18.ProductName} - {p18.UnitPrice}");
            else
                Console.WriteLine("Product 18 not found");

            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion

            #region Question 16

            var firstOver50 = ProductList.First(p => p.UnitPrice > 50);
            Console.WriteLine($"{firstOver50.ProductName} - {firstOver50.UnitPrice}");
            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion


            #region Question 17

            var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(firstOver500 == null ? "null (no product over $500)" : $"{firstOver500.ProductName} - {firstOver500.UnitPrice}");
            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion

            #region Question 18
           
            foreach (var line in Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}"))
                Console.WriteLine(line);

            #endregion

            #region Question 19
            Console.WriteLine("--------------------------------------------------------------------------------");
          
            Console.WriteLine(string.Join(", ", Enumerable.Range(1, 30).Where(n => n % 2 == 0)));
            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion


            #region Question 20
            var combined = ProductList.Take(3).Select(p => p.ProductName)
                       .Concat(CustomerList .Take(3).Select(c => c.CustomerName));
            foreach (var s in combined)
                Console.WriteLine(s);
            Console.WriteLine("--------------------------------------------------------------------------------");
            #endregion

            #region Question 21
            var sold = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CustomerName}");
            foreach (var s in sold)
                Console.WriteLine(s);
            #endregion
        }





    }
}
