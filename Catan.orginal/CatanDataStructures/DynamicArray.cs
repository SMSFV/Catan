using System;
using System.Collections.Generic;

    namespace Catan.DataStructures
    {
        public class DynamicArray<T>
        {
            private T[] items;

            public int Count { get; private set; }

            public int Capacity
            {
                get { return items.Length; }
            }

            public DynamicArray()
            {
                items = new T[4];
                Count = 0;
            }

            public void Add(T item)
            {
                if (Count >= Capacity)
                {
                    Resize();
                }

                items[Count] = item;
                Count++;
            }

            private void Resize()
            {
                T[] newItems = new T[Capacity * 2];

                for (int i = 0; i < Count; i++)
                {
                    newItems[i] = items[i];
                }

                items = newItems;
            }

            public T Get(int index)
            {
                CheckIndex(index);
                return items[index];
            }

            public void Set(int index, T value)
            {
                CheckIndex(index);
                items[index] = value;
            }

            public void RemoveAt(int index)
            {
                CheckIndex(index);

                for (int i = index; i < Count - 1; i++)
                {
                    items[i] = items[i + 1];
                }

                Count--;
                items[Count] = default(T);
            }

            public void Clear()
            {
                for (int i = 0; i < Count; i++)
                {
                    items[i] = default(T);
                }
                Count = 0;
            }

            public bool Contains(T item)
            {
                for (int i = 0; i < Count; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(items[i], item))
                    {
                        return true;
                    }
                }

                return false;
            }

            public int IndexOf(T item)
            {
                for (int i = 0; i < Count; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(items[i], item))
                    {
                        return i;
                    }
                }

                return -1;
            }
            private void CheckIndex(int index)
            {
                if (index < 0 || index >= Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index),"Index is out of range.");
                }
            }
        }
    }