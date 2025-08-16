using System;

namespace Assignment_6._2._1
{
    public class Stack
    {
        private int[] stackArray;
        private int top;   // index of the top element
        private int Size;  // capacity of the array

        // constructor to create the stack 
        public Stack(int size)
        {
            Size = size;
            stackArray = new int[Size];
            top = -1; // this sets the stack to empty
        }

        // Push method 
        public void Push(int value)
        {
            if (top == Size - 1) // if top reaches last index
            {
                Console.WriteLine("Overflow!");
            }
            else
            {
                top++;
                stackArray[top] = value;
            }
        }

        // Pop method 
        public int Pop()
        {
            if (top == -1) // empty stack
            {
                Console.WriteLine("Underflow!");
                return -1;
            }
            else
            {
                int value = stackArray[top]; // get top element
                top--;                       // move pointer down
                return value;                // return popped element
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Stack myStack = new Stack(3);

            myStack.Push(10);
            myStack.Push(20);
            myStack.Push(30);
            myStack.Push(40);  // overflow case

            Console.WriteLine(myStack.Pop()); // 30
            Console.WriteLine(myStack.Pop()); // 20
            Console.WriteLine(myStack.Pop()); // 10
            Console.WriteLine(myStack.Pop()); // underflow case
        }
    }
}
