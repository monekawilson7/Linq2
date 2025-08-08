using ASSLINQ;
using System;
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
            #endregion
        }
    }
}
