using System;
using System.Collections.Generic;
using System.Text;

namespace Catan.DataStructures
    {
        public class CircularQueue<T>
        {
            private T[] Values;
            private int Front;
            private int Rear;
            private int Count;

            public int Size
            {
                get { return Count; }
            }

            public int Capacity
            {
                get { return Values.Length; }
            }

            public CircularQueue(int capacity = 4)
            {
                if (capacity <= 0)
                    throw new ArgumentException("Capacity must be positive.");

                Values = new T[capacity];

                Front = 0;
                Rear = 0;
                Count = 0;
            }

            public bool IsEmpty()
            {
                return Count == 0;
            }

            public void EnQueue(T item)
            {
                if (Count == Capacity)
                    Resize();

                Values[Rear] = item;

                Rear = (Rear + 1) % Capacity;

                Count++;
            }

            public T DeQueue()
            {
                if (IsEmpty())
                    throw new InvalidOperationException("Queue is empty.");

                T item = Values[Front];

                Values[Front] = default(T);

                Front = (Front + 1) % Capacity;

                Count--;

                return item;
            }

            public T Peek()
            {
                if (IsEmpty())
                    throw new InvalidOperationException("Queue is empty.");

                return Values[Front];
            }

            private void Resize()
            {
                int newCapacity = Capacity * 2;

                T[] newValues = new T[newCapacity];

                for (int i = 0; i < Count; i++)
                {
                    int index = (Front + i) % Capacity;

                    newValues[i] = Values[index];
                }

                Values = newValues;

                Front = 0;
                Rear = Count;
            }

            public void Clear()
            {
                for (int i = 0; i < Count; i++)
                {
                    int index = (Front + i) % Capacity;

                    Values[index] = default(T);
                }

                Front = 0;
                Rear = 0;
                Count = 0;
            }
        }
    }
