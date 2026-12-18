
using System;
using System.Collections.Generic;

class Node
{
    public int Data;
    public Node Left, Right;

    public Node(int data)
    {
        Data = data;
        Left = Right = null;
    }
}

class ClaimRecord
{
    public string ClaimID;
    public string PolicyNumber;
    public string IncidentDate;

    public ClaimRecord(string id, string policy, string date)
    {
        ClaimID = id;
        PolicyNumber = policy;
        IncidentDate = date;
    }
}

class ClaimGraph
{
    private Dictionary<string, List<string>> graph =
        new Dictionary<string, List<string>>();

    // Add approval stage
    public void AddStage(string stage)
    {
        if (!graph.ContainsKey(stage))
        {
            graph[stage] = new List<string>();
        }
    }

    // Add directed connection
    public void AddConnection(string from, string to)
    {
        AddStage(from);
        AddStage(to);

        graph[from].Add(to);
    }

    // BFS to find shortest path
    public void BFS(string start, string destination)
    {
        if (!graph.ContainsKey(start) ||
            !graph.ContainsKey(destination))
        {
            Console.WriteLine("Invalid stage.");
            return;
        }

        Queue<string> queue = new Queue<string>();

        HashSet<string> visited = new HashSet<string>();

        Dictionary<string, string> previous =
            new Dictionary<string, string>();

        queue.Enqueue(start);
        visited.Add(start);

        bool found = false;

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();

            if (current == destination)
            {
                found = true;
                break;
            }

            foreach (string neighbor in graph[current])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    previous[neighbor] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (!found)
        {
            Console.WriteLine("No path found.");
            return;
        }

        // Reconstruct shortest path
        List<string> path = new List<string>();

        string stage = destination;

        while (stage != start)
        {
            path.Add(stage);
            stage = previous[stage];
        }

        path.Add(start);
        path.Reverse();

        Console.WriteLine(string.Join(" -> ", path));
    }

    // DFS cycle detection
    private bool DetectCycleDFS(
        string current,
        HashSet<string> visited,
        HashSet<string> visiting)
    {
        visited.Add(current);
        visiting.Add(current);

        foreach (string neighbor in graph[current])
        {
            if (visiting.Contains(neighbor))
            {
                return true;
            }

            if (!visited.Contains(neighbor))
            {
                if (DetectCycleDFS(neighbor, visited, visiting))
                {
                    return true;
                }
            }
        }

        visiting.Remove(current);

        return false;
    }

    public bool HasCycle()
    {
        HashSet<string> visited = new HashSet<string>();
        HashSet<string> visiting = new HashSet<string>();

        foreach (string stage in graph.Keys)
        {
            if (!visited.Contains(stage))
            {
                if (DetectCycleDFS(stage, visited, visiting))
                {
                    return true;
                }
            }
        }

        return false;
    }
}

class Program
{
    // Insert claim ID
    static Node Insert(Node root, int value)
    {
        if (root == null)
        {
            return new Node(value);
        }

        if (value < root.Data)
        {
            root.Left = Insert(root.Left, value);
        }
        else if (value > root.Data)
        {
            root.Right = Insert(root.Right, value);
        }

        return root;
    }

    // Search claim ID
    static bool Search(Node root, int value)
    {
        if (root == null)
        {
            return false;
        }

        if (root.Data == value)
        {
            return true;
        }

        if (value < root.Data)
        {
            return Search(root.Left, value);
        }
        else
        {
            return Search(root.Right, value);
        }
    }

    // Inorder Traversal
    static void Inorder(Node root)
    {
        if (root != null)
        {
            Inorder(root.Left);
            Console.Write(root.Data + " ");
            Inorder(root.Right);
        }
    }

    // Preorder Traversal
    static void Preorder(Node root)
    {
        if (root != null)
        {
            Console.Write(root.Data + " ");
            Preorder(root.Left);
            Preorder(root.Right);
        }
    }

    // Postorder Traversal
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

    List<ClaimRecord> claims = new List<ClaimRecord>
    {
        new ClaimRecord("C101", "POL123", "10-12-2026"),
        new ClaimRecord("C102", "pol123", "10-12-2026"),
        new ClaimRecord("C103", "POL 123", "10-12-2026"),
        new ClaimRecord("C104", "POL456", "11-12-2026"),
        new ClaimRecord("C105", "POL789", "12-12-2026")
    };

    HashSet<string> claimSet = new HashSet<string>();

    Console.WriteLine("\nClaim Duplicate Detection:");

    if (claims.Count == 0)
    {
        Console.WriteLine("No claims available.");
    }
    else
    {
        foreach (ClaimRecord claim in claims)
        {
            // Remove spaces and convert to uppercase
            string policy = claim.PolicyNumber
                .Replace(" ", "")
                .ToUpper();

            // Create unique key
            string key = policy + "|" + claim.IncidentDate;

            if (claimSet.Contains(key))
            {
                Console.WriteLine(
                    claim.ClaimID + " - Duplicate Claim");
            }
            else
            {
                claimSet.Add(key);

                Console.WriteLine(
                    claim.ClaimID + " - Unique Claim");
            }
        }
    }

    // Empty input test
    Console.WriteLine("\nEmpty Input Test:");

    List<ClaimRecord> emptyClaims = new List<ClaimRecord>();

    if (emptyClaims.Count == 0)
    {
        Console.WriteLine("No claims available.");
    }

    Console.WriteLine("\nCollision Handling:");
    Console.WriteLine(
        "HashSet handles hash collisions internally using equality checking.");
}

static void GraphDemo()
{
    Console.WriteLine("\n========== TASK 3: GRAPH ==========");

    ClaimGraph g = new ClaimGraph();

    // Add claim approval stages
    g.AddConnection("Registration", "Assessment");
    g.AddConnection("Assessment", "Surveyor");
    g.AddConnection("Surveyor", "Settlement");
    g.AddConnection("Assessment", "Settlement");

    // BFS shortest path
    Console.WriteLine("\nShortest Path:");

    g.BFS("Registration", "Settlement");

    // DFS cycle detection
    Console.WriteLine("\nCycle Detection:");

    if (g.HasCycle())
    {
        Console.WriteLine("Loop detected!");
    }
    else
    {
        Console.WriteLine("No loop detected.");
    }

    // Demonstrate a loop
    ClaimGraph cycleGraph = new ClaimGraph();

    cycleGraph.AddConnection("Registration", "Assessment");
    cycleGraph.AddConnection("Assessment", "Surveyor");
    cycleGraph.AddConnection("Surveyor", "Registration");

    Console.WriteLine("\nCircular Dependency Test:");

    if (cycleGraph.HasCycle())
    {
        Console.WriteLine("Loop detected!");
    }
    else
    {
        Console.WriteLine("No loop detected.");
    }
}


static void SlidingWindowDemo()
{
    Console.WriteLine("\n========== TASK 4: SLIDING WINDOW ==========");

    // Daily insurance claim counts
    int[] claims =
    {
        120, 150, 90, 130, 160, 180,
        80, 110, 140, 170, 190, 200
    };

    int currentRun = 0;
    int longestRun = 0;
    int startDay = -1;

    // Find longest consecutive run
    for (int i = 0; i < claims.Length; i++)
    {
        if (claims[i] > 100)
        {
            currentRun++;

            if (currentRun > longestRun)
            {
                longestRun = currentRun;
                startDay = i - currentRun + 1;
            }
        }
        else
        {
            currentRun = 0;
        }
    }

    Console.WriteLine("\nLongest Consecutive Run:");

    if (longestRun > 0)
    {
        Console.WriteLine("Starting Day: " + (startDay + 1));

        Console.WriteLine("Ending Day: " +
            (startDay + longestRun));

        Console.WriteLine("Total Consecutive Days: " +
            longestRun);
    }
    else
    {
        Console.WriteLine("No days exceeded 100 claims.");
    }
}


static void TwoPointersDemo()
{
    Console.WriteLine("\n========== TASK 5: TWO POINTERS ==========");

    // Sorted claim IDs from two regions
    int[] regionA = { 101, 105, 110, 120 };
    int[] regionB = { 102, 106, 115, 125 };

    int i = 0;
    int j = 0;

    List<int> merged = new List<int>();

    // Compare elements from both arrays
    while (i < regionA.Length && j < regionB.Length)
    {
        if (regionA[i] < regionB[j])
        {
            merged.Add(regionA[i]);
            i++;
        }
        else
        {
            merged.Add(regionB[j]);
            j++;
        }
    }

    // Add remaining elements from Region A
    while (i < regionA.Length)
    {
        merged.Add(regionA[i]);
        i++;
    }

    // Add remaining elements from Region B
    while (j < regionB.Length)
    {
        merged.Add(regionB[j]);
        j++;
    }

    Console.WriteLine("Region A Claims: " +
        string.Join(", ", regionA));

    Console.WriteLine("Region B Claims: " +
        string.Join(", ", regionB));

    Console.WriteLine("Merged Sorted Claims: " +
        string.Join(", ", merged));
}



    static void Main()
    {
        Node root = null;

        // Sample claim IDs
        int[] claimIDs =
        {
            105, 80, 120, 60, 90,
            110, 140, 50, 70, 85
        };

        // Insert claim IDs
        foreach (int id in claimIDs)
        {
            root = Insert(root, id);
        }

        Console.WriteLine("INSURANCE CLAIMS BST");

        Console.WriteLine("\nInorder Traversal:");
        Inorder(root);

        Console.WriteLine("\n\nPreorder Traversal:");
        Preorder(root);

        Console.WriteLine("\n\nPostorder Traversal:");
        Postorder(root);

        // Search operation
        Console.WriteLine("\n\nSearch Results:");

        int searchID = 90;

        if (Search(root, searchID))
        {
            Console.WriteLine("Claim ID " + searchID + " found");
        }
        else
        {
            Console.WriteLine("Claim ID " + searchID + " not found");
        }

        searchID = 200;

        if (Search(root, searchID))
        {
            Console.WriteLine("Claim ID " + searchID + " found");
        }
        else
        {
            Console.WriteLine("Claim ID " + searchID + " not found");
        }

        Console.WriteLine("\nInorder traversal displays claim IDs in sorted order.");
        HashingDemo();
        GraphDemo();
        SlidingWindowDemo();
        TwoPointersDemo();
    }
}
