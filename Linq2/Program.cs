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
            var product = ListGenerators.ProductList;
            var result = product.Where(p => p.UnitsInStock == 0).FirstOrDefault();
            Console.WriteLine(result);
            #endregion
            #endregion
        }
    }
}
