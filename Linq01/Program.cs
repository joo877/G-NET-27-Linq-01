namespace Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //        var result = Source.ProductList
            //.Where(p => p.Category == "Seafood")
            //.Select(p => new { p.ProductName, p.UnitPrice });

            //        foreach (var p in result)
            //            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}"); 
            #endregion

            #region Q2
            //var result = Source.ProductList.Select(p => p.ProductName);

            //foreach (var name in result)
            //    Console.WriteLine(name);
            #endregion

            #region Q3
            //        var result = Source.ProductList
            //.OrderBy(p => p.UnitPrice)
            //.Select(p => new { p.ProductName, p.UnitPrice });
            //        foreach (var p in result)
            //            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q4
            //        var result = Source.ProductList
            //.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            //        foreach (var p in result)
            //            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q5
            //        var result = Source.ProductList
            //.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            //        foreach (var p in result)
            //            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q6
            //        var result = Source.ProductList
            //.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});

            //        foreach (var p in result)
            //            Console.WriteLine($"{p.Name} - {p.Price} - {p.StockStatus}");
            #endregion

            #region Q7
            //        var result = Source.ProductList
            //.Select((p, index) => new
            //{
            //    Index = index + 1,
            //    Name = p.ProductName
            //});

            //        foreach (var p in result)
            //            Console.WriteLine($"{p.Index}. {p.Name}");
            #endregion

            #region Q8

            //        var result = Source.ProductList
            //.OrderBy(p => p.Category)
            //.ThenByDescending(p => p.UnitPrice);
            //        foreach (var p in result)
            //            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q9
            //        var result = Source.ProductList
            //.Where(p => p.Category == "Beverages")
            //.OrderByDescending(p => p.UnitsInStock)
            //.Select(p => new { p.ProductName, p.UnitsInStock });
            //        foreach (var p in result)
            //            Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            #endregion

            #region Q10
            //        var result =
            //from o in Order
            //where o.OrderDate.Year >= 1997
            //select new
            //{
            //    o.CustomerID,
            //    o.OrderDate
            //};
            #endregion

            #region Q11
            //        var result = Source.ProductList
            //.Select((p, i) => new { Position = i + 1, p.ProductName });
            //        foreach (var p in result)
            //        {
            //            Console.WriteLine($"{p.Position}. {p.ProductName}");
            //        }
            #endregion

            #region Q12
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in result)
            //    Console.WriteLine(word);
            #endregion

            #region Q13
            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits
            //    .Where(w => w.Length > 1 && w[1] == 'i')
            //    .Reverse();
            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion

        }
    }
}
