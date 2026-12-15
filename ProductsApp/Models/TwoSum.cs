using System;
using System.Collections.Generic;

namespace ProductsApp471.Models
{
    public class TwoSum
    {
        /// <summary>
        /// The positions of two different numbers that add up to <paramref name="sum"/>, or null if there are none.
        /// Takes one pass through the list.
        /// </summary>
        public static Tuple<int, int> FindTwoSum(IList<int> list, int sum)
        {
            var positions = new Dictionary<int, int>();
            for (var i = 0; i < list.Count; i++)
            {
                if (positions.TryGetValue(sum - list[i], out var earlier))
                {
                    return Tuple.Create(earlier, i);
                }

                if (!positions.ContainsKey(list[i]))
                {
                    positions.Add(list[i], i);
                }
            }

            return null;
        }
    }
}
