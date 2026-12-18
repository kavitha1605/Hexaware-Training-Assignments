
using System;
using System.Collections.Generic;
using System.Diagnostics;
class Node
{
    public string Data;
    public Node Left, Right;

    public Node(string data)
    {
        Data = data;
        Left = Right = null;
    }
}

class SKUHashTable
{
    private LinkedList<string>[] table;
    private int size;

    public SKUHashTable(int size)
    {
        this.size = size;
        table = new LinkedList<string>[size];
    }

    

private int GetIndex(string key)
{
    int hash = 0;

    foreach (char c in key)
    {
        hash = (hash * 31 + c) % size;
    }

    return hash;
}

    public void Insert(string key)
    {
        int index = GetIndex(key);

        if (table[index] == null)
        {
            table[index] = new LinkedList<string>();
        }

        table[index].AddLast(key);
    }

    public bool Search(string key)
    {
        int index = GetIndex(key);

        if (table[index] == null)
        {
            return false;
        }

        return table[index].Contains(key);
    }

    public void DisplayBucket(string key)
    {
        int index = GetIndex(key);

        Console.WriteLine("Bucket " + index + ":");

        if (table[index] != null)
        {
            foreach (string item in table[index])
            {
                Console.WriteLine(item);
            }
        }
    }
}

class MicroserviceGraph
{
    private Dictionary<string, List<string>> graph =
        new Dictionary<string, List<string>>();

    public void AddService(string service)
    {
        if (!graph.ContainsKey(service))
        {
            graph[service] = new List<string>();
        }
    }

    public void AddDependency(string from, string to)
    {
        AddService(from);
        AddService(to);

        graph[from].Add(to);
    }

    // BFS Traversal
    public void BFS(string start)
    {
        HashSet<string> visited = new HashSet<string>();
        Queue<string> queue = new Queue<string>();

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();

            Console.Write(current + " ");

            foreach (string neighbor in graph[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
    }

    // DFS Traversal
    private void DFSVisit(string current, HashSet<string> visited)
    {
        visited.Add(current);
        Console.Write(current + " ");

        foreach (string neighbor in graph[current])
        {
            if (!visited.Contains(neighbor))
            {
                DFSVisit(neighbor, visited);
            }
        }
    }

    public void DFS(string start)
    {
        HashSet<string> visited = new HashSet<string>();
        DFSVisit(start, visited);
    }

    // Deployment Order
    private bool TopologicalDFS(
        string current,
        HashSet<string> visited,
        HashSet<string> visiting,
        List<string> order)
    {
        if (visiting.Contains(current))
        {
            return false;
        }

        if (visited.Contains(current))
        {
            return true;
        }

        visiting.Add(current);

        foreach (string neighbor in graph[current])
        {
            if (!TopologicalDFS(neighbor, visited, visiting, order))
            {
                return false;
            }
        }

        visiting.Remove(current);
        visited.Add(current);

        order.Insert(0, current);

        return true;
    }

    public bool GetDeploymentOrder(out List<string> order)
    {
        HashSet<string> visited = new HashSet<string>();
        HashSet<string> visiting = new HashSet<string>();

        order = new List<string>();

        foreach (string service in graph.Keys)
        {
            if (!TopologicalDFS(service, visited, visiting, order))
            {
                return false;
            }
        }

        return true;
    }

    // Cycle Detection
    public bool HasCycle()
    {
        List<string> order;

        return !GetDeploymentOrder(out order);
    }
}

class Program
{
    static Node Insert(Node root, string value)
    {
        if (root == null)
        {
            return new Node(value);
        }

        if (string.Compare(value, root.Data, StringComparison.Ordinal) < 0)
        {
            root.Left = Insert(root.Left, value);
        }
        else if (string.Compare(value, root.Data, StringComparison.Ordinal) > 0)
        {
            root.Right = Insert(root.Right, value);
        }

        return root;
    }

    static bool Search(Node root, string value)
    {
        if (root == null)
        {
            return false;
        }

        if (root.Data == value)
        {
            return true;
        }

        if (string.Compare(value, root.Data, StringComparison.Ordinal) < 0)
        {
            return Search(root.Left, value);
        }
        else
        {
            return Search(root.Right, value);
        }
    }

    static void Inorder(Node root)
    {
        if (root != null)
        {
            Inorder(root.Left);
            Console.Write(root.Data + " ");
            Inorder(root.Right);
        }
    }

    static void Preorder(Node root)
    {
        if (root != null)
        {
            Console.Write(root.Data + " ");
            Preorder(root.Left);
            Preorder(root.Right);
        }
    }

    static void Postorder(Node root)
    {
        if (root != null)
        {
            Postorder(root.Left);
            Postorder(root.Right);
            Console.Write(root.Data + " ");
        }
    }

    static void HashingDemo()
{
    Console.WriteLine("\n========== TASK 2: HASHING ==========");

    // Demonstrate collision
    SKUHashTable smallTable = new SKUHashTable(10);

    smallTable.Insert("SKU001");
    smallTable.Insert("SKU010");

    Console.WriteLine("\nCollision Demonstration:");

    smallTable.DisplayBucket("SKU001");

    Console.WriteLine("SKU001 found: " +
        smallTable.Search("SKU001"));

    Console.WriteLine("SKU010 found: " +
        smallTable.Search("SKU010"));

    // Create 100000 SKUs
    int count = 100000;

    SKUHashTable customTable = new SKUHashTable(200003);

    Dictionary<string, string> dictionary =
        new Dictionary<string, string>();

    string[] skus = new string[count];

    for (int i = 0; i < count; i++)
    {
        skus[i] = "SKU" + i.ToString("D6");

        customTable.Insert(skus[i]);

        dictionary.Add(skus[i], "Product" + i);
    }

    // Custom Hash Table lookup
    Stopwatch sw = Stopwatch.StartNew();

    foreach (string sku in skus)
    {
        customTable.Search(sku);
    }

    sw.Stop();

    long customTime = sw.ElapsedMilliseconds;

    // Dictionary lookup
    sw.Restart();

    foreach (string sku in skus)
    {
        dictionary.ContainsKey(sku);
    }

    sw.Stop();

    long dictionaryTime = sw.ElapsedMilliseconds;

    Console.WriteLine("\nLookup Comparison for 100000 SKUs:");

    Console.WriteLine("Custom Hash Table Time: "
        + customTime + " ms");

    Console.WriteLine("Dictionary Time: "
        + dictionaryTime + " ms");

    Console.WriteLine("\nTotal SKUs: " + count);
}

static void GraphDemo()
{
    Console.WriteLine("\n========== TASK 3: GRAPH ==========");

    MicroserviceGraph g = new MicroserviceGraph();

    // Add microservice dependencies
    g.AddDependency("Cart", "Pricing");
    g.AddDependency("Pricing", "Inventory");
    g.AddDependency("Cart", "Payment");
    g.AddDependency("Payment", "Inventory");
    g.AddDependency("Shipping", "Inventory");

    // BFS
    Console.WriteLine("\nBFS Traversal from Cart:");
    g.BFS("Cart");

    // DFS
    Console.WriteLine("\n\nDFS Traversal from Cart:");
    g.DFS("Cart");

    // Deployment order
    Console.WriteLine("\n\nValid Deployment Order:");

    List<string> order;

    if (g.GetDeploymentOrder(out order))
    {
        foreach (string service in order)
        {
            Console.Write(service + " ");
        }
    }
    else
    {
        Console.WriteLine("Circular dependency detected!");
    }

    // Demonstrate circular dependency
    Console.WriteLine("\n\nCircular Dependency Test:");

    MicroserviceGraph cycleGraph = new MicroserviceGraph();

    cycleGraph.AddDependency("Cart", "Pricing");
    cycleGraph.AddDependency("Pricing", "Inventory");

    // Create a cycle
    cycleGraph.AddDependency("Inventory", "Cart");

    if (cycleGraph.HasCycle())
    {
        Console.WriteLine("Circular dependency detected!");
    }
    else
    {
        Console.WriteLine("No circular dependency.");
    }
}

static void SlidingWindowDemo()
{
    Console.WriteLine("\n========== TASK 4: SLIDING WINDOW ==========");

    // Requests per minute recorded for 24 hours
    int[] requests =
    {
        100, 120, 150, 180, 200, 250,
        300, 350, 400, 450, 500, 550,
        600, 650, 700, 750, 800, 850,
        900, 950, 1000, 850, 700, 500
    };

    int windowSize = 3;

    // Calculate first 3-hour window
    int currentSum = 0;

    for (int i = 0; i < windowSize; i++)
    {
        currentSum += requests[i];
    }

    int maxSum = currentSum;
    int startHour = 0;

    // Sliding Window
    for (int i = windowSize; i < requests.Length; i++)
    {
        currentSum = currentSum + requests[i]
                     - requests[i - windowSize];

        if (currentSum > maxSum)
        {
            maxSum = currentSum;
            startHour = i - windowSize + 1;
        }
    }

    Console.WriteLine("\nBusiest 3-Hour Window:");

    Console.WriteLine("Starting Hour: " + startHour);

    Console.WriteLine("Ending Hour: " + (startHour + 2));

    Console.WriteLine("Maximum RPM Sum: " + maxSum);

    Console.WriteLine("Average RPM: " + (maxSum / 3.0));
}


static void TwoPointersDemo()
{
    Console.WriteLine("\n========== TASK 5: TWO POINTERS ==========");

    // Sorted order values
    int[] orders = { 100, 200, 300, 400, 500, 600, 700 };

    int target = 800;

    int left = 0;
    int right = orders.Length - 1;

    Console.WriteLine("\nGift Card Value: " + target);
    Console.WriteLine("Matching Pairs:");

    bool found = false;

    while (left < right)
    {
        int sum = orders[left] + orders[right];

        if (sum == target)
        {
            Console.WriteLine(
                orders[left] + " + " + orders[right] + " = " + target);

            found = true;

            left++;
            right--;
        }
        else if (sum < target)
        {
            left++;
        }
        else
        {
            right--;
        }
    }

    if (!found)
    {
        Console.WriteLine("No matching pairs found.");
    }
}


    static void Main()
    {
        Node root = null;

        string[] categories =
        {
            "Kitchen", "Electronics", "Sports",
            "Books", "Furniture", "Mobiles",
            "Clothing", "Grocery", "Jewelry",
            "Luggage", "Footwear", "Stationery",
            "Toys", "Watches", "HomeAppliances"
        };

        // Insert 15 categories
        foreach (string category in categories)
        {
            root = Insert(root, category);
        }

        Console.WriteLine("E-COMMERCE PRODUCT CATEGORY BST");

        Console.WriteLine("\nInorder Traversal:");
        Inorder(root);

        Console.WriteLine("\n\nPreorder Traversal:");
        Preorder(root);

        Console.WriteLine("\n\nPostorder Traversal:");
        Postorder(root);

        // Search operation
        Console.WriteLine("\n\nSearch Results:");

        string searchValue = "Electronics";

        if (Search(root, searchValue))
        {
            Console.WriteLine(searchValue + " found in BST");
        }
        else
        {
            Console.WriteLine(searchValue + " not found in BST");
        }

        searchValue = "Beauty";

        if (Search(root, searchValue))
        {
            Console.WriteLine(searchValue + " found in BST");
        }
        else
        {
            Console.WriteLine(searchValue + " not found in BST");
        }
        HashingDemo();
        GraphDemo();
        SlidingWindowDemo();
        TwoPointersDemo();
    }
}
