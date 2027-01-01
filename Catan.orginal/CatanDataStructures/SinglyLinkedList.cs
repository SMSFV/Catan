using System;
using System.Collections.Generic;

namespace Catan.DataStructures
{
    public class Node<T>
    {
        public T Data { get; set; }
        public Node<T> Next { get; set; }

        public Node(T data)
        {
            Data = data;
            Next = null;
        }
    }

    public class SinglyLinkedList<T>
    {
        private Node<T> Head;

        public int Count { get; private set; }

        public SinglyLinkedList()
        {
            Head = null;
            Count = 0;
        }
        
        public void AddFirst(T item)
        {
            Node<T> newNode = new Node<T>(item);

            newNode.Next = Head;
            Head = newNode;

            Count++;
        }

        public void AddLast(T item)
        {
            Node<T> newNode = new Node<T>(item);

            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                Node<T> current = Head;

                while (current.Next != null)
                {
                    current = current.Next;
                }

                current.Next = newNode;
            }

            Count++;
        }

        public T PopFirst()
        {
            if (Head == null)
                throw new InvalidOperationException("List is empty.");

            T removedItem = Head.Data;

            Head = Head.Next;
            Count--;

            return removedItem;
        }

        public T PopLast()
        {
            if (Head == null)
                throw new InvalidOperationException("List is empty.");

            T removedItem;

            if (Head.Next == null)
            {
                removedItem = Head.Data;
                Head = null;
            }
            else
            {
                Node<T> current = Head;

                while (current.Next.Next != null)
                {
                    current = current.Next;
                }

                removedItem = current.Next.Data;
                current.Next = null;
            }

            Count--;

            return removedItem;
        }

        public Node<T> Find(T item)
        {
            Node<T> current = Head;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Data, item))
                    return current;

                current = current.Next;
            }

            return null;
        }

        public bool Contains(T item)
        {
            return Find(item) != null;
        }

        public bool Remove(T item)
        {
            if (Head == null)
                return false;

            if (EqualityComparer<T>.Default.Equals(Head.Data, item))
            {
                Head = Head.Next;
                Count--;
                return true;
            }

            Node<T> current = Head;

            while (current.Next != null)
            {
                if (EqualityComparer<T>.Default.Equals(current.Next.Data, item))
                {
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        public void Clear()
        {
            Head = null;
            Count = 0;
        }

        public T[] ToArray()
        {
            T[] result = new T[Count];

            Node<T> current = Head;

            for (int i = 0; i < Count; i++)
            {
                result[i] = current.Data;
                current = current.Next;
            }

            return result;
        }

        public void AddAfter(Node<T> previousNode, T item)
        {
            if (previousNode == null)
                throw new ArgumentNullException(nameof(previousNode));

            Node<T> current = Head;
            bool found = false;

            while (current != null)
            {
                if (current == previousNode)
                {
                    found = true;
                    break;
                }

                current = current.Next;
            }

            if (!found)
                throw new ArgumentException("Node does not belong to this list!");

            Node<T> newNode = new Node<T>(item);

            newNode.Next = previousNode.Next;
            previousNode.Next = newNode;

            Count++;
        }





    }
}
