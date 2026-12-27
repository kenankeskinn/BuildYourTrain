using System;
using UnityEngine;

namespace BuildYourTrain.Core.DataStructures
{
    public class Stack<T>
    {
        Node<T> top = null;
        int count = 0;

        public Node<T> Top { get { return top; } }
        public int Count { get { return count; } }
        
        public void Push(T value)
        {
            Node<T> newNode = new Node<T>();
            newNode.value = value;
            newNode.next = null;

            if (top != null) newNode.next = top;
            top = newNode;

            count++;
        }

        public T Pop()
        {
            if (top == null) throw new Exception("Stack is empty");

            Node<T> currentTop = top;
            top = top.next;       
            count--;
            return currentTop.value;
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public void PrintAllValues()
        {
            if (top == null) throw new Exception("Stack is empty");

            Node<T> nextNode = top;
            for (int i = 0; i < count; i++)
            {
                Debug.Log(nextNode.value);
                nextNode = nextNode.next;
            }
        }

        public void Clear()
        {
            top = null;
            count = 0;
        }
    }
}