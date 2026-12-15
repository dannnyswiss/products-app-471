using System;
using System.Collections.Generic;

namespace ProductsApp471.Models
{
    /// <summary>Wagons can be attached to and detached from either end of a train.</summary>
    public class TrainComposition
    {
        private readonly LinkedList<int> wagons = new LinkedList<int>();

        public void AttachWagonFromLeft(int wagonId) => wagons.AddFirst(wagonId);

        public void AttachWagonFromRight(int wagonId) => wagons.AddLast(wagonId);

        public int DetachWagonFromLeft() => Detach(wagons.First);

        public int DetachWagonFromRight() => Detach(wagons.Last);

        private int Detach(LinkedListNode<int> wagon)
        {
            if (wagon == null)
            {
                throw new IndexOutOfRangeException("No Wagons");
            }

            wagons.Remove(wagon);
            return wagon.Value;
        }
    }
}
