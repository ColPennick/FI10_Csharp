using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZugriffProjektA
{
    public class BaseClass
    {
        public static string GetStringPublic()
        {
            return "This is a public method";
        }

        protected internal static string GetStringProtectedInternal()
        {
            return "This is a protected internal method";
        }

        protected  static string GetStringProtected()
        {
            return "This is a protected method";
        }

        internal static string GetStringInternal()
        {
            return "This is an internal method";
        }

        private protected static string GetStringPrivateProtected()
        {
            return "This is a private protected method";
        }

        private static string GetStringPrivate()
        {
            return "This is a private method";
        }

        private void AccessMethods()
        {
            GetStringPublic();
            GetStringProtectedInternal();
            GetStringProtected();
            GetStringInternal();
            GetStringPrivateProtected();
            GetStringPrivate();
        }
    }
}
