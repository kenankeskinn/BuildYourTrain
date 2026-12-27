namespace BuildYourTrain.Core
{
    public class InsertionSort
    {
        public void Sort<T>(T[] arr, int[] keys)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                T current = arr[i];
                int currentKey = keys[i];
                int j = i - 1;

                while (j >= 0 && keys[j] > currentKey)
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
