using System;

namespace BuildYourTrain.Core
{
    public class MergeSort
    {
        public void Sort<T>(T[] arr, int[] keys)
        {
            Divide(arr, keys, new T[arr.Length], new int[keys.Length], 0, arr.Length);
        }

        private void Divide<T>(T[] arr, int[] keys, T[] buffer, int[] keyBuffer, int start, int end)
        {
            if (end - start < 2) return;

            int middle = (start + end) / 2;
            Divide(arr, keys, buffer, keyBuffer, start, middle);
            Divide(arr, keys, buffer, keyBuffer, middle, end);
            Merge(arr, keys, buffer, keyBuffer, start, middle, end);
        }

        private void Merge<T>(T[] arr, int[] keys, T[] buffer, int[] keyBuffer, int start, int middle, int end)
        {
            Array.Copy(arr, start, buffer, start, end - start);
            Array.Copy(keys, start, keyBuffer, start, end - start);

            int left = start;
            int right = middle;

            for (int i = start; i < end; i++)
            {
                bool takeLeft = left < middle && (right >= end || keyBuffer[left] <= keyBuffer[right]);
                int source = takeLeft ? left++ : right++;
                arr[i] = buffer[source];
                keys[i] = keyBuffer[source];
            }
        }
    }
}
