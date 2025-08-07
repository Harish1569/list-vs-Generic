using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace list_vs_Generic
{

    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList list=new ArrayList();
            list.Add(1);
            list.Add("harish");
            list.Add(3.187);
           // foreach(int i in list)
           // {
           //Console.WriteLine(i);
           // }
            int num = (int)list[0];
            Console.WriteLine(num);
            string nam=(string)list[1];
            Console.WriteLine(nam);
            Console.WriteLine("*************");
            Console.WriteLine("using generic list");

            List<string>names=new List <string>();
            names.Add("harish");
            names.Add("pavan");
            names.Add("same");
            foreach(string name in names)
            {
                Console.WriteLine(name);
            }
            string firstname=names[0];
            Console.Write(firstname);
        }
    }
}
