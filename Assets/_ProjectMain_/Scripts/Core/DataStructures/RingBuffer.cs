using System;
using UnityEngine;

namespace BuildYourTrain.Core.DataStructures
{
    public class RingBuffer<T>
    {
        private int frontIndex;
        private int rearIndex;
        private T[] arr;
        private int length;

        public int Length { get { return length; } }

        public RingBuffer(int arrayLength)
        {
            arr = new T[arrayLength];
            frontIndex = 0;
            rearIndex = 0;
            length = 0;
        }

        public void Enqueue(T value)
        {
            if (length == arr.Length) throw new Exception("Ring Buffer is full");

            arr[rearIndex] = value;
            rearIndex = (rearIndex + 1) % arr.Length;
            length++;
        }

        public T Dequeue()
        {
            if (length == 0) throw new Exception("Ring Buffer is empty");

            T value = arr[frontIndex];
            arr[frontIndex] = default;
            frontIndex = (frontIndex + 1) % arr.Length;
            length--;

            return value;
        }

        public bool IsEmpty()
        {
            return length == 0;
        }

        public void PrintAllValues()
        {
            if (length == 0) throw new Exception("Ring Buffer is empty");

            for (int i = 0; i < length; i++)
                Debug.Log(arr[(frontIndex + i) % arr.Length]);
            
        }

        public void Clear()
        {
            Array.Clear(arr, 0, arr.Length);
            frontIndex = 0;
            rearIndex = 0;
            length = 0;
        }
    }
}