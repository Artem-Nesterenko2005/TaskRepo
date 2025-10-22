// MIT License
// Copyright (c) 2024 Artem-Nesterenko2005
// All rights reserved

namespace MergeSort;

/// <summary>
/// MergeSort
/// </summary>
public static class MergeSort
{
    /// <summary>
    /// Method for merge sort
    /// </summary>
    /// <param name="lists">lists of lists of data</param>
    /// <returns>sorted result</returns>
    public static List<int> MergeSortedLists(List<List<int>> lists)
    {
        if (lists == null || lists.Count == 0)
            return new List<int>();

        if (lists.Count == 1)
            return lists[0];

        List<int> result = new List<int>();
        
        int[] current = new int[lists.Count];
        
        while (true)
        {
            int min = int.MaxValue;
            int listMinValue = -1;
            bool isFoundElement = false;
            
            for (int i = 0; i < lists.Count; ++i)
            {
                if (current[i] < lists[i].Count)
                {
                    int currentValue = lists[i][current[i]];

                    if (currentValue < min)
                    {
                        min = currentValue;
                        listMinValue = i;
                        isFoundElement = true;
                    }
                }
            }

            if (!isFoundElement)
                break;
            result.Add(min);
            
            ++current[listMinValue];
        }
        
        return result;
    }
}
