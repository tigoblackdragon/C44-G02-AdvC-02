using System;
using System.Collections.Generic;
using System.Linq;
namespace adv
{
    public class Program
    {
        public static void Main()
        { }
        // 1. Count numbers greater than X
        public static void GreaterThanX(int[] arr, int[] queries)
    {
        foreach (var q in queries)
        {
            int count = 0;
            foreach (int num in arr)
            {
                if (num > q) count++;
            }
            Console.WriteLine(count);
        }
    }

    // 2. Check if array is palindrome
    public static void CheckPalindrome(int[] arr)
    {
        int n = arr.Length;
        bool isPalindrome = true;
        for (int i = 0; i < n / 2; i++)
        {
            if (arr[i] != arr[n - i - 1])
            {
                isPalindrome = false;
                break;
            }
        }
        Console.WriteLine(isPalindrome ? "YES" : "NO");
    }

    // 3. Reverse queue using stack
    public static void ReverseQueue<T>(Queue<T> queue)
    {
        Stack<T> stack = new Stack<T>();
        while (queue.Count > 0)
            stack.Push(queue.Dequeue());
        while (stack.Count > 0)
            queue.Enqueue(stack.Pop());
    }

    // 4. Balanced parentheses using stack
    public static void CheckBalanced(string input)
    {
        Stack<char> stack = new Stack<char>();
        foreach (var ch in input)
        {
            if ("([{".Contains(ch))
                stack.Push(ch);
            else if (")]}".Contains(ch))
            {
                if (stack.Count == 0) { Console.WriteLine("Not Balanced"); return; }
                char top = stack.Pop();
                if ((ch == ')' && top != '(') ||
                    (ch == ']' && top != '[') ||
                    (ch == '}' && top != '{'))
                {
                    Console.WriteLine("Not Balanced");
                    return;
                }
            }
        }
        Console.WriteLine(stack.Count == 0 ? "Balanced" : "Not Balanced");
    }

    // 5. Remove duplicates
    public static int[] RemoveDuplicates(int[] arr)
    {
        List<int> unique = new List<int>();

        foreach (int num in arr)
        {
            if (!unique.Contains(num))  // check if not already added
            {
                unique.Add(num);
            }
        }

        return unique.ToArray();
    }

    // 6. Remove odd numbers
    public static List<int> RemoveOdds(List<int> list)
    {
        List<int> evens = new List<int>();

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] % 2 == 0)   // keep only even numbers
            {
                evens.Add(list[i]);
            }
        }

        return evens;
    }


    // 7. Queue with different data types
    public static void MixedQueue()
    {
        Queue<object> queue = new Queue<object>();
        queue.Enqueue(1);
        queue.Enqueue("Apple");
        queue.Enqueue(5.28);

        foreach (var item in queue)
            Console.WriteLine(item);
    }

    // 8. Search in stack
    public static void SearchInStack(Stack<int> stack, int target)
    {
        int count = 0;
        bool found = false;
        foreach (var item in stack)
        {
            count++;
            if (item == target)
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
                found = true;
                break;
            }
        }
        if (!found) Console.WriteLine("Target was not found");
    }

    // 9. Intersection of two arrays
    public static int[] ArrayIntersection(int[] arr1, int[] arr2)
    {
        List<int> result = new List<int>();
        bool[] used = new bool[arr2.Length]; 

        for (int i = 0; i < arr1.Length; i++)
        {
            for (int j = 0; j < arr2.Length; j++)
            {
                if (!used[j] && arr1[i] == arr2[j])
                {
                    result.Add(arr1[i]);
                    used[j] = true; 
                    break;
                }
            }
        }

        return result.ToArray();
    }


    // 10. Sublist with target sum
    public static List<int> FindSublistWithSum(List<int> arr, int target)
    {
        int start = 0;
        int currSum = 0;

        for (int end = 0; end < arr.Count; end++)
        {
            currSum += arr[end];

            while (currSum > target && start <= end)
            {
                currSum -= arr[start];
                start++;
            }

            
            if (currSum == target)
            {
                List<int> result = new List<int>();
                for (int i = start; i <= end; i++)
                {
                    result.Add(arr[i]);
                }
                return result;
            }
        }

        return new List<int>(); 
    }

    // 11. Reverse first K elements of a queue
    public static void ReverseFirstK<T>(Queue<T> queue, int k)
    {
        if (k <= 0 || k > queue.Count) return;
        Stack<T> stack = new Stack<T>();
        for (int i = 0; i < k; i++)
            stack.Push(queue.Dequeue());

        while (stack.Count > 0)
            queue.Enqueue(stack.Pop());

        int remaining = queue.Count - k;
        for (int i = 0; i < remaining; i++)
            queue.Enqueue(queue.Dequeue());
    }
}
}