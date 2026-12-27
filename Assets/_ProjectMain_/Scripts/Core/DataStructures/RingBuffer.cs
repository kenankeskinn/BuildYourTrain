using System;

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

        public void Overwrite(T value)
        {
            if (length == arr.Length) Dequeue();

            Enqueue(value);
        }

        public T DequeueRear()
        {
            if (length == 0) throw new Exception("Ring Buffer is empty");

            rearIndex = (rearIndex - 1 + arr.Length) % arr.Length;
            T value = arr[rearIndex];
            arr[rearIndex] = default;
            length--;

            return value;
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

        public void Clear()
        {
            Array.Clear(arr, 0, arr.Length);
            frontIndex = 0;
            rearIndex = 0;
            length = 0;
        }
    }
}