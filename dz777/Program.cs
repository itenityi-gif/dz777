/*using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        // 1) Через Start
        Task t1 = new Task(() => Console.WriteLine("Start: " + DateTime.Now));
        t1.Start();
        t1.Wait();

        // 2) Через Task.Factory.StartNew
        Task t2 = Task.Factory.StartNew(() => Console.WriteLine("Factory: " + DateTime.Now));
        t2.Wait();

        // 3) Через Task.Run
        Task t3 = Task.Run(() => Console.WriteLine("Run: " + DateTime.Now));
        t3.Wait();
    }
}




using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Task t = Task.Run(() =>
        {
            for (int n = 2; n <= 1000; n++)
            {
                if (IsPrime(n)) Console.Write(n + " ");
            }
        });

        t.Wait(); 
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }
}




using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int limit = 500;
        int count = 0;

        Task t = Task.Run(() =>
        {
            for (int n = 2; n <= limit; n++)
                if (IsPrime(n)) count++;
        });

        t.Wait();
        Console.WriteLine($"Кількість простих чисел від 0 до {limit}: {count}");
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }
}



using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] arr = { 5, 10, 3, 8, 2, 7 };

        Task<int> minTask = Task.Run(() => arr.Min());
        Task<int> maxTask = Task.Run(() => arr.Max());
        Task<int> sumTask = Task.Run(() => arr.Sum());
        Task<double> avgTask = Task.Run(() => arr.Average());

        Task.WaitAll(minTask, maxTask, sumTask, avgTask);

        Console.WriteLine($"Мінімум: {minTask.Result}");
        Console.WriteLine($"Максимум: {maxTask.Result}");
        Console.WriteLine($"Сума: {sumTask.Result}");
        Console.WriteLine($"Середнє: {avgTask.Result}");
    }
}




using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] arr = { 5, 3, 7, 3, 5, 9, 1 };

        Task<int[]> removeDuplicates = Task.Run(() =>
        {
            return arr.Distinct().ToArray();
        });

        Task<int[]> sortArray = removeDuplicates.ContinueWith(prev =>
        {
            int[] sorted = prev.Result;
            Array.Sort(sorted);
            return sorted;
        });

        Task<int> binarySearch = sortArray.ContinueWith(prev =>
        {
            int key = 7; 
            return Array.BinarySearch(prev.Result, key);
        });

        binarySearch.Wait();

        Console.WriteLine("Відсортований масив: " + string.Join(", ", sortArray.Result));
        Console.WriteLine("Індекс числа 7 у відсортованому масиві: " + binarySearch.Result);
    }
}



*/