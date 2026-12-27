using System;

namespace BuildYourTrain.Core
{
    public class FuelTank
    {
        private float capacity;

        public float Amount { get; private set; }
        public bool IsEmpty => Amount <= 0f;

        public FuelTank(float capacity)
        {
            this.capacity = capacity;
            Amount = capacity;
        }

        public void RemoveCapacity(float lostCapacity)
        {
            float remainingCapacity = capacity - lostCapacity;
            Amount *= remainingCapacity / capacity;
            capacity = remainingCapacity;
        }

        public void Add(float amount)
        {
            Amount = Math.Min(Amount + amount, capacity);
        }

        public void Restore(float amount)
        {
            Amount = Math.Min(amount, capacity);
        }

        public void Consume(float amount)
        {
            Amount = Math.Max(Amount - amount, 0f);
        }
    }
}
