using System;

namespace BuildYourTrain.Core
{
    public class MergeSort
    {
        public void Sort<T>(T[] arr, Comparison<T> comparison)
        {
            Divide(arr, new T[arr.Length], 0, arr.Length, comparison);
        }

        private void Divide<T>(T[] arr, T[] buffer, int start, int end, Comparison<T> comparison)
        {
            if (end - start < 2) return;

            int middle = (start + end) / 2;
            Divide(arr, buffer, start, middle, comparison);
            Divide(arr, buffer, middle, end, comparison);
            Merge(arr, buffer, start, middle, end, comparison);
        }

        private void Merge<T>(T[] arr, T[] buffer, int start, int middle, int end, Comparison<T> comparison)
        {
            Array.Copy(arr, start, buffer, start, end - start);

            int left = start;
            int right = middle;

            for (int i = start; i < end; i++)
            {
                bool takeLeft = left < middle && (right >= end || comparison(buffer[left], buffer[right]) <= 0);
                arr[i] = takeLeft ? buffer[left++] : buffer[right++];
            }
        }
    }
}
