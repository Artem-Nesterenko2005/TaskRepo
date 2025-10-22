// MIT License
// Copyright (c) 2024 Artem-Nesterenko2005
// All rights reserved

namespace MergeSortTask;

/// <summary>
/// Class for parse files and write results
/// </summary>
public static class WorkWithFile
{
    /// <summary>
    /// parses the file data into the desired format
    /// </summary>
    /// <param name="filePath"> path ot file</param>
    /// <returns>parse data</returns>
    public static List<List<int>> FileParse(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        int listCount = int.Parse(lines[0]);
        var result = new List<List<int>>();

        for (int i = 1; i <= listCount; i++)
        {
            var numbers = lines[i]
                .Split(' ')
                .Select(int.Parse)
                .ToList();

            result.Add(numbers);
        }

        return result;
    }

    /// <summary>
    /// Write sorted result to file
    /// </summary>
    /// <param name="list">sorted result</param>
    /// <param name="filePath">path to file</param>
    public static void WriteListToFile(List<int> list, string filePath)
    {
        string content = string.Join(" ", list);
        File.WriteAllText(filePath, content);
    }
}
