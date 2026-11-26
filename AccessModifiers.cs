using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class AccessModifiers
    {
        // Accessible IN This Class ONLY !
        private int Id;

        // Accessible IN The Project [Demo]
        internal int Password;

        // Accessible ANYWHERE
        public string Email;
    }
}
