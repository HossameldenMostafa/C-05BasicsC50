using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.UDT
{
    internal interface IMyInterface
    {
        // Prince

        // Signature of Method
        void Test();

        int MyProperty { get; set; }

        // C# 8.0 , 9.0
        // Default Implemented Method
        public static void Display()
        {

        }
    }
}
