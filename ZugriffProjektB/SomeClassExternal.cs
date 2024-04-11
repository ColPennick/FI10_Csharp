using ZugriffProjektA;

namespace ZugriffProjektB
{
    internal class SomeClassExternal
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        private void AccessMethods()
        {
            BaseClass.GetStringPublic();
            //BaseClass.GetStringProtectedInternal();
            //BaseClass.GetStringProtected();
            //BaseClass.GetStringInternal();
            //BaseClass.GetStringPrivateProtected();
            //BaseClass.GetStringPrivate();
        }
    }
}
