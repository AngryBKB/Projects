using System;

namespace ParseXlsxs {
    internal class Program {
        public static void Main(string[] args) {
            if (args == null || args.Length < 2) {
                return;
            }
            
            XlsxHelper.ParseXlsx(args[0], args[1]);
        }
    }
}