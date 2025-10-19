using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Box<int> BoxIn = new Box<int>();
            BoxIn.Put(228);

            Box<string> BoxString = new Box<string>();
            BoxString.Put("Hello");

            Console.WriteLine(BoxIn.Get());
            Console.WriteLine(BoxString.Get());
        }
    }
    public class Box<T>
    {
        public T _item;

        public void Put(T item)
        {
            _item = item;
        }
        public T Get()
        {
            return _item;
        }
    }   
}
