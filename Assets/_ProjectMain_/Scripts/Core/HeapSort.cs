namespace BuildYourTrain.Core
{
    public class HeapSort
    {
        public void Sort(int[] arr, bool descending = false)
        {
            // Build heap version of array (max heap for ascending, min heap for descending)
            BuildHeap(arr, descending);

            // Sort heap version of array
            for (int i = arr.Length - 1; i > 0; i--) // i starts from length - 1 for swap first and last index
            {
                // Swap root number (arr[0]) with last number [arr[length-1]]
                SwapArrayIndex(arr, i, 0);

                // Heapify array with length - 1 for arr[0]. And 'i' will continue be smaller than previous index. Because, last indexs are already sorted.
                Heapify(arr, i, 0, descending);
            }
        }

        private void BuildHeap(int[] arr, bool descending) // Convert arr to heap
        {
            for (int i = arr.Length / 2 - 1; i >= 0; i--)
            {
                Heapify(arr, arr.Length, i, descending);
            }
        }

        private void Heapify(int[] arr, int length, int i, bool descending)
        {
            int parent = i;

            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (!descending)
            {
                if (left < length && arr[parent] < arr[left])
                    parent = left;
                if (right < length && arr[parent] < arr[right])
                    parent = right;
            }
            else
            {
                if (left < length && arr[parent] > arr[left])
                    parent = left;
                if (right < length && arr[parent] > arr[right])
                    parent = right;
            }

            if (parent != i)
            {
                SwapArrayIndex(arr, i, parent);
                Heapify(arr, length, parent, descending);
            }
        }

        private void SwapArrayIndex(int[] arr, int index1, int index2)
        {
            int temp = arr[index1];
            arr[index1] = arr[index2];
            arr[index2] = temp;
        }
    }
}