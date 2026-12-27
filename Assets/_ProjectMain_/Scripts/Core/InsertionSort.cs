namespace BuildYourTrain.Core
{
    public class InsertionSort
    {
        public void Sort<T>(T[] arr, int[] keys)
        {
            Sort(arr, keys, 0, arr.Length);
        }

        public void Sort<T>(T[] arr, int[] keys, int start, int end)
        {
            for (int i = start + 1; i < end; i++)
            {
                T current = arr[i];
                int currentKey = keys[i];
                int j = i - 1;

                while (j >= start && keys[j] > currentKey)
                {
                    arr[j + 1] = arr[j];
                    keys[j + 1] = keys[j];
                    j--;
                }

                arr[j + 1] = current;
                keys[j + 1] = currentKey;
            }
        }
    }
}
