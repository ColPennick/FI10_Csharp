using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    internal class InterfaceTest : ITest
    {
        private int prop;
        private int val;

        public int Prop {
            get
            {
                return prop;
            }
            set
            {
                prop = value;
            } 
        }

        public InterfaceTest(int v)
        {
            this.val = v;
        }

        public void Show()
        {
            Console.WriteLine(prop);
        }
    }
}
