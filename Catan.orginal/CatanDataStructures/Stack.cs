using System;
using System.Collections.Generic;
using System.Text;

namespace Catan.DataStructures
{
    public class Stack<T>
    {
        private T[] Values {  get; set; }
        private int Top { get; set; }   //+1 index of the top item

        public Stack() 
        {
            Values = new T[50];
            Top = 0;
        }

        public bool IsFull()
        {
            if (Top >= Values.Length)
            {
                return true;
            }
            return false;
        }

        public void Push(T value)
        {
            if (IsFull())
            {
                throw new InvalidOperationException("Stack is full");
            }
            Values[Top] = value;
            Top++;
        }

        public bool IsEmpty()
        {
            if (Top == 0)
                return true;
            return false;
        }

        public T Pop()
        {
            if ( IsEmpty() )
            {
                throw new InvalidOperationException("Stack is Empty");
            }
            Top--;
            T item = Values[Top];
            Values[Top] = default(T);
            return item;
        }

        public T Peek()
        {
            if ( IsEmpty())
            {
                throw new InvalidOperationException("Stack is empty");
            }
            return Values[Top - 1];
        }

        public void Clear()
        {
            while( Top != 0)
            {
                Top--;
                Values[Top] = default(T);
            }

        }


    }
}
