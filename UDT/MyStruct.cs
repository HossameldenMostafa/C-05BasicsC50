using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.UDT
{
    internal struct MyStruct
    {
        // Value Type -> Stack
        public int Id;

        public int MyProperty { get; set; }

        public static void Test()
        {

        }

        public MyStruct()
        {
            
        }
        const int Grade = 10;

    }
}
