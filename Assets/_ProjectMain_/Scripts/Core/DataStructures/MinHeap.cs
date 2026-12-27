using System;

namespace BuildYourTrain.Core.DataStructures
{
    public class MinHeap<T>
    {
        private T[] items;
        private float[] priorities;
        private int count;

        public int Count { get { return count; } }

        public MinHeap(int capacity)
        {
            items = new T[capacity];
            priorities = new float[capacity];
        }

        public void Push(T item, float priority)
        {
            if (count == items.Length) Grow();

            items[count] = item;
            priorities[count] = priority;
            count++;
            MoveUp(count - 1);
        }

        public T Pop()
        {
            if (count == 0) throw new Exception("Heap is empty");

            T top = items[0];
            count--;
            items[0] = items[count];
            priorities[0] = priorities[count];
            items[count] = default;
            MoveDown(0);
            return top;
        }

        public float PeekPriority()
        {
            if (count == 0) throw new Exception("Heap is empty");

            return priorities[0];
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        private void MoveUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (priorities[parent] <= priorities[index]) return;

                Swap(parent, index);
                index = parent;
            }
        }

        private void MoveDown(int index)
        {
            while (true)
            {
                int smallest = index;
                int left = index * 2 + 1;
                int right = left + 1;

                if (left < count && priorities[left] < priorities[smallest]) smallest = left;
                if (right < count && priorities[right] < priorities[smallest]) smallest = right;
                if (smallest == index) return;

                Swap(smallest, index);
                index = smallest;
            }
        }

        private void Swap(int first, int second)
        {
            (items[first], items[second]) = (items[second], items[first]);
            (priorities[first], priorities[second]) = (priorities[second], priorities[first]);
        }

        private void Grow()
        {
            int capacity = Math.Max(1, items.Length * 2);
            Array.Resize(ref items, capacity);
            Array.Resize(ref priorities, capacity);
        }
    }
}
