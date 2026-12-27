namespace BuildYourTrain.Core
{
    public class QuickSort
    {
        private const int InsertionLimit = 8;

        private readonly InsertionSort insertionSort = new InsertionSort();

        public void Sort<T>(T[] arr, int[] keys)
        {
            SortRange(arr, keys, 0, arr.Length - 1);
        }

        private void SortRange<T>(T[] arr, int[] keys, int low, int high)
        {
            while (high - low + 1 > InsertionLimit)
            {
                int split = Partition(arr, keys, low, high);

                if (split - low < high - split)
                {
                    SortRange(arr, keys, low, split);
                    low = split + 1;
                }
                else
                {
                    SortRange(arr, keys, split + 1, high);
                    high = split;
                }
            }

            insertionSort.Sort(arr, keys, low, high + 1);
        }

        private int Partition<T>(T[] arr, int[] keys, int low, int high)
        {
            int pivot = MedianOfThree(keys[low], keys[low + (high - low) / 2], keys[high]);
            int left = low - 1;
            int right = high + 1;

            while (true)
            {
                do left++; while (keys[left] < pivot);
                do right--; while (keys[right] > pivot);

                if (left >= right) return right;

                (arr[left], arr[right]) = (arr[right], arr[left]);
                (keys[left], keys[right]) = (keys[right], keys[left]);
            }
        }

        private int MedianOfThree(int first, int middle, int last)
        {
            if (first > middle) (first, middle) = (middle, first);
            if (middle > last) middle = last;
            return first > middle ? first : middle;
        }
    }
}
