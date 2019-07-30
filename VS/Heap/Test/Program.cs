using System;
using System.Collections.Generic;
using System.Linq;

namespace Test {
    internal class Program {
        public static void Main(string[] args) {
            MaxHeap<int, int> heap = new MaxHeap<int, int>(i => i);
            HashSet<int> hashSet = new HashSet<int>();
            Random random = new Random();

            for (int i = 0; i < 100; i++) {
                int r = random.Next(-20000, 10000);
                if (hashSet.Add(r)) {
                    heap.Push(r);
                }
            }

            while (heap.count > 0) {
                int r = heap.Pop();
                if (!hashSet.Remove(r)) {
                    break;
                }
                
                Console.Write(r + "   ");
            }

            Console.WriteLine();
            Console.WriteLine("hashset count: " + hashSet.Count);
        }
    }
}