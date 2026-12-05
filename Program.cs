using System;
using System.Collections.Generic;

class Program
{
    static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    static void Main()
    {
        int a = 10;
        int b = 20;

        Swap(ref a, ref b);

        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        string first = "hello";
        string second = "world";

        Swap(ref first, ref second);

        Console.WriteLine(first);
        Console.WriteLine(second);

        PriorityQueue<int> priorityQueue = new PriorityQueue<int>();

        priorityQueue.Enqueue(10, 2);
        priorityQueue.Enqueue(20, 1);
        priorityQueue.Enqueue(30, 3);

        Console.WriteLine("priority queue:");
        while (!priorityQueue.IsEmpty)
        {
            Console.WriteLine(priorityQueue.Dequeue());
        }

        CircularQueue<string> circularQueue = new CircularQueue<string>(3);

        circularQueue.Enqueue("one");
        circularQueue.Enqueue("two");
        circularQueue.Enqueue("three");

        Console.WriteLine("circular queue:");
        Console.WriteLine(circularQueue.Dequeue());
        circularQueue.Enqueue("four");

        while (!circularQueue.IsEmpty)
        {
            Console.WriteLine(circularQueue.Dequeue());
        }

        LinkedList<int> list = new LinkedList<int>();

        list.Add(10);
        list.Add(20);
        list.Add(30);

        Console.WriteLine("linked list:");
        list.Show();

        list.Remove(20);
        list.Show();

        Console.WriteLine("contains 30: " + list.Contains(30));
    }
}

class PriorityQueue<T>
{
    private List<(T value, int priority)> items = new List<(T, int)>();

    public int Count
    {
        get { return items.Count; }
    }

    public bool IsEmpty
    {
        get { return items.Count == 0; }
    }

    public void Enqueue(T value, int priority)
    {
        items.Add((value, priority));
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("queue is empty");

        int index = 0;

        for (int i = 1; i < items.Count; i++)
        {
            if (items[i].priority < items[index].priority)
                index = i;
        }

        T value = items[index].value;
        items.RemoveAt(index);

        return value;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("queue is empty");

        int index = 0;

        for (int i = 1; i < items.Count; i++)
        {
            if (items[i].priority < items[index].priority)
                index = i;
        }

        return items[index].value;
    }
}

class CircularQueue<T>
{
    private T[] items;
    private int front;
    private int rear;
    private int count;

    public CircularQueue(int size)
    {
        items = new T[size];
        front = 0;
        rear = 0;
        count = 0;
    }

    public int Count
    {
        get { return count; }
    }

    public bool IsEmpty
    {
        get { return count == 0; }
    }

    public bool IsFull
    {
        get { return count == items.Length; }
    }

    public void Enqueue(T value)
    {
        if (IsFull)
            throw new InvalidOperationException("queue is full");

        items[rear] = value;
        rear = (rear + 1) % items.Length;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("queue is empty");

        T value = items[front];
        front = (front + 1) % items.Length;
        count--;

        return value;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("queue is empty");

        return items[front];
    }
}

class LinkedList<T>
{
    private class Node
    {
        public T Value;
        public Node Next;

        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }

    private Node head;

    public int Count { get; private set; }

    public bool IsEmpty
    {
        get { return head == null; }
    }

    public void Add(T value)
    {
        Node newNode = new Node(value);

        if (head == null)
        {
            head = newNode;
        }
        else
        {
            Node current = head;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
        }

        Count++;
    }

    public void Remove(T value)
    {
        if (head == null)
            return;

        if (EqualityComparer<T>.Default.Equals(head.Value, value))
        {
            head = head.Next;
            Count--;
            return;
        }

        Node current = head;

        while (current.Next != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Next.Value, value))
            {
                current.Next = current.Next.Next;
                Count--;
                return;
            }

            current = current.Next;
        }
    }

    public bool Contains(T value)
    {
        Node current = head;

        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
                return true;

            current = current.Next;
        }

        return false;
    }

    public void Show()
    {
        Node current = head;

        while (current != null)
        {
            Console.Write(current.Value + " ");
            current = current.Next;
        }

        Console.WriteLine();
    }
}