
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

class Order
{
    public string OrderId { get; set; }
    public string CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }

    public Order(string orderId, string customerId,
                 decimal amount, DateTime createdAt)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Amount = amount;
        CreatedAt = createdAt;
    }

    public Order Copy()
    {
        return new Order(OrderId, CustomerId, Amount, CreatedAt);
    }
}

class OrderEdit
{
    public Order Order { get; set; }
    public decimal PreviousAmount { get; set; }

    public OrderEdit(Order order, decimal previousAmount)
    {
        Order = order;
        PreviousAmount = previousAmount;
    }
}

// CUSTOM STACK
class MyStack<T>
{
    private List<T> items = new List<T>();

    public void Push(T item)
    {
        items.Add(item);
    }

    public T Pop()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Stack is empty");

        T item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return item;
    }

    public bool IsEmpty()
    {
        return items.Count == 0;
    }
}

// CUSTOM QUEUE
class MyQueue<T>
{
    private List<T> items = new List<T>();

    public void Enqueue(T item)
    {
        items.Add(item);
    }

    public T Dequeue()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Queue is empty");

        T item = items[0];
        items.RemoveAt(0);
        return item;
    }

    public bool IsEmpty()
    {
        return items.Count == 0;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("==================================");
        Console.WriteLine("       RETAIL ORDER DESK");
        Console.WriteLine("==================================");

        List<Order> orders = LoadOrders("orders.csv");

        Console.WriteLine("\nTotal orders loaded: " + orders.Count);

        Task1_Searching(orders);
        Task2_Sorting(orders);
        Task3_DuplicateDetection(orders);
        Task4_StackAndQueue(orders);
        Task5_Refund();

        Console.WriteLine("\n==================================");
        Console.WriteLine("       ALL TASKS COMPLETED");
        Console.WriteLine("==================================");
    }

    // ==========================================
    // LOAD ORDERS FROM CSV
    // ==========================================

    static List<Order> LoadOrders(string fileName)
    {
        List<Order> orders = new List<Order>();

        if (!File.Exists(fileName))
        {
            Console.WriteLine("orders.csv not found.");
            Console.WriteLine("Creating sample data for testing...");

            Random random = new Random(10);

            for (int i = 1; i <= 50000; i++)
            {
                orders.Add(new Order(
                    i.ToString(),
                    "C" + random.Next(1, 1001),
                    random.Next(100, 10000),
                    DateTime.Now.AddMinutes(-random.Next(1, 10000))
                ));
            }

            // Add two sample duplicate orders
            DateTime duplicateTime = new DateTime(
    DateTime.Now.Year,
    DateTime.Now.Month,
    DateTime.Now.Day,
    DateTime.Now.Hour,
    DateTime.Now.Minute,
    0
);

            orders[0] = new Order("1", "C100", 500,
                                  duplicateTime);

            orders[1] = new Order("2", "C100", 500,
                                  duplicateTime.AddSeconds(30));

            File.WriteAllText(fileName,
                "orderId,customerId,amount,createdAt\n");

            foreach (Order o in orders)
            {
                File.AppendAllText(fileName,
                    $"{o.OrderId},{o.CustomerId}," +
                    $"{o.Amount.ToString(CultureInfo.InvariantCulture)}," +
                    $"{o.CreatedAt.ToString("O")}\n");
            }

            Console.WriteLine("Sample orders.csv created.");
            return orders;
        }

        string[] lines = File.ReadAllLines(fileName);

        foreach (string line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] data = line.Split(',');

            if (data.Length < 4)
                continue;

            string orderId = data[0].Trim();
            string customerId = data[1].Trim();

            if (!decimal.TryParse(data[2].Trim(),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal amount))
                continue;

            if (!DateTime.TryParse(data[3].Trim(),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTime createdAt))
                continue;

            orders.Add(new Order(
                orderId, customerId, amount, createdAt));
        }

        return orders;
    }

    // ==========================================
    // TASK 1 - LINEAR SEARCH AND BINARY SEARCH
    // ==========================================

    static void Task1_Searching(List<Order> orders)
    {
        Console.WriteLine("\n========== TASK 1: SEARCHING ==========");

        string target = orders[orders.Count / 2].OrderId;

        // LINEAR SEARCH
        Stopwatch sw = Stopwatch.StartNew();

        Order linearResult = null;

        for (int i = 0; i < 1000; i++)
        {
            linearResult = LinearSearch(orders, target);
        }

        sw.Stop();

        Console.WriteLine("\nLinear Search:");
        Console.WriteLine("Found Order ID: " + linearResult?.OrderId);
        Console.WriteLine("1000 searches time: " +
                          sw.Elapsed.TotalMilliseconds + " ms");

        // BINARY SEARCH
        List<Order> sorted = orders
            .OrderBy(o => o.OrderId, StringComparer.Ordinal)
            .ToList();

        sw.Restart();

        Order binaryResult = null;

        for (int i = 0; i < 1000; i++)
        {
            binaryResult = BinarySearch(sorted, target);
        }

        sw.Stop();

        Console.WriteLine("\nBinary Search:");
        Console.WriteLine("Found Order ID: " + binaryResult?.OrderId);
        Console.WriteLine("1000 searches time: " +
                          sw.Elapsed.TotalMilliseconds + " ms");
    }

    static Order LinearSearch(List<Order> orders, string id)
    {
        foreach (Order order in orders)
        {
            if (order.OrderId == id)
                return order;
        }

        return null;
    }

    static Order BinarySearch(List<Order> orders, string id)
    {
        int low = 0;
        int high = orders.Count - 1;

        while (low <= high)
        {
            int mid = low + (high - low) / 2;

            int comparison = string.Compare(
                orders[mid].OrderId, id,
                StringComparison.Ordinal);

            if (comparison == 0)
                return orders[mid];

            if (comparison < 0)
                low = mid + 1;
            else
                high = mid - 1;
        }

        return null;
    }

    // ==========================================
    // TASK 2 - INSERTION SORT AND MERGE SORT
    // ==========================================

    static void Task2_Sorting(List<Order> orders)
    {
        Console.WriteLine("\n========== TASK 2: SORTING ==========");

        // Use 10000 records
        List<Order> data = orders.Take(10000)
                                 .Select(o => o.Copy())
                                 .ToList();

        // INSERTION SORT
        List<Order> insertionData = data
            .Select(o => o.Copy()).ToList();

        Stopwatch sw = Stopwatch.StartNew();

        int comparisons = InsertionSort(insertionData);

        sw.Stop();

        Console.WriteLine("\nInsertion Sort:");
        Console.WriteLine("Comparisons: " + comparisons);
        Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");

        // MERGE SORT
        List<Order> mergeData = data
            .Select(o => o.Copy()).ToList();

        mergeComparisons = 0;
        int mergeOperations = 0;

        sw.Restart();

        MergeData(mergeData, ref mergeOperations);

        sw.Stop();

        Console.WriteLine("\nMerge Sort:");
        Console.WriteLine("Comparisons: " + mergeComparisons);
        Console.WriteLine("Merge operations: " + mergeOperations);
        Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");

        // BUILT-IN SORT
        List<Order> builtInData = data
            .Select(o => o.Copy()).ToList();

        sw.Restart();

        builtInData.Sort((a, b) =>
            b.Amount.CompareTo(a.Amount));

        sw.Stop();

        Console.WriteLine("\nBuilt-in Sort:");
        Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");

        Console.WriteLine("\nTop 5 orders by amount:");
        DisplayOrders(builtInData.Take(5).ToList());
    }

    // INSERTION SORT - DESCENDING ORDER

    static int InsertionSort(List<Order> records)
    {
        int comparisons = 0;

        for (int i = 1; i < records.Count; i++)
        {
            Order key = records[i];
            int j = i - 1;

            while (j >= 0)
            {
                comparisons++;

                if (records[j].Amount < key.Amount)
                {
                    records[j + 1] = records[j];
                    j--;
                }
                else
                {
                    break;
                }
            }

            records[j + 1] = key;

            if (i <= 3)
            {
                Console.WriteLine("Pass " + i + ":");
                DisplayOrders(records.Take(5).ToList());
            }
        }

        return comparisons;
    }

    // MERGE SORT - DESCENDING ORDER

    static int mergeComparisons = 0;

    static void MergeData(List<Order> records,
                          ref int mergeOperations)
    {
        if (records.Count <= 1)
            return;

        int mid = records.Count / 2;

        List<Order> left = records.GetRange(0, mid);

        List<Order> right = records.GetRange(
            mid, records.Count - mid);

        MergeData(left, ref mergeOperations);
        MergeData(right, ref mergeOperations);

        Merge(records, left, right);

        mergeOperations++;
    }

    static void Merge(List<Order> records,
                      List<Order> left,
                      List<Order> right)
    {
        int i = 0;
        int j = 0;
        int k = 0;

        while (i < left.Count && j < right.Count)
        {
            mergeComparisons++;

            if (left[i].Amount >= right[j].Amount)
            {
                records[k++] = left[i++];
            }
            else
            {
                records[k++] = right[j++];
            }
        }

        while (i < left.Count)
            records[k++] = left[i++];

        while (j < right.Count)
            records[k++] = right[j++];
    }

    static void DisplayOrders(List<Order> records)
    {
        foreach (Order o in records)
        {
            Console.WriteLine(
                o.OrderId + " | " +
                o.CustomerId + " | " +
                o.Amount);
        }
    }

    // ==========================================
    // TASK 3 - DUPLICATE DETECTION USING HASHSET
    // ==========================================

    static void Task3_DuplicateDetection(List<Order> orders)
    {
        Console.WriteLine("\n========== TASK 3: DUPLICATES ==========");

        HashSet<string> seen = new HashSet<string>();

        int duplicateCount = 0;

        Stopwatch sw = Stopwatch.StartNew();

        foreach (Order order in orders)
        {
            string key =
                order.CustomerId + "|" +
                order.Amount.ToString(CultureInfo.InvariantCulture) + "|" +
                order.CreatedAt.ToString("yyyyMMddHHmm");

            if (!seen.Add(key))
            {
                duplicateCount++;

                Console.WriteLine(
                    "Duplicate Order Found: " + order.OrderId);
            }
        }

        sw.Stop();

        Console.WriteLine("Total duplicate orders: " + duplicateCount);
        Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");

        Console.WriteLine("Time Complexity: O(n) average");
        Console.WriteLine("Space Complexity: O(n)");
    }

    // ==========================================
    // TASK 4 - STACK AND QUEUE
    // ==========================================

    static void Task4_StackAndQueue(List<Order> orders)
    {
        Console.WriteLine("\n========== TASK 4: STACK AND QUEUE ==========");

        // CUSTOM STACK - UNDO ORDER EDIT

        Console.WriteLine("\nCustom Stack:");

        Order order = orders[0].Copy();

        MyStack<OrderEdit> customStack =
            new MyStack<OrderEdit>();

        decimal oldAmount = order.Amount;

        customStack.Push(new OrderEdit(order, oldAmount));

        order.Amount = 9999;

        Console.WriteLine("Edited Amount: " + order.Amount);

        OrderEdit edit = customStack.Pop();

        edit.Order.Amount = edit.PreviousAmount;

        Console.WriteLine("After Undo: " + order.Amount);

        // BUILT-IN STACK

        Console.WriteLine("\nBuilt-in Stack:");

        Stack<OrderEdit> builtInStack =
            new Stack<OrderEdit>();

        Order order2 = orders[1].Copy();

        builtInStack.Push(
            new OrderEdit(order2, order2.Amount));

        order2.Amount = 8888;

        Console.WriteLine("Edited Amount: " + order2.Amount);

        OrderEdit previous = builtInStack.Pop();

        previous.Order.Amount = previous.PreviousAmount;

        Console.WriteLine("After Undo: " + order2.Amount);

        // CUSTOM QUEUE - DISPATCH LINE

        Console.WriteLine("\nCustom Queue:");

        MyQueue<Order> customQueue = new MyQueue<Order>();

        foreach (Order o in orders.Take(3))
            customQueue.Enqueue(o);

        while (!customQueue.IsEmpty())
        {
            Order dispatched = customQueue.Dequeue();

            Console.WriteLine(
                "Dispatched Order: " + dispatched.OrderId);
        }

        // BUILT-IN QUEUE

        Console.WriteLine("\nBuilt-in Queue:");

        Queue<Order> builtInQueue = new Queue<Order>();

        foreach (Order o in orders.Take(3))
            builtInQueue.Enqueue(o);

        while (builtInQueue.Count > 0)
        {
            Order dispatched = builtInQueue.Dequeue();

            Console.WriteLine(
                "Dispatched Order: " + dispatched.OrderId);
        }
    }

    // ==========================================
    // TASK 5 - GREEDY AND DYNAMIC PROGRAMMING
    // ==========================================

    static void Task5_Refund()
    {
        Console.WriteLine("\n========== TASK 5: REFUND ==========");

        int amount = 6;

        int[] denominations = { 4, 3, 1 };

        Console.WriteLine("Refund Amount: " + amount);

        // GREEDY APPROACH

        Console.WriteLine("\nGreedy Approach:");

        int greedyCount = 0;
        int remaining = amount;

        foreach (int coin in denominations)
        {
            int count = remaining / coin;

            greedyCount += count;
            remaining %= coin;

            if (count > 0)
                Console.WriteLine(coin + " x " + count);
        }

        Console.WriteLine("Greedy Minimum Coins: " + greedyCount);

        // DYNAMIC PROGRAMMING

        Console.WriteLine("\nDynamic Programming:");

        int[] dp = new int[amount + 1];

        for (int i = 1; i <= amount; i++)
            dp[i] = int.MaxValue;

        dp[0] = 0;

        for (int i = 1; i <= amount; i++)
        {
            foreach (int coin in denominations)
            {
                if (coin <= i && dp[i - coin] != int.MaxValue)
                {
                    dp[i] = Math.Min(
                        dp[i],
                        dp[i - coin] + 1);
                }
            }
        }

        Console.WriteLine("Minimum Coins: " + dp[amount]);

        // DISPLAY DP COINS

        int value = amount;

        Console.Write("Selected Coins: ");

        while (value > 0)
        {
            foreach (int coin in denominations)
            {
                if (coin <= value &&
                    dp[value] == dp[value - coin] + 1)
                {
                    Console.Write(coin + " ");
                    value -= coin;
                    break;
                }
            }
        }

        Console.WriteLine();

        Console.WriteLine("\nGreedy Result: " + greedyCount + " coins");
        Console.WriteLine("DP Result: " + dp[amount] + " coins");

        Console.WriteLine("\nTime Complexity: O(amount * denominations)");
        Console.WriteLine("Space Complexity: O(amount)");
    }
}
