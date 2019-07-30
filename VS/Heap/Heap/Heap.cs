using System;
using System.Text;

public class Heap<T> {
    private T[] values;
    
    public int count { get; private set; }
    
    public int capacity { get; private set; }
    
    public Func<T, T, bool> compare { get; protected set; }


    public Heap(Func<T, T, bool> compare, int capacity = 8) {
        count = 0;
        values = new T[capacity];
        this.capacity = capacity;
        this.compare = compare;
    }

    protected Heap(int capacity = 8) {
        count = 0;
        values = new T[capacity];
        this.capacity = capacity;
    }

    public void Push(T t) {
        CheckRange();
        values[count++] = t;
        Up();
    }

    public T Pop() {
        if (count > 0) {
            T t = values[0];
            values[0] = values[--count];
            Down();

            return t;
        }
        
        return default(T);
    }

    public T Top() {
        return count > 0 ? values[0] : default(T);
    }

    public void Down() {
        if (count <= 1) {
            return;
        }

        T t = values[0];
        int i = 0;
        while (i < count / 2) {
            T left = values[i * 2 + 1];
            T right = values[i * 2 + 2];
            if (compare(t, left) && compare(t, right)) {
                break;
            }

            if (compare(left, right)) {
                values[i] = left;
                i = i * 2 + 1;
            }
            else {
                values[i] = right;
                i = i * 2 + 2;
            }
        }
        
        values[i] = t;
    }

    public void Up() {
        if (count <= 1) {
            return;
        }
        
        int i = count - 1;
        T t = values[i];
        int p = (i - 1) / 2;
        while (i > 0) {
            T u = values[p];
            if (compare(u, t)) {
                break;
            }

            values[i] = u;
            i = p;
            p = (p - 1) / 2;
        }
        
        values[i] = t;
    }

    public void Clear() {
        count = 0;
    }

    private void CheckRange() {
        if (count == capacity) {
            capacity *= 2;
            T[] temp = values;
            values = new T[capacity];
            Array.Copy(temp, values, count);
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