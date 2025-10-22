// MIT License
// Copyright (c) 2024 Artem-Nesterenko2005
// All rights reserved

using MergeSortTask;

namespace MergeSort;

public class Tests
{
    [Test]
    public void TestEmptyList()
    {
        var emptyList = new List<List<int>>();

        var result = MergeSort.MergeSortedLists(emptyList);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void TestDefaultSort()
    {
        var lists = new List<List<int>>
        {
            new List<int> { 1, 4, 6 },
            new List<int> { 2, 5, 7 }
        };
        var result = MergeSort.MergeSortedLists(lists);

        Assert.That(result, Is.EqualTo(new List<int> { 1, 2, 4, 5, 6, 7 }));
    }

    [Test] 
    public void TestSortWithFiles()
    {
        var lists = WorkWithFile.FileParse("../../../data.txt");
        var merged = MergeSort.MergeSortedLists(lists);
        WorkWithFile.WriteListToFile(merged, "../../../result.txt");

        var outputContent = File.ReadAllText("../../../result.txt");
        Assert.That(outputContent, Is.EqualTo("2 4 5 8 89 102 438 2029 2103"));
    }
}
