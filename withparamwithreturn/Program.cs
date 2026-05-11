using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace withparamwithreturn
{
    internal class Program
    {
        //withparameters and with return values
        public string name(string name)
        {
           
            return name;
        }
        static void Main(string[] args)
        {
            Program p = new Program();

            string result = p.name("Sirisha");

            Console.WriteLine("Name is: " + result);
        }
    }
}
