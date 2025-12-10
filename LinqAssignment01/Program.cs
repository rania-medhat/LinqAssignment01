using System;
using System.Linq;
using System.Collections.Generic;

namespace LinqAssignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerators.GetProducts();
            var categories = ListGenerators.GetCategories();
            var customers = ListGenerators.GetCustomersFromXml("Customers.xml");
            var dictWords = ListGenerators.GetDictionaryWords("dictionary_english.txt");

            // Element Operators
            Console.WriteLine("-- Element Operators --");
            var firstOutOfStock = products.First(p => p.UnitsInStock == 0);
            Console.WriteLine($"First out of stock: {firstOutOfStock.ProductName}");

            var firstPriceOver1000 = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine($"First product > 1000: {(firstPriceOver1000 is null ? "null" : firstPriceOver1000.ProductName)}");

            int[] Arr = {5,4,1,3,9,8,6,7,2,0};
            var secondGreaterThan5 = Arr.Where(n => n > 5).ElementAtOrDefault(1); // 0 if not found
            Console.WriteLine($"Second number > 5: {secondGreaterThan5}");

            // Aggregate Operators
            Console.WriteLine("\n-- Aggregate Operators --");
            var oddCount = Arr.Count(n => n % 2 != 0);
            Console.WriteLine($"Number of odd numbers: {oddCount}");

            var customerOrderCounts = customers.Select(c => new { c.CustomerID, c.CompanyName, OrderCount = c.Orders.Count });
            Console.WriteLine("Customer order counts:");
            foreach (var c in customerOrderCounts) Console.WriteLine($"{c.CustomerID} ({c.CompanyName}): {c.OrderCount}");

            var categoryProductCounts = products.GroupBy(p => p.CategoryName).Select(g => new { Category = g.Key, Count = g.Count() });
            Console.WriteLine("Category product counts:");
            foreach (var g in categoryProductCounts) Console.WriteLine($"{g.Category}: {g.Count}");

            var totalNumbers = Arr.Sum();
            Console.WriteLine($"Total of numbers: {totalNumbers}");

            var totalChars = dictWords.Sum(w => w.Length);
            Console.WriteLine($"Total characters in dictionary words: {totalChars}");

            var shortest = dictWords.Min(w => w.Length);
            var longest = dictWords.Max(w => w.Length);
            var avgLength = dictWords.Average(w => w.Length);
            Console.WriteLine($"Shortest word length: {shortest}");
            Console.WriteLine($"Longest word length: {longest}");
            Console.WriteLine($"Average word length: {avgLength:F2}");

            var totalUnitsByCategory = products.GroupBy(p => p.CategoryName).Select(g => new { Category = g.Key, TotalUnits = g.Sum(x => x.UnitsInStock) });
            Console.WriteLine("Total units in stock by category:");
            foreach (var x in totalUnitsByCategory) Console.WriteLine($"{x.Category}: {x.TotalUnits}");

            var cheapestByCategory = products.GroupBy(p => p.CategoryName).Select(g => new { Category = g.Key, Cheapest = g.Min(p => p.UnitPrice) });
            Console.WriteLine("Cheapest price by category:");
            foreach (var x in cheapestByCategory) Console.WriteLine($"{x.Category}: {x.Cheapest}");

            var cheapestProductsPerCategory = from p in products
                                              group p by p.CategoryName into g
                                              let min = g.Min(p2 => p2.UnitPrice)
                                              select new { Category = g.Key, Products = g.Where(p2 => p2.UnitPrice == min).Select(p2 => p2.ProductName) };
            Console.WriteLine("Products with cheapest price per category:");
            foreach (var grp in cheapestProductsPerCategory) Console.WriteLine($"{grp.Category}: {string.Join(", ", grp.Products)}");

            var mostExpensiveByCategory = products.GroupBy(p => p.CategoryName).Select(g => new { Category = g.Key, MostExpensive = g.Max(p => p.UnitPrice) });
            Console.WriteLine("Most expensive price by category:");
            foreach (var x in mostExpensiveByCategory) Console.WriteLine($"{x.Category}: {x.MostExpensive}");

            var mostExpensiveProductsPerCategory = from p in products
                                                   group p by p.CategoryName into g
                                                   let max = g.Max(p2 => p2.UnitPrice)
                                                   select new { Category = g.Key, Products = g.Where(p2 => p2.UnitPrice == max).Select(p2 => p2.ProductName) };
            Console.WriteLine("Products with most expensive price per category:");
            foreach (var grp in mostExpensiveProductsPerCategory) Console.WriteLine($"{grp.Category}: {string.Join(", ", grp.Products)}");

            var avgPriceByCategory = products.GroupBy(p => p.CategoryName).Select(g => new { Category = g.Key, Avg = g.Average(p => p.UnitPrice) });
            Console.WriteLine("Average price by category:");
            foreach (var x in avgPriceByCategory) Console.WriteLine($"{x.Category}: {x.Avg:F2}");

            // Ordering Operators
            Console.WriteLine("\n-- Ordering Operators --");
            var productsByName = products.OrderBy(p => p.ProductName);
            Console.WriteLine("Products sorted by name:"); foreach (var p in productsByName) Console.WriteLine(p.ProductName);

            string[] wordsCI = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var ciSorted = wordsCI.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Case-insensitive sort:"); foreach (var w in ciSorted) Console.WriteLine(w);

            var productsByStockDesc = products.OrderByDescending(p => p.UnitsInStock);
            Console.WriteLine("Products by units in stock (desc):"); foreach (var p in productsByStockDesc) Console.WriteLine($"{p.ProductName}: {p.UnitsInStock}");

            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var digitsSorted = digits.OrderBy(s => s.Length).ThenBy(s => s);
            Console.WriteLine("Digits sorted by length then name:"); foreach (var d in digitsSorted) Console.WriteLine(d);

            var wordsSortedByLenThenCI = wordsCI.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Words sorted by length then case-insensitive:"); foreach (var w in wordsSortedByLenThenCI) Console.WriteLine(w);

            var productsByCategoryThenPriceDesc = products.OrderBy(p => p.CategoryName).ThenByDescending(p => p.UnitPrice);
            Console.WriteLine("Products by category then price (desc):"); foreach (var p in productsByCategoryThenPriceDesc) Console.WriteLine($"{p.CategoryName} - {p.ProductName}: {p.UnitPrice}");

            var wordsSortedByLenThenCIDesc = wordsCI.OrderBy(s => s.Length).ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Words sorted by length then case-insensitive descending:"); foreach (var w in wordsSortedByLenThenCIDesc) Console.WriteLine(w);

            var digitsSecondLetterIReversed = digits.Where(s => s.Length >= 2 && s[1] == 'i').Reverse();
            Console.WriteLine("Digits with second letter 'i' reversed:"); foreach (var d in digitsSecondLetterIReversed) Console.WriteLine(d);

            // Transformation Operators
            Console.WriteLine("\n-- Transformation Operators --");
            var productNames = products.Select(p => p.ProductName);
            Console.WriteLine("Product names:"); foreach (var n in productNames) Console.WriteLine(n);

            string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var upperLower = words2.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            Console.WriteLine("Upper / Lower:"); foreach (var x in upperLower) Console.WriteLine($"{x.Upper} / {x.Lower}");

            var someProps = products.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            Console.WriteLine("Some product properties:"); foreach (var p in someProps) Console.WriteLine($"{p.ProductID}: {p.ProductName} - {p.Price}");

            var inPlace = Arr.Select((value, index) => new { value, InPlace = value == index });
            Console.WriteLine("Value in-place?"); foreach (var x in inPlace) Console.WriteLine($"{x.value}: in-place? {x.InPlace}");

            int[] numbersA = {0,2,4,5,6,8,9};
            int[] numbersB = {1,3,5,7,8};
            var pairs = from a in numbersA from b in numbersB where a < b select (a, b);
            Console.WriteLine("Pairs where a < b:"); foreach (var (a,b) in pairs) Console.WriteLine($"{a} is less than {b}");

            var ordersUnder500 = customers.SelectMany(c => c.Orders).Where(o => o.Total < 500.00m);
            Console.WriteLine("Orders under 500:"); foreach (var o in ordersUnder500) Console.WriteLine($"{o.OrderID}: {o.Total}");

            var orders1998OrLater = customers.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
            Console.WriteLine("Orders from 1998 or later:"); foreach (var o in orders1998OrLater) Console.WriteLine($"{o.OrderID}: {o.OrderDate:d}");
        }
    }
}
