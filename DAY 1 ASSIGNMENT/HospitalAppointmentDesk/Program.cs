
using System;
using System.Collections.Generic;
using System.Diagnostics;

// PATIENT CLASS

class Patient
{
    public int PatientId;
    public string PatientName;

    public Patient(int id, string name)
    {
        PatientId = id;
        PatientName = name;
    }
}

class Appointment
{
    public int AppointmentId;
    public int PatientId;
    public int Urgency;
    public DateTime ArrivalTime;

    public Appointment(int id, int patientId, int urgency, DateTime arrival)
    {
        AppointmentId = id;
        PatientId = patientId;
        Urgency = urgency;
        ArrivalTime = arrival;
    }
}


class PatientStack
{
    private Patient[] items = new Patient[100];
    private int top = -1;

    public void Push(Patient patient)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("Stack is full");
            return;
        }

        items[++top] = patient;
    }

    public Patient? Pop()
    {
        if (top == -1)
            return null;

        return items[top--];
    }

    public bool IsEmpty()
    {
        return top == -1;
    }
}

class DoctorAppointment
{
    public int Id;
    public int Start;
    public int End;

    public DoctorAppointment(int id, int start, int end)
    {
        Id = id;
        Start = start;
        End = end;
    }
}



class Program
{
    static void Main()
    {
        List<Patient> patients = new List<Patient>();

        // GENERATE 20,000 PATIENT RECORDS

        for (int i = 1; i <= 20000; i++)
        {
            patients.Add(new Patient(
                10000 + i,
                "Patient" + i
            ));
        }

        Console.WriteLine("Total patients: " + patients.Count);

        Task1_Searching(patients);
        Task2_Sorting();
        Task3_DoubleBooking();
        Task4_QueueAndStack();
        Task5_DynamicProgramming();
    }

    // TASK 1 - SEARCHING

    static void Task1_Searching(List<Patient> patients)
    {
        Console.WriteLine("\n========== TASK 1: PATIENT SEARCHING ==========");

        Random random = new Random(10);

        List<int> searchIds = new List<int>();

        // GENERATE 1,000 SEARCH IDS

        for (int i = 0; i < 1000; i++)
        {
            searchIds.Add(random.Next(10001, 30001));
        }

        // LINEAR SEARCH

        Stopwatch sw = Stopwatch.StartNew();

        foreach (int id in searchIds)
        {
            LinearSearch(patients, id);
        }

        sw.Stop();

        Console.WriteLine("\nLinear Search Time: " +
            sw.Elapsed.TotalMilliseconds + " ms");

        // BINARY SEARCH

        sw.Restart();

        foreach (int id in searchIds)
        {
            BinarySearch(patients, id);
        }

        sw.Stop();

        Console.WriteLine("Binary Search Time: " +
            sw.Elapsed.TotalMilliseconds + " ms");

        // DISPLAY ONE SEARCH RESULT

        int target = searchIds[0];

        Patient result = BinarySearch(patients, target);

        Console.WriteLine("\nSample Search:");

        if (result != null)
        {
            Console.WriteLine("Patient ID: " + result.PatientId);
            Console.WriteLine("Patient Name: " + result.PatientName);
        }
        else
        {
            Console.WriteLine("Patient not found.");
        }
    }

    // LINEAR SEARCH METHOD

    static Patient LinearSearch(List<Patient> patients, int target)
    {
        foreach (Patient patient in patients)
        {
            if (patient.PatientId == target)
                return patient;
        }

        return null;
    }

    // BINARY SEARCH METHOD

    static Patient BinarySearch(List<Patient> patients, int target)
    {
        int low = 0;
        int high = patients.Count - 1;

        while (low <= high)
        {
            int mid = (low + high) / 2;

            if (patients[mid].PatientId == target)
                return patients[mid];

            else if (patients[mid].PatientId < target)
                low = mid + 1;

            else
                high = mid - 1;
        }

        return null;
    }


static void Task2_Sorting()
{
    Console.WriteLine("\n========== TASK 2: APPOINTMENT SORTING ==========");

    List<Appointment> appointments = new List<Appointment>();

    Random random = new Random(20);

    // Generate 20,000 appointments

    for (int i = 1; i <= 20000; i++)
    {
        appointments.Add(new Appointment(
            i,
            random.Next(10001, 30001),
            random.Next(1, 6),
            DateTime.Today.AddMinutes(random.Next(0, 600))
        ));
    }

    List<Appointment> selectionData =
        new List<Appointment>(appointments);

    List<Appointment> quickData =
        new List<Appointment>(appointments);

    int selectionSwaps = 0;
    int quickSwaps = 0;

    Stopwatch sw = Stopwatch.StartNew();

    SelectionSort(selectionData, ref selectionSwaps);

    sw.Stop();

    Console.WriteLine("\nSelection Sort:");
    Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");
    Console.WriteLine("Swaps: " + selectionSwaps);

    sw.Restart();

    QuickSort(quickData, 0, quickData.Count - 1, ref quickSwaps);

    sw.Stop();

    Console.WriteLine("\nQuick Sort:");
    Console.WriteLine("Time: " + sw.Elapsed.TotalMilliseconds + " ms");
    Console.WriteLine("Swaps: " + quickSwaps);

    Console.WriteLine("\nFirst 5 sorted appointments:");

    for (int i = 0; i < 5; i++)
    {
        Appointment a = quickData[i];

        Console.WriteLine(
            "ID: " + a.AppointmentId +
            " | Urgency: " + a.Urgency +
            " | Arrival: " + a.ArrivalTime
        );
    }
}


// COMPARE APPOINTMENT PRIORITY

static bool ComesBefore(Appointment a, Appointment b)
{
    if (a.Urgency != b.Urgency)
        return a.Urgency < b.Urgency;

    return a.ArrivalTime < b.ArrivalTime;
}


// SELECTION SORT

static void SelectionSort(
    List<Appointment> appointments,
    ref int swaps)
{
    for (int i = 0; i < appointments.Count - 1; i++)
    {
        int minIndex = i;

        for (int j = i + 1; j < appointments.Count; j++)
        {
            if (ComesBefore(appointments[j], appointments[minIndex]))
            {
                minIndex = j;
            }
        }

        if (minIndex != i)
        {
            Appointment temp = appointments[i];
            appointments[i] = appointments[minIndex];
            appointments[minIndex] = temp;

            swaps++;
        }
    }
}


// QUICK SORT

static void QuickSort(
    List<Appointment> appointments,
    int low,
    int high,
    ref int swaps)
{
    if (low < high)
    {
        int pivot = Partition(appointments, low, high, ref swaps);

        QuickSort(appointments, low, pivot - 1, ref swaps);

        QuickSort(appointments, pivot + 1, high, ref swaps);
    }
}


// PARTITION METHOD

static int Partition(
    List<Appointment> appointments,
    int low,
    int high,
    ref int swaps)
{
    Appointment pivot = appointments[high];

    int i = low - 1;

    for (int j = low; j < high; j++)
    {
        if (ComesBefore(appointments[j], pivot))
        {
            i++;

            if (i != j)
            {
                Appointment temp = appointments[i];
                appointments[i] = appointments[j];
                appointments[j] = temp;

                swaps++;
            }
        }
    }

    if (i + 1 != high)
    {
        Appointment temp = appointments[i + 1];
        appointments[i + 1] = appointments[high];
        appointments[high] = temp;

        swaps++;
    }

    return i + 1;
}


static void Task3_DoubleBooking()
{
    Console.WriteLine("\n========== TASK 3: DOUBLE BOOKING DETECTION ==========");

    HashSet<string> bookedSlots = new HashSet<string>();

    // Sample appointments
    List<Appointment> appointments = new List<Appointment>();

    appointments.Add(new Appointment(
        1, 1001, 1, DateTime.Today.AddHours(10)));

    appointments.Add(new Appointment(
        2, 1002, 2, DateTime.Today.AddHours(10)));

    appointments.Add(new Appointment(
        3, 1001, 3, DateTime.Today.AddHours(10)));

    appointments.Add(new Appointment(
        4, 1003, 1, DateTime.Today.AddHours(11)));

    int duplicates = 0;

    foreach (Appointment a in appointments)
    {
        string key = a.PatientId + "|" +
                     a.ArrivalTime.ToString("yyyy-MM-dd HH:mm");

        if (bookedSlots.Contains(key))
        {
            Console.WriteLine(
                "Double booking detected for Patient ID: " +
                a.PatientId);

            duplicates++;
        }
        else
        {
            bookedSlots.Add(key);
        }
    }

    Console.WriteLine("Total double bookings: " + duplicates);
}


// CUSTOM QUEUE

class PatientQueue
{
    private Patient[] items = new Patient[100];
    private int front = 0;
    private int rear = -1;

    public void Enqueue(Patient patient)
    {
        if (rear == items.Length - 1)
        {
            Console.WriteLine("Queue is full");
            return;
        }

        items[++rear] = patient;
    }

    public Patient? Dequeue()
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


// CUSTOM STACK


static void Task4_QueueAndStack()
{
    Console.WriteLine("\n========== TASK 4: QUEUE AND STACK ==========");

    // QUEUE - WALK-IN TOKEN LINE

    PatientQueue walkInQueue = new PatientQueue();

    walkInQueue.Enqueue(new Patient(1001, "Arun"));
    walkInQueue.Enqueue(new Patient(1002, "Bala"));
    walkInQueue.Enqueue(new Patient(1003, "Chitra"));

    Console.WriteLine("\nWalk-in Queue:");

    while (!walkInQueue.IsEmpty())
    {
        Patient? p = walkInQueue.Dequeue();

        if (p != null)
            Console.WriteLine("Token Served: " + p.PatientName);
    }

    // STACK - RECENTLY VIEWED PATIENTS

    PatientStack history = new PatientStack();

    history.Push(new Patient(1001, "Arun"));
    history.Push(new Patient(1002, "Bala"));
    history.Push(new Patient(1003, "Chitra"));

    Console.WriteLine("\nRecently Viewed Patients:");

    while (!history.IsEmpty())
    {
        Patient? p = history.Pop();

        if (p != null)
            Console.WriteLine("Recently Viewed: " + p.PatientName);
    }
}





// TASK 5 - DYNAMIC PROGRAMMING

static void Task5_DynamicProgramming()
{
    Console.WriteLine("\n========== TASK 5: DYNAMIC PROGRAMMING ==========");

    List<DoctorAppointment> appointments = new List<DoctorAppointment>()
    {
        new DoctorAppointment(1, 1, 4),
        new DoctorAppointment(2, 3, 5),
        new DoctorAppointment(3, 0, 6),
        new DoctorAppointment(4, 5, 7),
        new DoctorAppointment(5, 3, 9),
        new DoctorAppointment(6, 5, 9),
        new DoctorAppointment(7, 6, 10),
        new DoctorAppointment(8, 8, 11),
        new DoctorAppointment(9, 8, 12),
        new DoctorAppointment(10, 2, 14),
        new DoctorAppointment(11, 12, 16)
    };

    appointments = appointments
        .OrderBy(a => a.End)
        .ToList();

    int n = appointments.Count;

    int[] dp = new int[n + 1];

    // DYNAMIC PROGRAMMING

    for (int i = 1; i <= n; i++)
    {
        int previous = 0;

        for (int j = i - 1; j >= 1; j--)
        {
            if (appointments[j - 1].End <= appointments[i - 1].Start)
            {
                previous = j;
                break;
            }
        }

        int include = 1 + dp[previous];
        int exclude = dp[i - 1];

        dp[i] = Math.Max(include, exclude);
    }

    Console.WriteLine("Maximum appointments using DP: " + dp[n]);

    // GREEDY METHOD

    int greedyCount = 0;
    int lastEnd = -1;

    foreach (DoctorAppointment a in appointments)
    {
        if (a.Start >= lastEnd)
        {
            greedyCount++;
            lastEnd = a.End;
        }
    }

    Console.WriteLine("Appointments using Greedy: " + greedyCount);
}





}
