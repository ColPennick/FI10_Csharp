using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZugriffProjektA
{
    internal class SubClass : BaseClass
    {
        private void AccessMethods()
        {
            GetStringPublic();
            GetStringProtectedInternal();
            GetStringProtected();
            GetStringInternal();
            GetStringPrivateProtected();
            //GetStringPrivate();
        }
    }
}
