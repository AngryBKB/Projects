using System;
using System.Linq;
using System.Text;

public class Heap<T> {
    private T[] values;
    public int count { get; private set; }
    public int capacity { get; private set; }
    private Func<T, T, bool> compare;


    public Heap(Func<T, T, bool> compare, int capacity = 8) {
        count = 0;
        values = new T[capacity];
        this.capacity = capacity;
        this.compare = compare;
    }

    public void Push(T t) {
        CheckRange();

        values[count++] = t;
        Up();
    }

    public T Pop() {
        if (count > 0) {
            T t = values[0];
            values[0] = values.Last();
            count--;
            
            Down();

            return t;
        }
        
        return default(T);
    }

    public T Top() {
        if (count > 0) {
            return values[0];
        }

        return default(T);
    }

    public void Down() {
        if (count == 0) {
            return;
        }

        T t = values[0];
        for (int i = 0; i < count / 2; i++) {
            T left = values[i * 2 + 1];
            T right = values[i * 2 + 2];
            if (compare(t, left) && compare(t, right)) {
                values[i] = t;
                break;
            }

            if (compare(left, right)) {
                values[i] = left;
            }
            else {
                values[i] = right;
            }
        }
    }

    public void Up() {
        if (count == 0) {
            return;
        }

        int t_index = count - 1;
        T t = values[t_index];
        for (int i = count / 2 - 1; i >= 0;) {
            T u = values[i];
            if (compare(t, u)) {
                break;
            }

            values[t_index] = u;
            t_index = i;
            i = (i - 1) / 2;
        }
    }

    private void CheckRange() {
        if (count == capacity) {
            capacity *= 2;
            T[] temp = new T[capacity];
            for (int i = 0; i < count; i++) {
                temp[i] = values[i];
            }

            values = temp;
        }
    }

    public override string ToString() {
        StringBuilder stringBuilder = new StringBuilder();
        for (int i = 0; i < count; i++) {
            stringBuilder.Append(values[i]);
        }

        return stringBuilder.ToString();
    }
}