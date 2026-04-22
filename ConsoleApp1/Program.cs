using System;
using System.Diagnostics;

class SearchProgram
{
    // Step 1: Linear Search Method
    static int LinearSearch(int[] arr, int key)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == key)
                return i;
        }
        return -1;
    }

    // Step 1: Binary Search Method
    static int BinarySearch(int[] arr, int key)
    {
        int left = 0, right = arr.Length - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (arr[mid] == key)
                return mid;
            else if (arr[mid] < key)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return -1;
    }

    static void Main()
    {
        // Step 2: Take input from user
        Console.Write("Enter number of elements: ");
        int n = int.Parse(Console.ReadLine());

        int[] arr = new int[n];

        Console.WriteLine("Enter elements:");
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Enter element to search: ");
        int key = int.Parse(Console.ReadLine());

        // Sort array for binary search
        Array.Sort(arr);

        // Step 5: Measure time for Linear Search
        Stopwatch sw1 = new Stopwatch();
        sw1.Start();
        int linearResult = LinearSearch(arr, key);
        sw1.Stop();

        // Step 5: Measure time for Binary Search
        Stopwatch sw2 = new Stopwatch();
        sw2.Start();
        int binaryResult = BinarySearch(arr, key);
        sw2.Stop();

        // Step 4: Display results
        Console.WriteLine("\n--- Results ---");

        if (linearResult != -1)
            Console.WriteLine("Linear Search: Element found at index " + linearResult);
        else
            Console.WriteLine("Linear Search: Element not found");

        if (binaryResult != -1)
            Console.WriteLine("Binary Search: Element found at index " + binaryResult);
        else
            Console.WriteLine("Binary Search: Element not found");

        // Step 5: Display time complexity in milliseconds
        Console.WriteLine("\n--- Time Taken ---");
        Console.WriteLine("Linear Search Time: " + sw1.Elapsed.TotalMilliseconds + " ms");
        Console.WriteLine("Binary Search Time: " + sw2.Elapsed.TotalMilliseconds + " ms");
    }
}