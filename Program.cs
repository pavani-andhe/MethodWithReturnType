using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodWithReturnType
{
    public class MyClass
    {
        public int Add()
        {
            int a, b, c;
             a = 10;
            b = 20;
            c = a + b;
            return c;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
           int res= obj.Add();
            Console.WriteLine(res);
        }
    }
}
