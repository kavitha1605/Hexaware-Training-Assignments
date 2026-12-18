using System.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Diagnostics;

class Transaction
{
    public int TransactionId { get; set; }
    public string AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Merchant { get; set; }
    public DateTime PostingDate { get; set; }

    public Transaction(int id, string account,
        decimal amount, string merchant, DateTime date)
    {
        TransactionId = id;
        AccountId = account;
        Amount = amount;
        Merchant = merchant;
        PostingDate = date;
    }
}

// CUSTOM QUEUE WITHOUT COLLECTIONS

class MyQueue
{
    private Transaction[] items = new Transaction[100];
    private int front = 0;
    private int rear = -1;

    public void Enqueue(Transaction transaction)
    {
        if (rear == items.Length - 1)
        {
            Console.WriteLine("Queue is full");
            return;
        }

        items[++rear] = transaction;
    }

    public Transaction? Dequeue()
    {
        if (front > rear)
            return null;

        return items[front++];
    }

    public bool IsEmpty()
    {
        return front > rear;
    }
}


// CUSTOM STACK WITHOUT COLLECTIONS

class MyStack
{
    private decimal[] items = new decimal[100];
    private int top = -1;

    public void Push(decimal amount)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("Stack is full");
            return;
        }

        items[++top] = amount;
    }

    public decimal Pop()
    {
        if (top == -1)
            return -1;

        return items[top--];
    }

    public bool IsEmpty()
    {
        return top == -1;
    }
}

class Program
{
    static void Main()
{
    List<Transaction> transactions = GenerateTransactions();

    SaveTransactions(transactions);

    Console.WriteLine("Sample transactions.csv created.");
    Console.WriteLine("Total transactions: " + transactions.Count);

    Task1_Searching(transactions);
    Task2_Sorting(transactions);
    Task3_DuplicateDetection(transactions);
    Task4_QueueAndStack(transactions);
    Task5_MinMax(transactions);
}

    static List<Transaction> GenerateTransactions()
    {
        List<Transaction> transactions = new List<Transaction>();

        Random random = new Random(10);

        string[] merchants =
        {
            "Amazon", "Flipkart", "Walmart",
            "Myntra", "Reliance", "BigBasket"
        };

        DateTime startDate = new DateTime(2026, 12, 1, 0, 0, 0);

        for (int i = 1; i <= 100000; i++)
        {
            int accountNumber = random.Next(1, 1001);

            string accountId = "A" + accountNumber;

            decimal amount = random.Next(100, 10000);

            string merchant = merchants[
                random.Next(merchants.Length)];

            DateTime postingDate = startDate.AddSeconds(
                random.Next(0, 7 * 24 * 60 * 60));

            transactions.Add(new Transaction(
                i + 10000,
                accountId,
                amount,
                merchant,
                postingDate
            ));
        }

        // Add two transactions with the same details
        DateTime duplicateTime = startDate.AddHours(10);

        transactions[0] = new Transaction(
            10001, "A100", 500, "Amazon", duplicateTime);

        transactions[1] = new Transaction(
            10002, "A100", 500, "Amazon",
            duplicateTime.AddSeconds(30));

        // Add two transactions with the same timestamp
        transactions[2] = new Transaction(
            10003, "A200", 750, "Flipkart", duplicateTime);

        transactions[3] = new Transaction(
            10004, "A200", 1200, "Myntra", duplicateTime);

        return transactions;
    }

    static void SaveTransactions(List<Transaction> transactions)
    {
        using (StreamWriter writer =
            new StreamWriter("transactions.csv"))
        {
            writer.WriteLine(
                "transactionId,accountId,amount,merchant,postingDate");

            foreach (Transaction t in transactions)
            {
                writer.WriteLine(
                    $"{t.TransactionId}," +
                    $"{t.AccountId}," +
                    $"{t.Amount.ToString(CultureInfo.InvariantCulture)}," +
                    $"{t.Merchant}," +
                    $"{t.PostingDate:yyyy-MM-dd HH:mm:ss}");
            }
        }
    }

static void Task1_Searching(List<Transaction> transactions)
{
    Console.WriteLine("\n========== TASK 1: SEARCHING ==========");

    // Get sorted transaction IDs
    List<int> ids = transactions
        .Select(t => t.TransactionId)
        .OrderBy(id => id)
        .ToList();

    int n = ids.Count;

    // LINEAR SEARCH COMPARISONS

    int linearBest = LinearSearch(ids, ids[0], out _);
    int linearWorst = LinearSearch(ids, ids[n - 1], out _);

    double linearAverage = (n + 1) / 2.0;

    // BINARY SEARCH COMPARISONS

    int binaryBest = BinarySearch(ids, ids[n / 2], out _);

    int binaryWorst = 0;
    int totalBinaryComparisons = 0;

    foreach (int id in ids)
    {
        int count = BinarySearch(ids, id, out _);
        totalBinaryComparisons += count;

        if (count > binaryWorst)
            binaryWorst = count;
    }

    double binaryAverage =
        totalBinaryComparisons / (double)n;

    Console.WriteLine("\nLinear Search:");
    Console.WriteLine("Best Case: " + linearBest);
    Console.WriteLine("Average Case: " + linearAverage);
    Console.WriteLine("Worst Case: " + linearWorst);

    Console.WriteLine("\nBinary Search:");
    Console.WriteLine("Best Case: " + binaryBest);
    Console.WriteLine("Average Case: " + binaryAverage);
    Console.WriteLine("Worst Case: " + binaryWorst);

    // BENCHMARKING

    int target = ids[n / 2];

    Stopwatch sw = Stopwatch.StartNew();

    for (int i = 0; i < 1000; i++)
    {
        LinearSearch(ids, target, out _);
    }

    sw.Stop();

    Console.WriteLine("\nLinear Search Time: " +
                      sw.Elapsed.TotalMilliseconds + " ms");

    sw.Restart();

    for (int i = 0; i < 1000; i++)
    {
        BinarySearch(ids, target, out _);
    }

    sw.Stop();

    Console.WriteLine("Binary Search Time: " +
                      sw.Elapsed.TotalMilliseconds + " ms");
}


// LINEAR SEARCH

static int LinearSearch(
    List<int> ids, int target, out int comparisons)
{
    comparisons = 0;

    for (int i = 0; i < ids.Count; i++)
    {
        comparisons++;

        if (ids[i] == target)
            return comparisons;
    }

    return comparisons;
}


// BINARY SEARCH

static int BinarySearch(
    List<int> ids, int target, out int comparisons)
{
    int low = 0;
    int high = ids.Count - 1;

    comparisons = 0;

    while (low <= high)
    {
        int mid = low + (high - low) / 2;

        comparisons++;

        if (ids[mid] == target)
            return comparisons;

        else if (ids[mid] < target)
            low = mid + 1;

        else
            high = mid - 1;
    }

    return comparisons;
}


// TASK 2 - INSERTION SORT AND MERGE SORT


static void Task2_Sorting(List<Transaction> transactions)
{
    Console.WriteLine("\n========== TASK 2: SORTING ==========");

    // Select one customer's transactions
    string selectedAccount = "A200";

    List<Transaction> customerTransactions = transactions
        .Where(t => t.AccountId == selectedAccount)
        .ToList();

    Console.WriteLine("Customer Account: " + selectedAccount);
    Console.WriteLine("Total Transactions: " + customerTransactions.Count);

    // Create separate lists for both algorithms
    List<Transaction> insertionData =
        new List<Transaction>(customerTransactions);

    List<Transaction> mergeData =
        new List<Transaction>(customerTransactions);

    Stopwatch sw = Stopwatch.StartNew();

    InsertionSort(insertionData);

    sw.Stop();

    Console.WriteLine("\nInsertion Sort Time: " +
                      sw.Elapsed.TotalMilliseconds + " ms");

    Console.WriteLine("First 5 transactions:");
    DisplayTransactions(insertionData);

    // MERGE SORT
    sw.Restart();

    MergeSort(mergeData, 0, mergeData.Count - 1);

    sw.Stop();

    Console.WriteLine("\nMerge Sort Time: " +
                      sw.Elapsed.TotalMilliseconds + " ms");

    Console.WriteLine("First 5 transactions:");
    DisplayTransactions(mergeData);

    // CHECK STABILITY
    int firstPosition = -1;
    int secondPosition = -1;

    for (int i = 0; i < insertionData.Count; i++)
    {
        if (insertionData[i].TransactionId == 10003)
            firstPosition = i;

        if (insertionData[i].TransactionId == 10004)
            secondPosition = i;
    }

    Console.WriteLine("\nStability Check:");

    if (firstPosition < secondPosition)
        Console.WriteLine("Original order is maintained.");
    else
        Console.WriteLine("Original order is not maintained.");

    Console.WriteLine("Transaction 10003 Position: " + firstPosition);
    Console.WriteLine("Transaction 10004 Position: " + secondPosition);
}



// INSERTION SORT

static void InsertionSort(List<Transaction> transactions)
{
    for (int i = 1; i < transactions.Count; i++)
    {
        Transaction key = transactions[i];
        int j = i - 1;

        while (j >= 0 &&
               transactions[j].PostingDate > key.PostingDate)
        {
            transactions[j + 1] = transactions[j];
            j--;
        }

        transactions[j + 1] = key;
    }
}


// MERGE SORT

static void MergeSort(
    List<Transaction> transactions, int left, int right)
{
    if (left >= right)
        return;

    int mid = (left + right) / 2;

    MergeSort(transactions, left, mid);
    MergeSort(transactions, mid + 1, right);

    Merge(transactions, left, mid, right);
}


// MERGE TWO SORTED PARTS

static void Merge(
    List<Transaction> transactions,
    int left, int mid, int right)
{
    List<Transaction> temp = new List<Transaction>();

    int i = left;
    int j = mid + 1;

    while (i <= mid && j <= right)
    {
        if (transactions[i].PostingDate <=
            transactions[j].PostingDate)
        {
            temp.Add(transactions[i]);
            i++;
        }
        else
        {
            temp.Add(transactions[j]);
            j++;
        }
    }

    while (i <= mid)
    {
        temp.Add(transactions[i]);
        i++;
    }

    while (j <= right)
    {
        temp.Add(transactions[j]);
        j++;
    }

    for (int k = 0; k < temp.Count; k++)
    {
        transactions[left + k] = temp[k];
    }
}


// DISPLAY FIRST 5 TRANSACTIONS

static void DisplayTransactions(List<Transaction> transactions)
{
    int count = Math.Min(5, transactions.Count);

    for (int i = 0; i < count; i++)
    {
        Transaction t = transactions[i];

        Console.WriteLine(
            t.TransactionId + " | " +
            t.AccountId + " | " +
            t.Amount + " | " +
            t.Merchant + " | " +
            t.PostingDate);
    }
}



// TASK 3 - DUPLICATE TRANSACTION DETECTION

static void Task3_DuplicateDetection(
    List<Transaction> transactions)
{
    Console.WriteLine(
        "\n========== TASK 3: DUPLICATE DETECTION ==========");

    Dictionary<string, List<Transaction>> transactionMap =
        new Dictionary<string, List<Transaction>>();

    int duplicateCount = 0;

    foreach (Transaction current in transactions)
    {
        string key =
            current.AccountId + "|" +
            current.Amount.ToString(CultureInfo.InvariantCulture) + "|" +
            current.Merchant;

        if (transactionMap.ContainsKey(key))
        {
            foreach (Transaction previous in transactionMap[key])
            {
                double difference = Math.Abs(
                    (current.PostingDate - previous.PostingDate)
                    .TotalSeconds);

                if (difference <= 60)
                {
                    Console.WriteLine(
                        "Duplicate transaction found:");

                    Console.WriteLine(
                        "Previous ID: " + previous.TransactionId);

                    Console.WriteLine(
                        "Current ID: " + current.TransactionId);

                    Console.WriteLine(
                        "Account: " + current.AccountId);

                    Console.WriteLine(
                        "Amount: " + current.Amount);

                    Console.WriteLine(
                        "Merchant: " + current.Merchant);

                    Console.WriteLine(
                        "Time difference: " + difference +
                        " seconds");

                    Console.WriteLine();

                    duplicateCount++;
                }
            }

            transactionMap[key].Add(current);
        }
        else
        {
            transactionMap[key] = new List<Transaction>();
            transactionMap[key].Add(current);
        }
    }

    Console.WriteLine(
        "Total duplicate postings found: " + duplicateCount);
}


static void Task4_QueueAndStack(List<Transaction> transactions)
{
    Console.WriteLine("\n========== TASK 4: QUEUE AND STACK ==========");

    // CUSTOM QUEUE
    MyQueue reviewQueue = new MyQueue();

    reviewQueue.Enqueue(transactions[0]);
    reviewQueue.Enqueue(transactions[1]);
    reviewQueue.Enqueue(transactions[2]);

    Console.WriteLine("\nManual Review Queue:");

    while (!reviewQueue.IsEmpty())
    {
        Transaction? t = reviewQueue.Dequeue();

if (t != null)
{
    Console.WriteLine("Reviewed Transaction: " + t.TransactionId);
}
    }

    // CUSTOM STACK
    MyStack adjustmentStack = new MyStack();

    adjustmentStack.Push(500);
    adjustmentStack.Push(1000);
    adjustmentStack.Push(1500);

    Console.WriteLine("\nAdjustment Stack:");

    while (!adjustmentStack.IsEmpty())
    {
        Console.WriteLine("Reversed Adjustment: " + adjustmentStack.Pop());
    }
}


 // TASK 5 - DIVIDE AND CONQUER

static void Task5_MinMax(List<Transaction> transactions)
{
    Console.WriteLine("\n========== TASK 5: DIVIDE AND CONQUER ==========");

    // BRUTE FORCE

    Stopwatch sw = Stopwatch.StartNew();

    decimal min = transactions[0].Amount;
    decimal max = transactions[0].Amount;

    foreach (Transaction t in transactions)
    {
        if (t.Amount < min)
            min = t.Amount;

        if (t.Amount > max)
            max = t.Amount;
    }

    sw.Stop();

    Console.WriteLine("\nBrute Force:");
    Console.WriteLine("Minimum Amount: " + min);
    Console.WriteLine("Maximum Amount: " + max);
    Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");


    // DIVIDE AND CONQUER

    sw.Restart();

    decimal[] amounts = transactions
        .Select(t => t.Amount)
        .ToArray();

    (decimal minimum, decimal maximum) =
        FindMinMax(amounts, 0, amounts.Length - 1);

    sw.Stop();

    Console.WriteLine("\nDivide and Conquer:");
    Console.WriteLine("Minimum Amount: " + minimum);
    Console.WriteLine("Maximum Amount: " + maximum);
    Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");
}


// RECURSIVE MINIMUM AND MAXIMUM

static (decimal min, decimal max) FindMinMax(
    decimal[] arr, int low, int high)
{
    if (low == high)
        return (arr[low], arr[low]);

    if (high == low + 1)
    {
        if (arr[low] < arr[high])
            return (arr[low], arr[high]);

        return (arr[high], arr[low]);
    }

    int mid = (low + high) / 2;

    var left = FindMinMax(arr, low, mid);

    var right = FindMinMax(arr, mid + 1, high);

    decimal minimum = Math.Min(left.min, right.min);
    decimal maximum = Math.Max(left.max, right.max);

    return (minimum, maximum);
}





}
