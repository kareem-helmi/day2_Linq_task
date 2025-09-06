using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using static day10_G01.ListGenerators;

namespace day10_G01
{
    internal class Program
    {
        static void Main()
        {
            #region Restriction Operators
            //  1- Find all products that are out of stock
            var result1 = ProductList.Where(p => p.UnitsInStock == 0);
            Console.WriteLine("Products that are out of stock:");
            foreach (var product in result1)
                Console.WriteLine(product.ProductName);

            //  2- Find all products that are in stock and cost more than 3.00 per unit
            var result2 = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            Console.WriteLine("\nProducts that are in stock and cost more than 3.00 per unit:");
            foreach (var product in result2)
                Console.WriteLine(product.ProductName);

            //  3- Returns digits whose name is shorter than their value
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result3 = Arr.Where((digit, index) => digit.Length < index);
            Console.WriteLine("\nDigits whose name is shorter than their value:");
            foreach (var digit in result3)
                Console.WriteLine(digit);
            #endregion

            #region Element Operators
            //  4- Get first Product out of Stock
            var result4 = ProductList.First(p => p.UnitsInStock == 0);
            Console.WriteLine($"\nFirst product out of stock: {result4.ProductName}");

            //  5- Return the first product whose Price > 1000, unless there is no match, in which case null
            var result5 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            if (result5 == null)
                Console.WriteLine("\nNo product has price greater than 1000");
            else
                Console.WriteLine($"\nFirst product whose price > 1000: {result5.ProductName}");

            //  6- Retrieve the second number greater than 5
            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result6 = Arr1.Where(n => n > 5).Skip(1).First();
            Console.WriteLine($"\nSecond number greater than 5: {result6}");
            #endregion

            #region Aggregate Operators
            //  7- Uses Count to get the number of odd numbers in the array
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result7 = Arr2.Count(n => n % 2 != 0);
            Console.WriteLine($"\nNumber of odd numbers: {result7}");

            //  8- Return a list of customers and how many orders each has
            var result8 = CustomerList.Select(c => new { c.Name, OrdersCount = c.Orders.Length });
            Console.WriteLine("\nCustomers and how many orders each has:");
            foreach (var c in result8)
                Console.WriteLine($"{c.Name} - {c.OrdersCount} orders");

            //  9- Return a list of categories and the number of products in each category
            var result9 = ProductList.GroupBy(p => p.Category)
                                     .Select(g => new { Category = g.Key, Count = g.Count() });
            Console.WriteLine("\nCategories and product counts:");
            foreach (var g in result9)
                Console.WriteLine($"{g.Category} - {g.Count} products");

            //  10- Get the total of all numbers in an array
            var result10 = Arr2.Sum();
            Console.WriteLine($"\nSum of numbers in Arr2: {result10}");

            //  11- Get the total units in stock for each product category
            var result11 = ProductList.GroupBy(p => p.Category)
                                      .Select(g => new { g.Key, TotalStock = g.Sum(p => p.UnitsInStock) });
            Console.WriteLine("\nTotal stock per category:");
            foreach (var g in result11)
                Console.WriteLine($"{g.Key} - {g.TotalStock}");

            //  12- Get the cheapest price among each category’s products
            var result12 = ProductList.GroupBy(p => p.Category)
                                      .Select(g => new { g.Key, Cheapest = g.Min(p => p.UnitPrice) });
            Console.WriteLine("\nCheapest product per category:");
            foreach (var g in result12)
                Console.WriteLine($"{g.Key} - {g.Cheapest}");

            //  13- Get the most expensive price among each category’s products
            var result13 = ProductList.GroupBy(p => p.Category)
                                      .Select(g => new { g.Key, MostExpensive = g.Max(p => p.UnitPrice) });
            Console.WriteLine("\nMost expensive product per category:");
            foreach (var g in result13)
                Console.WriteLine($"{g.Key} - {g.MostExpensive}");

            //  14- Get the average price of each category’s products
            var result14 = ProductList.GroupBy(p => p.Category)
                                      .Select(g => new { g.Key, AvgPrice = g.Average(p => (double)p.UnitPrice) });
            Console.WriteLine("\nAverage price per category:");
            foreach (var g in result14)
                Console.WriteLine($"{g.Key} - {g.AvgPrice:F2}");

            //  15- Get the length of the shortest word in dictionary_english.txt
            string[] dict = File.ReadAllLines("dictionary_english.txt");
            var result15 = dict.Min(w => w.Length);
            Console.WriteLine($"\nShortest word length in dictionary: {result15}");

            //  16- Get the length of the longest word in dictionary_english.txt
            var result16 = dict.Max(w => w.Length);
            Console.WriteLine($"\nLongest word length in dictionary: {result16}");

            //  17- Get the average length of the words in dictionary_english.txt
            var result17 = dict.Average(w => w.Length);
            Console.WriteLine($"\nAverage word length in dictionary: {result17:F2}");
            #endregion

            #region Ordering Operators
            //  18- Sort a list of products by name
            var result18 = ProductList.OrderBy(p => p.ProductName);
            Console.WriteLine("\nProducts sorted by name:");
            foreach (var p in result18)
                Console.WriteLine(p.ProductName);

            //  19- Uses a custom comparer to do a case-insensitive sort of the words
            string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result19 = words.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("\nCase-insensitive sorted words:");
            foreach (var w in result19)
                Console.WriteLine(w);

            //  20- Sort products by units in stock descending
            var result20 = ProductList.OrderByDescending(p => p.UnitsInStock);
            Console.WriteLine("\nProducts sorted by stock (descending):");
            foreach (var p in result20)
                Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

            //  21- Sort digits by length then alphabetically
            var result21 = Arr.OrderBy(w => w.Length).ThenBy(w => w);
            Console.WriteLine("\nDigits sorted by length then alphabetically:");
            foreach (var w in result21)
                Console.WriteLine(w);

            //  22- Digits whose 2nd letter is 'i', reversed order
            var result22 = Arr.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            Console.WriteLine("\nDigits whose 2nd letter is 'i' (reversed):");
            foreach (var d in result22)
                Console.WriteLine(d);
            #endregion

            #region Partitioning Operators
            //  23- Get the first 3 orders from customers in Washington
            var result23 = CustomerList.Where(c => c.City == "Washington")
                                       .SelectMany(c => c.Orders)
                                       .Take(3);
            Console.WriteLine("\nFirst 3 orders from Washington:");
            foreach (var o in result23)
                Console.WriteLine($"OrderID: {o.Id}");

            //  24- Get all but the first 2 orders from customers in Washington
            var result24 = CustomerList.Where(c => c.City == "Washington")
                                       .SelectMany(c => c.Orders)
                                       .Skip(2);
            Console.WriteLine("\nAll but first 2 orders from Washington:");
            foreach (var o in result24)
                Console.WriteLine($"OrderID: {o.Id}");

            //  25- Return elements until number < index
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result25 = numbers.TakeWhile((n, i) => n >= i);
            Console.WriteLine("\nNumbers until n < index:");
            foreach (var n in result25)
                Console.WriteLine(n);

            //  26- Get elements starting from first divisible by 3
            var result26 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine("\nNumbers starting from first divisible by 3:");
            foreach (var n in result26)
                Console.WriteLine(n);
            #endregion

            #region Quantifiers
            //  27- Any word in dictionary contains "ei"
            var result27 = dict.Any(w => w.Contains("ei"));
            Console.WriteLine($"\nAny word contains 'ei': {result27}");

            //  28- Categories that have at least one product out of stock
            var result28 = ProductList.GroupBy(p => p.Category)
                                      .Where(g => g.Any(p => p.UnitsInStock == 0));
            Console.WriteLine("\nCategories with at least one product out of stock:");
            foreach (var g in result28)
                Console.WriteLine(g.Key);

            //  29- Categories that have all products in stock
            var result29 = ProductList.GroupBy(p => p.Category)
                                      .Where(g => g.All(p => p.UnitsInStock > 0));
            Console.WriteLine("\nCategories with all products in stock:");
            foreach (var g in result29)
                Console.WriteLine(g.Key);
            #endregion
        }
    }
}
