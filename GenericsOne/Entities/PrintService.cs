using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GenericsOne.Entities {
    internal class PrintService<T> { // e de um tipo generico (T)

        private T[] _values = new T[10];
        private int _count = 0;

        public void AddValue(T value) {
            if(_count == 10) {
                throw new InvalidOperationException("PrintService is full!");
            }
            _values[_count] = value;
            _count++;
        }
        public T First() {
            if(_values is null) {
                throw new InvalidOperationException("PrintService are empty!");
            }

            return _values[0];
        }
        public void Print() {
            Console.Write($"[");
            for(int i = 0; i < _count - 1; i++) {

                Console.Write(_values[i] + ", ");

            }
            if(_count > 0) {
                Console.Write(_values[_count - 1]);
            }
            Console.WriteLine("]");
        }

    }
}
