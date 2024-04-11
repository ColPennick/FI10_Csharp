using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZugriffProjektA
{
    internal class SomeClass
    {
        private void AccessMethods()
        {
            BaseClass.GetStringPublic();
            BaseClass.GetStringProtectedInternal();
            //BaseClass.GetStringProtected();
            BaseClass.GetStringInternal();
            //BaseClass.GetStringPrivateProtected();
            //BaseClass.GetStringPrivate();
        }
    }
}
