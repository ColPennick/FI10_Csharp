using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Singleton
{
    // Druckerwarteschlange
    internal class PrinterQueue
    {
        private static PrinterQueue instance;

        private List<String> queue = new List<String>();

        private PrinterQueue()
        {
            
        }

        public static PrinterQueue Instance
        { 
            get
            {
                if (instance == null)
                {
                    instance = new PrinterQueue();
                }
                return instance;
            } 
        }
    }
}
