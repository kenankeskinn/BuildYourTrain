using System;

namespace BuildYourTrain.Core
{
    public class InsertionSort
    {
        public void Sort<T>(T[] arr, Comparison<T> comparison)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                T current = arr[i];
                int j = i - 1;

                while (j >= 0 && comparison(arr[j], current) > 0)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }

                arr[j + 1] = current;
            }
        }
    }
}
