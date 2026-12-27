using UnityEngine;

namespace BuildYourTrain.Core.DataStructures
{
    public class DataStructureTest : MonoBehaviour
    {
        void Start()
        {
            int[] arr = { 1, 3, 5, 0, -1, -6, -23, 9, 2, 8, 4 };

            HeapSort heap = new HeapSort();
            foreach (int i in arr) Debug.Log(i);
        }
    }
} 