using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PracticeHash
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable myHT = new Hashtable();

            myHT.Add(1, "Mohammed");
            myHT.Add(2, "Ibn");
            myHT.Add(3, "Larry");
            myHT.Add(4, "Bom");
           
            myHT.Remove(3);
           
            Console.WriteLine(myHT.Contains(2));
            Console.WriteLine(myHT.Contains(3));
            Console.WriteLine();

            Console.WriteLine(myHT.ContainsKey(1));
            Console.WriteLine(myHT.ContainsKey("1"));
            Console.WriteLine();

            Console.WriteLine(myHT.ContainsValue("Ibn"));
            Console.WriteLine(myHT.ContainsValue("Larry"));
            Console.WriteLine();

            myHT.Clear();

            Console.WriteLine($"\t -Key- \t -Value-");
            foreach (DictionaryEntry i in myHT)
            {
                Console.WriteLine($"\t {i.Key} \t {i.Value}");


            }
            
            Console.ReadKey();
        }

    }
}
