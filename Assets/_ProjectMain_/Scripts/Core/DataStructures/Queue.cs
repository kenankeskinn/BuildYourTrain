using System;
using UnityEngine;

namespace BuildYourTrain.Core.DataStructures
{
    public class Queue<T>
    {
        Node<T> front = null;
        Node<T> rear = null;
        int count = 0;

        public Node<T> Front { get { return front; } }
        public int Count { get { return count; } }

        public void Enqueue(T value)
        {
            Node<T> newNode = new Node<T>();
            newNode.value = value;
            newNode.next = null;

            if (front != null) 
                rear.next = newNode;
            else
                front = newNode;

            rear = newNode;

            count++;
        }

        public T Dequeue()
        {
            if (front == null) throw new Exception("Queue is empty");

            Node<T> currentFront = front;
            front = front.next;
            count--;

            return currentFront.value;
        }

        public bool IsEmpty()
        {
            return front == null;
        }

        public void PrintAllValues()
        {
            if (front == null) throw new Exception("Queue is empty");

            Node<T> currentNode = front;

            for (int i = 0; i < count; i++)
            {
                Debug.Log(currentNode.value);
                currentNode = currentNode.next;
            }
        }

        public void Clear()
        {
            front = null;
            rear = null;
            count = 0;
        }
    }
}