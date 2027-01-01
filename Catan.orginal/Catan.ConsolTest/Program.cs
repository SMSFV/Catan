using Catan.Core;
using System.Collections.Specialized;
using System.Runtime.InteropServices;


using System;
using System.Collections.Generic;
using Catan.DataStructures;

//class Program
//{
//    static int passed = 0;

//    static void Main()
//    {
//        Console.WriteLine("===== DynamicArray Tests =====\n");

//        // Test 1: Constructor
//        DynamicArray<int> numbers = new DynamicArray<int>();

//        AssertEqual(0, numbers.Count, "Initial Count");
//        AssertEqual(4, numbers.Capacity, "Initial Capacity");

//        // Test 2: Add
//        numbers.Add(10);
//        numbers.Add(20);
//        numbers.Add(30);
//        numbers.Add(40);

//        AssertEqual(4, numbers.Count, "Count after adding 4 elements");

//        // Test 3: Resize
//        numbers.Add(50);

//        AssertEqual(5, numbers.Count, "Count after Resize");
//        AssertEqual(8, numbers.Capacity, "Capacity after Resize");
//        AssertEqual(50, numbers.Get(4), "Element after Resize");

//        // Test 4: Multiple Resizes
//        for (int i = 6; i <= 10; i++)
//        {
//            numbers.Add(i * 10);
//        }

//        AssertEqual(10, numbers.Count, "Count after adding 10 elements");
//        AssertEqual(16, numbers.Capacity, "Capacity after second Resize");

//        // Test 5: Get
//        AssertEqual(10, numbers.Get(0), "Get first element");
//        AssertEqual(50, numbers.Get(4), "Get middle element");

//        // Test 6: Set
//        numbers.Set(0, 100);

//        AssertEqual(100, numbers.Get(0), "Set element");

//        // Test 7: Contains
//        AssertEqual(true, numbers.Contains(100), "Contains existing element");
//        AssertEqual(false, numbers.Contains(999), "Contains missing element");

//        // Test 8: IndexOf
//        AssertEqual(0, numbers.IndexOf(100), "IndexOf existing element");
//        AssertEqual(-1, numbers.IndexOf(999), "IndexOf missing element");

//        // Test 9: RemoveAt - First element
//        numbers.RemoveAt(0);

//        AssertEqual(9, numbers.Count, "Count after removing first element");
//        AssertEqual(20, numbers.Get(0), "Remove first element");

//        // Test 10: RemoveAt - Middle element
//        numbers.RemoveAt(2);

//        AssertEqual(8, numbers.Count, "Count after removing middle element");
//        AssertEqual(50, numbers.Get(2), "Remove middle element");

//        // Test 11: RemoveAt - Last element
//        numbers.RemoveAt(numbers.Count - 1);

//        AssertEqual(7, numbers.Count, "Count after removing last element");

//        // Test 12: Invalid indexes
//        AssertThrows<ArgumentOutOfRangeException>(
//            () => numbers.Get(-1), "Get negative index");

//        AssertThrows<ArgumentOutOfRangeException>(
//            () => numbers.Get(numbers.Count), "Get out of range");

//        AssertThrows<ArgumentOutOfRangeException>(
//            () => numbers.Set(-1, 50), "Set negative index");

//        AssertThrows<ArgumentOutOfRangeException>(
//            () => numbers.RemoveAt(numbers.Count), "Remove invalid index");

//        // Test 13: Clear
//        int oldCapacity = numbers.Capacity;

//        numbers.Clear();

//        AssertEqual(0, numbers.Count, "Count after Clear");
//        AssertEqual(oldCapacity, numbers.Capacity, "Capacity after Clear");
//        AssertEqual(false, numbers.Contains(20), "Contains after Clear");

//        // Test 14: Generic type - String
//        DynamicArray<string> names = new DynamicArray<string>();

//        names.Add("Ali");
//        names.Add("Reza");
//        names.Add("Sara");

//        AssertEqual("Ali", names.Get(0), "String Get");
//        AssertEqual(true, names.Contains("Sara"), "String Contains");

//        names.Set(1, "Amir");

//        AssertEqual("Amir", names.Get(1), "String Set");

//        names.RemoveAt(0);

//        AssertEqual("Amir", names.Get(0), "String Remove");

//        // Final result
//        Console.WriteLine("\n===== TEST RESULTS =====");
//        Console.WriteLine("Passed tests: " + passed);
//    }

//    static void AssertEqual<T>(T expected, T actual, string testName)
//    {
//        if (EqualityComparer<T>.Default.Equals(expected, actual))
//        {
//            passed++;
//            Console.WriteLine("[PASS] " + testName);
//        }
//        else
//        {
//            Console.WriteLine("[FAIL] " + testName);
//            Console.WriteLine("Expected: " + expected);
//            Console.WriteLine("Actual: " + actual);
//        }
//    }

//    static void AssertThrows<TException>(Action action, string testName)
//        where TException : Exception
//    {
//        try
//        {
//            action();
//            Console.WriteLine("[FAIL] " + testName);
//        }
//        catch (TException)
//        {
//            passed++;
//            Console.WriteLine("[PASS] " + testName);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("[FAIL] " + testName);
//            Console.WriteLine("Unexpected exception: " + ex.GetType().Name);
//        }
//    }
//}

//CircularQueue<int> queue = new CircularQueue<int>(3);

//queue.EnQueue(10);
//queue.EnQueue(20);
//queue.EnQueue(30);

//Console.WriteLine(queue.DeQueue()); // 10

//queue.EnQueue(40);

//Console.WriteLine(queue.DeQueue()); // 20
//Console.WriteLine(queue.DeQueue()); // 30
//Console.WriteLine(queue.DeQueue()); // 40

//Console.WriteLine(queue.IsEmpty()); // True

