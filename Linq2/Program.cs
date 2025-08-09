using ASSLINQ;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Linq2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Element Operators
            #region 1
            var pList = ListGenerators.ProductList;
            var result = pList.Where(p => p.UnitsInStock == 0).FirstOrDefault();
            Console.WriteLine(result);
            #endregion
            #region 2
            var product = pList.Where(p => p.UnitPrice > 1000).FirstOrDefault();
            if (product != null)
                Console.WriteLine(product);
            else
                Console.WriteLine("Not Found");
            #endregion
            #region 3
            int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var second = arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(second);
            #endregion
            #endregion
            #region  Aggregate Operator
            #region 1
            int[] array = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int countOdd = array.Count(n => n % 2 != 0);
            Console.WriteLine(countOdd);
            #endregion
            #region 2
            var customers = ListGenerators.CustomerList;
            var customerOrders = customers.Select(c => new
            {
                customerName = c.CustomerName,
                OrderCount = c.Orders.Count()
            });
            foreach (var item in customerOrders)
            {
                Console.WriteLine($"{item.customerName} : { item.OrderCount}");
            }
            Console.WriteLine("---------");
            #endregion
            #region 3
            var catCount = pList.GroupBy(p => p.Category).Select(g => new
            {
                Category = g.Key,
                ProductCount = g.Count()
            });
            foreach (var item in catCount)
                Console.WriteLine($"{item.Category} : {item.ProductCount}");
            #endregion
            #region 4
            int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            Console.WriteLine(arr2.Sum());
            #endregion
            #region 5
            string[] words = File.ReadAllLines("dictionary_english.txt");
            int totalChars = words.Sum(words => words.Length);
            Console.WriteLine(totalChars);
            #endregion
            #region 6
            int shortenword = words.Min(words => words.Length);
            Console.WriteLine(shortenword);
            #endregion
            #region 7
            int Longestword = words.Max(words => words.Length);
            Console.WriteLine(Longestword);
            #endregion
            #region 8
            double avgLength = words.Average(words => words.Length);
            Console.WriteLine(avgLength);
            #endregion
            #region 9
            var totalInStockByCat = pList.GroupBy(p => p.Category).Select(g => new {
                category = g.Key,
                TotalInStock = g.Sum(p => p.UnitsInStock)
            });
            foreach (var item in totalInStockByCat)
                Console.WriteLine($"{item.category} : {item.TotalInStock}");
            #endregion
            #region 10
            var cheapestByCat = pList.GroupBy(p => p.Category).Select(g => new {
                Category = g.Key,
                cheapestPrice = g.Min(p => p.UnitPrice)
            });
            Console.WriteLine("------");
            foreach (var item in cheapestByCat)
                Console.WriteLine($"{item.Category} : {item.cheapestPrice}");
            #endregion
            #region 11
            var totalunitsPerCat = from p in pList
                                   group p by p.Category into g
                                   select new {
                                       Category = g.Key,
                                       TotalInStock = g.Sum(p => p.UnitsInStock)
                                   };
            foreach (var item in totalunitsPerCat)
                Console.WriteLine($"{item.Category}:{item.TotalInStock}");
            #endregion
            #region 12
            var mostExpensivePerCat = from p in pList
                                      group p by p.Category into g
                                      select new
                                      {
                                          cat = g.Key,
                                          mostExpensive = g.Max(p => p.UnitPrice)
                                      };
            foreach (var item in mostExpensivePerCat)
                Console.WriteLine($"{item.cat}:{item.mostExpensive}");
            #endregion
            #region 13
            var MostExpenPerCat = from p in pList
                                  group p by p.Category into g
                                  let maxPrice = g.Max(p => p.UnitPrice)
                                  from p in g
                                  where p.UnitPrice == maxPrice
                                  select new {
                                      cat = g.Key,
                                      productName = p.ProductName,
                                      price = p.UnitPrice

                                  };
            foreach (var item in MostExpenPerCat)
                Console.WriteLine($"{item.cat} - {item.productName}:{item.price}");
            #endregion
            #region 14
            var avgPerCat = from p in pList
                            group p by p.Category into g
                            select new {
                                cat = g.Key,
                                avg = g.Average(p => p.UnitPrice)
                            };
            foreach (var item in avgPerCat)
                Console.WriteLine($"{item.cat}:{item.avg}");
            #endregion
            #endregion
            #region Set Operators
            #region 1
            var uniqueCat = (from p in pList
                             select p.Category).Distinct();
            foreach (var item in uniqueCat)
                Console.WriteLine(item);
            #endregion
            #region 2
            var uniqueFirstLetters = (from p in pList
                                      select p.ProductName[0]).Union
                                     (from c in customers
                                      select c.CustomerName[0]).Distinct();
            foreach (var item in uniqueFirstLetters)
                Console.WriteLine(item);
            #endregion
            #region 3
            var commonFirstLetters = (from p in pList
                                      select p.ProductName[0]).Intersect
                                      (from c in customers
                                       select c.CustomerName[0]);
            foreach (var item in commonFirstLetters)
                Console.WriteLine(item);
            #endregion
            #region 4
            var productOnlyFirstLetters = (from p in pList
                                           select p.ProductName[0]).Except
                          (from c in customers
                           select c.CustomerName[0]);
            foreach (var item in productOnlyFirstLetters)
                Console.WriteLine(item);
            #endregion
            #region 5
            var lastThreeChars = (from p in pList
                                  select p.ProductName.Substring(p.ProductName.Length - 3)).Concat
                          (from c in customers
                           select c.CustomerName.Substring(c.CustomerName.Length - 3));
            foreach (var item in lastThreeChars)
                Console.WriteLine(item);
            #endregion
            #endregion
            #region Partitioning Operators
            #region 1
            var first3OrdersFromWashington = (from c in customers
                                              where c.Region == "WA"
                                              from o in c.Orders
                                              select o).Take(3);
            foreach (var item in first3OrdersFromWashington)
                Console.WriteLine(item);
            #endregion
            #region 2
            var ExeptFrist2OrdersFromWashington = (from c in customers
                                                   where c.Region == "WA"
                                                   from o in c.Orders
                                                   select o).Skip(2);
            foreach (var item in ExeptFrist2OrdersFromWashington)
                Console.WriteLine(item);

            #endregion
            #region 3
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result2 = numbers.TakeWhile((num, Index) => num >= Index);
            foreach (var item in result2)
                Console.WriteLine(item);
            #endregion
            #region 4
            int[] nums = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var res = nums.SkipWhile(num => num % 3 != 0);
            foreach (var item in res)
                Console.WriteLine(item);
            #endregion
            #region 5
            int[] input = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var output = numbers
                .SkipWhile((num, idx) => num >= idx);

            foreach (var n in output)
            {
                Console.WriteLine(n);
            }

            #endregion
            #endregion
            #region Quantifiers
            #region 1
            string[] paragraph = File.ReadAllLines("dictionary_english.txt");

            bool hasEi = paragraph.Any(w => w.Contains("ei"));

            Console.WriteLine(hasEi
                ? "There is at least one word containing 'ei'."
                : "No words contain 'ei'.");
            #endregion
            #region 2
            var output2 = from p in pList
                          group p by p.Category into g
                          where g.Any(prod => prod.UnitsInStock == 0)
                          select new
                          {
                              Category = g.Key,
                              Products = g.ToList()
                          };
            foreach (var item in output2)
            {
                Console.WriteLine(item.Category);
                foreach (var prod in item.Products)
                {
                    Console.WriteLine($"{prod.ProductName} : {prod.UnitsInStock}");
                }
            }
            #endregion
            #region 3
            var result3 = from p in pList
                          group p by p.Category into g
                          where g.All(prod => prod.UnitsInStock > 0)
                          select new
                          {
                              Category = g.Key,
                              Products = g.ToList()
                          };
            foreach (var group in result3)
            {
                Console.WriteLine(group.Category);
                foreach (var prod in group.Products)
                {
                    Console.WriteLine($"{prod.ProductName}:{prod.UnitsInStock}");
                }
            }
            #endregion
            #endregion
            #region Grouping Operators
            #region 1
            List<int> nums2 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var numberGroups = nums2.GroupBy(n => n % 5)
                .Select(g => new { Remainder = g.Key, Numbers = g });
            foreach (var group in numberGroups)
            {
                Console.WriteLine($"Numbers with a remainder of {group.Remainder} when divided by 5:");
                foreach (var num in group.Numbers)
                {
                    Console.WriteLine(num);
                }
                Console.WriteLine();
            }
            #endregion
            #region 2
            var wordGroups = words.GroupBy(w => w[0]).OrderBy(g => g.Key);
            foreach (var group in wordGroups)
            {
                Console.WriteLine(group.Key);
                foreach (var word in group)
                    Console.WriteLine(word);
            }
            #endregion
            #region 3
            String[] strArr = { "from", "salt", "earn", "last", "near", "form" };
            var strGroups = strArr.GroupBy(
                word => string.Concat(word.OrderBy(c => c))
                );
            foreach (var group in strGroups)
            {
                foreach (var word in group)
                    Console.WriteLine(word);
                Console.WriteLine("...");
            }
            #endregion
            #endregion
            #region Transformation Operators
            #region 1
            var productNames = pList.Select(p => p.ProductName);
            foreach (var Name in productNames)
                Console.WriteLine(Name);
            #endregion
            #region 2
            String[] mixedWords = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var wordCases = mixedWords.Select(word => new { 
            Upper = word.ToUpper(),
            Lower = word.ToLower(),
            });
            foreach (var word in wordCases)
                Console.WriteLine($"Uppercase: {word.Upper}, Lowercase: {word.Lower}");
            #endregion
            #region 3
            var projectionResult = pList.Select(p => new
            {
                p.ProductName,
                p.Category,
                p.UnitPrice,
                p.UnitsInStock
            });
            foreach(var item in projectionResult)
                Console.WriteLine($"Name: {item.ProductName}, Category: {item.Category}, Price: {item.UnitPrice}, Stock: {item.UnitsInStock}");
            #endregion
            #region 4
            int[] numArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var equals = numArr.Select((value, index) => new
            {
                number  = value,
                place = (value == index)
            });
            Console.WriteLine("Number: In-place?");
            foreach (var item in equals)
                Console.WriteLine($"{item.number}: {item.place}");
            #endregion
            #endregion
        }
    }
}
