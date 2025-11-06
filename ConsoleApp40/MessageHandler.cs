using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp40
{
    delegate void Notifier(string message);
    delegate int Returner(int num);

    internal class MessageHandler
    {
        public void EmailNotify(string m)
        {
            Console.WriteLine($"Email: {m}");
        }
        public void SmsNotify(string m)
        {
            Console.WriteLine($"SMS: {m}");
        }
        public int A(int x)
        {
            Console.WriteLine("A called");
            return x + 1;
        }
        public int B(int x)
        {
            Console.WriteLine("B called");
            return x * 2;
        }
    }

}
