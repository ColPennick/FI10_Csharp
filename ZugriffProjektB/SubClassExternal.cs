using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZugriffProjektA;

namespace ZugriffProjektB
{
    internal class SubClassExternal : BaseClass
    {
        private void AccessMethods()
        {
            BaseClass.GetStringPublic();
            BaseClass.GetStringProtectedInternal();
            BaseClass.GetStringProtected();
            //BaseClass.GetStringInternal();
            //BaseClass.GetStringPrivateProtected();
            //BaseClass.GetStringPrivate();
        }
    }
}
