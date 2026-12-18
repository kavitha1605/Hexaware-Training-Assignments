
using System;
using System.Collections.Generic;

class Node
{
    public int Data;
    public Node? Left;
    public Node? Right;

    public Node(int data)
    {
        Data = data;
        Left = null;
        Right = null;
    }
}

class Program
{
    static Node? root = null;

    // Insert a hub code
    static Node Insert(Node? root, int data)
    {
        if (root == null)
        {
            return new Node(data);
        }

        if (data < root.Data)
        {
            root.Left = Insert(root.Left, data);
        }
        else if (data > root.Data)
        {
            root.Right = Insert(root.Right, data);
        }

        return root;
    }

    // Search for a hub code
    static bool Search(Node? root, int key)
    {
        if (root == null)
        {
            return false;
        }

        if (root.Data == key)
        {
            return true;
        }

        if (key < root.Data)
        {
            return Search(root.Left, key);
        }

        return Search(root.Right, key);
    }

    // Find the height of the tree
    static int Height(Node? root)
    {
        if (root == null)
        {
            return -1;
        }

        int leftHeight = Height(root.Left);
        int rightHeight = Height(root.Right);

        return 1 + Math.Max(leftHeight, rightHeight);
    }

    // Inorder traversal
    static void Inorder(Node? root)
    {
        if (root != null)
        {
            Inorder(root.Left);
            Console.Write(root.Data + " ");
            Inorder(root.Right);
        }
    }


static void HashMapDemo()
{
    Console.WriteLine("\n========== TASK 2: HASHMAP ==========");

    // Store tracking numbers and their scanned hubs
    Dictionary<string, HashSet<string>> parcelMap =
        new Dictionary<string, HashSet<string>>();

    // Sample parcel scan records
    string[,] scans =
    {
        { "TR101", "H01" },
        { "TR102", "H02" },
        { "TR101", "H01" },
        { "TR101", "H03" },
        { "TR102", "H02" },
        { "TR103", "H01" }
    };

    Console.WriteLine("\nParcel Scan Records:");

    for (int i = 0; i < scans.GetLength(0); i++)
    {
        string trackingNumber = scans[i, 0];
        string hubCode = scans[i, 1];

        if (!parcelMap.ContainsKey(trackingNumber))
        {
            parcelMap[trackingNumber] = new HashSet<string>();
        }

        if (parcelMap[trackingNumber].Contains(hubCode))
        {
            Console.WriteLine(
                trackingNumber + " scanned twice at " +
                hubCode + " - Duplicate Scan!");
        }
        else
        {
            parcelMap[trackingNumber].Add(hubCode);

            Console.WriteLine(
                trackingNumber + " scanned at " +
                hubCode + " - First Scan");
        }
    }

    Console.WriteLine("\nTotal Unique Parcels: " +
        parcelMap.Count);
}


static void SlidingWindowDemo()
{
    Console.WriteLine("\n========== TASK 4: SLIDING WINDOW ==========");

    // Parcel counts for 12 hours
    int[] parcels =
    {
        120, 150, 180, 200,
        250, 300, 350, 400,
        450, 500, 550, 600
    };

    int windowSize = 4;

    // Calculate the first 4-hour window
    int windowSum = 0;

    for (int i = 0; i < windowSize; i++)
    {
        windowSum += parcels[i];
    }

    int maxSum = windowSum;
    int bestStart = 0;

    // Slide the window
    for (int i = windowSize; i < parcels.Length; i++)
    {
        windowSum = windowSum - parcels[i - windowSize]
                    + parcels[i];

        if (windowSum > maxSum)
        {
            maxSum = windowSum;
            bestStart = i - windowSize + 1;
        }
    }

    double average = (double)maxSum / windowSize;

    Console.WriteLine("\nHourly Parcel Counts:");
    Console.WriteLine(string.Join(", ", parcels));

    Console.WriteLine("\nHighest Average 4-Hour Window:");

    Console.WriteLine("Starting Hour: " + (bestStart + 1));

    Console.WriteLine("Ending Hour: " +
        (bestStart + windowSize));

    Console.WriteLine("Total Parcels: " + maxSum);

    Console.WriteLine("Average Parcels: " + average);
}



static Dictionary<string, List<string>> graph =
    new Dictionary<string, List<string>>();

// Add a hub
static void AddHub(string hub)
{
    graph[hub] = new List<string>();
}

// Add a direct route (two-way connection)
static void AddRoute(string hub1, string hub2)
{
    graph[hub1].Add(hub2);
    graph[hub2].Add(hub1);
}

// BFS - Find shortest route
static void BFS(string start, string destination)
{
    Queue<string> queue = new Queue<string>();

    HashSet<string> visited = new HashSet<string>();

    Dictionary<string, string> previous =
        new Dictionary<string, string>();

    queue.Enqueue(start);
    visited.Add(start);

    while (queue.Count > 0)
    {
        string current = queue.Dequeue();

        if (current == destination)
        {
            break;
        }

        foreach (string neighbour in graph[current])
        {
            if (!visited.Contains(neighbour))
            {
                visited.Add(neighbour);
                previous[neighbour] = current;
                queue.Enqueue(neighbour);
            }
        }
    }

    if (!visited.Contains(destination))
    {
        Console.WriteLine("No route found.");
        return;
    }

    List<string> path = new List<string>();

    string hub = destination;

    while (hub != start)
    {
        path.Add(hub);
        hub = previous[hub];
    }

    path.Add(start);
    path.Reverse();

    Console.WriteLine(string.Join(" -> ", path));
    Console.WriteLine("Total Hops: " + (path.Count - 1));
}

// DFS - Visit all reachable hubs
static void DFS(string hub, HashSet<string> visited)
{
    visited.Add(hub);

    Console.Write(hub + " ");

    foreach (string neighbour in graph[hub])
    {
        if (!visited.Contains(neighbour))
        {
            DFS(neighbour, visited);
        }
    }
}

// Main graph demonstration
static void GraphDemo()
{
    Console.WriteLine("\n========== TASK 3: GRAPH ==========");

    // Create 10 hubs
    for (int i = 1; i <= 10; i++)
    {
        AddHub("H" + i.ToString("D2"));
    }

    // Add direct routes
    AddRoute("H01", "H02");
    AddRoute("H01", "H03");
    AddRoute("H02", "H04");
    AddRoute("H02", "H05");
    AddRoute("H03", "H06");
    AddRoute("H04", "H07");
    AddRoute("H05", "H07");
    AddRoute("H06", "H08");
    AddRoute("H07", "H09");
    AddRoute("H08", "H10");
    AddRoute("H09", "H10");

    // Display adjacency list
    Console.WriteLine("\nHub Connections:");

    foreach (var item in graph)
    {
        Console.WriteLine(
            item.Key + " -> " +
            string.Join(", ", item.Value));
    }

    // Find shortest route using BFS
    Console.WriteLine("\nShortest Route from H01 to H10:");

    BFS("H01", "H10");

    // Find reachable hubs using DFS
    Console.WriteLine("\nReachable Hubs from Central Depot H01:");

    HashSet<string> visited = new HashSet<string>();

    DFS("H01", visited);

    Console.WriteLine();
}


static void TwoPointersDemo()
{
    Console.WriteLine("\n========== TASK 5: TWO POINTERS ==========");

    string route = "H01-H02-H01";

    string[] hubs = route
        .Replace(" ", "")
        .ToUpper()
        .Split('-');

    int left = 0;
    int right = hubs.Length - 1;

    bool isPalindrome = true;

    while (left < right)
    {
        if (hubs[left] != hubs[right])
        {
            isPalindrome = false;
            break;
        }

        left++;
        right--;
    }

    Console.WriteLine("Original Route: " + route);

    Console.WriteLine(isPalindrome
        ? "Result: Palindrome Route"
        : "Result: Not a Palindrome Route");
}




    static void Main()
    {
        Console.WriteLine("========== TASK 1: BST ==========");

        int[] hubCodes = { 50, 30, 70, 20, 40, 60, 80 };

        foreach (int code in hubCodes)
        {
            root = Insert(root, code);
        }

        Console.WriteLine("\nHub Codes Inserted:");
        Console.WriteLine(string.Join(", ", hubCodes));

        Console.WriteLine("\nInorder Traversal:");
        Inorder(root);

        Console.WriteLine("\n\nSearch Hub 60:");
        Console.WriteLine(Search(root, 60) ? "Hub Found" : "Hub Not Found");

        Console.WriteLine("\nSearch Hub 90:");
        Console.WriteLine(Search(root, 90) ? "Hub Found" : "Hub Not Found");

        Console.WriteLine("\nTree Height:");
        Console.WriteLine(Height(root) + " edges");

        // Demonstrate sorted input
        Node? sortedRoot = null;

        int[] sortedCodes = { 10, 20, 30, 40, 50 };

        foreach (int code in sortedCodes)
        {
            sortedRoot = Insert(sortedRoot, code);
        }

        Console.WriteLine("\nHeight with Sorted Input:");
        Console.WriteLine(Height(sortedRoot) + " edges");
        HashMapDemo();
        GraphDemo();
        SlidingWindowDemo();
        TwoPointersDemo();
    }
}
