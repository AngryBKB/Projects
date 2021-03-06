using System;

namespace ParseXlsxs {
    internal class Program {
        public static void Main(string[] args) {
            if (args.Length < 2) {
                return;
            }

            string nameSpacePre = args.Length >= 3 ? args[2] : "";
            XlsxHelper.ParseXlsx(args[0], args[1], nameSpacePre);
        }
    }
}