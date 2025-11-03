using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace adv2
{
    internal class Program
    {
        //static void optimizbuble(int[] arr)
        //{
        //    int x = arr.Length;
        //    bool swaped;
        //    for (int i = 0; i < x - 1; i++)
        //    {
        //        swaped = false;
        //        for (int j = 0; j < x - i - 1; j++)
        //        {
        //            if (arr[j] > arr[j + 1])
        //            {
        //                int temp = arr[j];
        //                arr[j] = arr[j + 1];
        //                arr[j + 1] = temp;
        //                swaped = true;
        //                ;
        //            }
        //        }
        //    }

        //} Q1

        //static void ReverseQueue(Queue<int> queue)
        //{
        //    Stack<int> stack = new Stack<int>();
        //    while (queue.Count > 0)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }
        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());

        //    }
        //} //Q5
        //static bool isbalanced(string str)
        //{
        //    Stack<char> stack = new Stack<char>();

        //    foreach (char ch in str)
        //    {
        //        if (ch == '(' || ch == '[' || ch == '{')
        //        {
        //            stack.Push(ch);
        //        }
        //        else if (ch == ')' || ch == ']' || ch == '}')
        //        {
        //            if (stack.Count == 0)
        //                return false;

        //            char top = stack.Pop();

        //            if ((ch == ')' && top != '(') ||
        //                (ch == ']' && top != '[') ||
        //                (ch == '}' && top != '{'))
        //                return false;
        //        }
        //    }

        //    return stack.Count == 0;
        //} //Q6
        //static int[] RemoveDuplicates(int[] arr)
        //{
        //    List<int> uniqe = new List<int>();

        //    foreach (int num in arr)
        //    {
        //        if (!uniqe.Contains(num))
        //        {
        //            uniqe.Add(num);
        //        }
        //    }

        //    return uniqe.ToArray();
        //} Q7
        //static void RemoveOddNumbers(ArrayList list)
        //{
        //    for (int i = list.Count - 1; i >= 0; i--) 
        //    {
        //        int num = (int)list[i];
        //        if (num % 2 != 0) 
        //            list.RemoveAt(i);
        //        }
        //    } Q8
        //static void SearchinStack(Stack<int> stack, int target)
        //{
        //    int count = 0;
        //    bool found = false;
        //    Stack<int> temp = new Stack<int>(stack);
        //    while (temp.Count > 0)
        //    {
        //        count++;
        //        int current = temp.Pop();

        //        if (current == target)
        //        {
        //            found = true;
        //            Console.WriteLine($"found = {count}");
        //            break;
        //        }
        //    }

        //    if (!found)
        //    {
        //        Console.WriteLine(" not found");
        //    }
        //} Q10

        //static List<int> Findsection(int[] arr1, int[] arr2)
        //{
        //    List<int> result = new List<int>();
        //    Dictionary<int, int> freq = new Dictionary<int, int>();
        //    foreach (int num in arr1)
        //    {
        //        if (freq.ContainsKey(num))
        //            freq[num]++;
        //        else
        //            freq[num] = 1;
        //    }

        //    foreach (int num in arr2)
        //    {
        //        if (freq.ContainsKey(num) && freq[num] > 0)
        //        {
        //            result.Add(num);
        //            freq[num]--;
        //        }
        //    }

        //    return result;
        //} Q11
        //static void ReverseFirstKElements(Queue<int> queue, int k)
        //{
        //    if (k > queue.Count || k <= 0)
        //    {
        //        Console.WriteLine("Invalid value of K");
        //        return;
        //    }

        //    Stack<int> stack = new Stack<int>();
        //    for (int i = 0; i < k; i++)
        //    {
        //        stack.Push(queue.Dequeue());
        //    }
        //    while (stack.Count > 0)
        //    {
        //        queue.Enqueue(stack.Pop());
        //    }

        //    int remaining = queue.Count - k;
        //    for (int i = 0; i < remaining; i++)
        //    {
        //        queue.Enqueue(queue.Dequeue());
        //    }
        //}
        //Q13
            static void Main(string[] args)
        {

            //int[] numbers = { 1, 7, 9, 0, 2 };
            //optimizbuble(numbers);
            //Console.WriteLine(string.Join(" ",numbers)); --Q1
            //int n = int.Parse(Console.ReadLine());
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

            //bool isPalind = true;

            //for (int i = 0; i < n / 2; i++)
            //{
            //    if (arr[i] != arr[n - i - 1])
            //    {
            //        isPalind = false;
            //        break;
            //    }
            //}

            //if (isPalind)
            //    Console.WriteLine("yes");
            //else
            //    Console.WriteLine("no"); --Q4

            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //ReverseQueue(queue);
            //foreach(var i in queue)
            //{
            //    Console.WriteLine(i);
            //} //Q5
            //Console.WriteLine("enter string");
            //string x = Console.ReadLine();
            //if (isbalanced(x))
            //{
            //    Console.WriteLine("balanced");

            //}
            //else
            //{
            //    Console.WriteLine("not balanced");
            //} // Q6
            //int[] arr = { 1, 2, 3, 3, 4, 5, 5 };
            //int[] result = RemoveDuplicates(arr);
            //foreach(int x in result)
            //{
            //    Console.WriteLine(x  + " ");
            //} //Q7

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //RemoveOddNumbers(numbers);
            //foreach (int i in numbers)
            //{
            //    Console.WriteLine(i);
            //} Q8
            //Queue queue = new Queue();

            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //Console.WriteLine("Queue elements:");
            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);

            //} //Q9
            //Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);
            //stack.Push(4);
            //Console.WriteLine("enter the target:");
            //string x = Console.ReadLine();
            //int target;
            //if(int.TryParse(x,out target))
            //{
            //    SearchinStack(stack, target);
            //}
            //else
            //{
            //    Console.WriteLine("invalid input");
            //} //Q10

            //int[] arr1 = { 1,2,3,4,4 };
            //int[] arr2 = { 10,4,4};
            //List<int> intersection = Findsection(arr1, arr2);
            //Console.Write("[");
            //Console.WriteLine(string.Join(",", intersection));
            //Console.WriteLine("]"); //Q11
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);
            //int k = 3;
            //ReverseFirstKElements(queue, k);
            //Console.WriteLine(string.Join(" ,", queue));
            //Q13

        }
    }
}
