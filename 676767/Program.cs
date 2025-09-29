using System;

class Program
{
    static void Main(string[] args)
    {
        int[] arr = { 5, 10, 3, 8, 15, 3, 8, 10 };
        int[] arr2 = { 2, 4, 6, 8 };

        Console.WriteLine("=== Martivi Davalebebi ===");
        PrintArray(arr);
        FindMax(arr);
        FindMin(arr);
        SumArray(arr);
        ReverseArray(arr);
        CountEvenOdd(arr);
        SearchElement(arr, 8);
        CopyArray(arr);
        FindSecondLargest(arr);
        FrequencyOfElements(arr);

        Console.WriteLine("\n=== Sashualo Dones Davalebebi ===");
        RotateArray(arr, 2); 
        BubbleSort(arr);
        RemoveDuplicates(arr);
        MergeArrays(arr, arr2);
        InsertElement(arr, 2, 99);
        DeleteElement(arr, 10);
        FindPairsWithSum(arr, 13);
        CheckPalindrome(new int[] { 1, 2, 3, 2, 1 });
        FindMissingNumber(new int[] { 1, 2, 3, 5 }, 5);
        CountConsecutiveDuplicates(new int[] { 1, 1, 2, 2, 2, 3, 3 });
    }

    // === Martivi ===

    static void PrintArray(int[] arr)
    {
        Console.WriteLine("Masivis Elementeebi:");
        for (int i = 0; i < arr.Length; i++)
            Console.Write(arr[i] + " ");
        Console.WriteLine("\n");
    }

    static void FindMax(int[] arr)
    {
        int max = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] > max) max = arr[i];
        Console.WriteLine("Maksimumi: " + max + "\n");
    }

    static void FindMin(int[] arr)
    {
        int min = arr[0];
        for (int i = 1; i < arr.Length; i++)
            if (arr[i] < min) min = arr[i];
        Console.WriteLine("Minimumi: " + min + "\n");
    }

    static void SumArray(int[] arr)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++)
            sum += arr[i];
        Console.WriteLine("Elementebis jami: " + sum + "\n");
    }

    static void ReverseArray(int[] arr)
    {
        Console.WriteLine("Masivi ukana:");
        for (int i = arr.Length - 1; i >= 0; i--)
            Console.Write(arr[i] + " ");
        Console.WriteLine("\n");
    }

    static void CountEvenOdd(int[] arr)
    {
        int even = 0, odd = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 == 0) even++;
            else odd++;
        }
        Console.WriteLine("Luwebi: " + even + ", Kenti: " + odd + "\n");
    }

    static void SearchElement(int[] arr, int num)
    {
        bool found = false;
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] == num) found = true;
        Console.WriteLine(found ? num + " moidzebna\n" : num + " ar moidzebna\n");
    }

    static void CopyArray(int[] arr)
    {
        int[] copy = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++)
            copy[i] = arr[i];

        Console.WriteLine("Dasakopirebuli masivi:");
        for (int i = 0; i < copy.Length; i++)
            Console.Write(copy[i] + " ");
        Console.WriteLine("\n");
    }

    static void FindSecondLargest(int[] arr)
    {
        int max = arr[0];
        int second = int.MinValue;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > max)
            {
                second = max;
                max = arr[i];
            }
            else if (arr[i] > second && arr[i] != max)
            {
                second = arr[i];
            }
        }
        Console.WriteLine("Meore didi: " + second + "\n");
    }

    static void FrequencyOfElements(int[] arr)
    {
        bool[] visited = new bool[arr.Length];
        Console.WriteLine("Elementebis sashinameba:");
        for (int i = 0; i < arr.Length; i++)
        {
            if (visited[i]) continue;
            int count = 1;
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                {
                    count++;
                    visited[j] = true;
                }
            }
            Console.WriteLine(arr[i] + " gamochnda " + count + " jer");
        }
        Console.WriteLine();
    }

    // === Sashualo ===

    static void RotateArray(int[] arr, int k)
    {
        Console.WriteLine("Masivi marjvniv shemotrialda " + k + "-jer");
        int n = arr.Length;
        int[] rotated = new int[n];
        for (int i = 0; i < n; i++)
            rotated[(i + k) % n] = arr[i];
        for (int i = 0; i < n; i++)
            Console.Write(rotated[i] + " ");
        Console.WriteLine("\n");
    }

    static void BubbleSort(int[] arr)
    {
        int[] copy = (int[])arr.Clone();
        for (int i = 0; i < copy.Length - 1; i++)
        {
            for (int j = 0; j < copy.Length - i - 1; j++)
            {
                if (copy[j] > copy[j + 1])
                {
                    int temp = copy[j];
                    copy[j] = copy[j + 1];
                    copy[j + 1] = temp;
                }
            }
        }
        Console.WriteLine("Bubble Sort:");
        for (int i = 0; i < copy.Length; i++)
            Console.Write(copy[i] + " ");
        Console.WriteLine("\n");
    }

    static void RemoveDuplicates(int[] arr)
    {
        Console.WriteLine("Unikaluri elementeebi:");
        for (int i = 0; i < arr.Length; i++)
        {
            bool duplicate = false;
            for (int j = 0; j < i; j++)
                if (arr[i] == arr[j]) duplicate = true;
            if (!duplicate) Console.Write(arr[i] + " ");
        }
        Console.WriteLine("\n");
    }

    static void MergeArrays(int[] arr1, int[] arr2)
    {
        Console.WriteLine("Sheertebuli masivebi:");
        int i = 0, j = 0;
        while (i < arr1.Length && j < arr2.Length)
        {
            if (arr1[i] < arr2[j]) Console.Write(arr1[i++] + " ");
            else Console.Write(arr2[j++] + " ");
        }
        while (i < arr1.Length) Console.Write(arr1[i++] + " ");
        while (j < arr2.Length) Console.Write(arr2[j++] + " ");
        Console.WriteLine("\n");
    }

    static void InsertElement(int[] arr, int pos, int val)
    {
        Console.WriteLine("Chasatarebeli " + val + " poziciaze " + pos);
        int[] newArr = new int[arr.Length + 1];
        for (int i = 0, j = 0; i < newArr.Length; i++)
        {
            if (i == pos) newArr[i] = val;
            else newArr[i] = arr[j++];
        }
        for (int i = 0; i < newArr.Length; i++)
            Console.Write(newArr[i] + " ");
        Console.WriteLine("\n");
    }

    static void DeleteElement(int[] arr, int val)
    {
        Console.WriteLine("Washla " + val);
        int[] newArr = new int[arr.Length - 1];
        int j = 0;
        bool deleted = false;
        for (int i = 0; i < arr.Length; i++)
        {
            if (!deleted && arr[i] == val)
            {
                deleted = true;
                continue;
            }
            if (j < newArr.Length)
                newArr[j++] = arr[i];
        }
        for (int i = 0; i < newArr.Length; i++)
            Console.Write(newArr[i] + " ");
        Console.WriteLine("\n");
    }

    static void FindPairsWithSum(int[] arr, int target)
    {
        Console.WriteLine("Jgufebi romlis jami = " + target + ":");
        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = i + 1; j < arr.Length; j++)
                if (arr[i] + arr[j] == target)
                    Console.WriteLine(arr[i] + " + " + arr[j] + " = " + target);
        }
        Console.WriteLine();
    }

    static void CheckPalindrome(int[] arr)
    {
        bool isPal = true;
        for (int i = 0; i < arr.Length / 2; i++)
            if (arr[i] != arr[arr.Length - 1 - i]) isPal = false;
        Console.WriteLine("Palindromia? " + (isPal ? "ki" : "ara") + "\n");
    }

    static void FindMissingNumber(int[] arr, int n)
    {
        int sum = 0;
        for (int i = 0; i < arr.Length; i++) sum += arr[i];
        int expected = n * (n + 1) / 2;
        Console.WriteLine("Dakarguli ricxvi: " + (expected - sum) + "\n");
    }

    static void CountConsecutiveDuplicates(int[] arr)
    {
        int maxCount = 1, count = 1, element = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] == arr[i - 1])
            {
                count++;
                if (count > maxCount)
                {
                    maxCount = count;
                    element = arr[i];
                }
            }
            else count = 1;
        }
        Console.WriteLine("Yvelaze didi ganmeoreba: " + element + " (" + maxCount + " jer)\n");
    }
}

