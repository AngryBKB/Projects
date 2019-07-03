using System;

namespace ParseXlsxs {
    internal class Program {
        public static void Main(string[] args) {
            XlsxHelper.ParseXlsx(args[0], args[1]);
        }
    }
}