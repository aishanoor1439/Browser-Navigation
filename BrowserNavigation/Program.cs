using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrowserNavigation
{
    internal class Program
    {
        class Stack
        {
            static int max = 100;
            string[] pages = new string[max];
            int top;

            public Stack()
            {
                top = -1;
            }

            public bool isEmpty()
            {
                return (top < 0);
            }

            public bool isFull()
            {
                return (top >= max);
            }

            public bool Push(string page)
            {
                if (isFull())
                {
                    Console.WriteLine("Stack overflow! Cannot visit new page.");
                    return false;
                }
                else
                {
                    pages[++top] = page;
                    Console.WriteLine($"Visited: {page}");
                    return true;
                }
            }

            public string Pop()
            {
                if (isEmpty())
                {
                    Console.WriteLine("No pages to go back!");
                    return null;
                }
                else
                {
                    string pageRemoved = pages[top--];
                    Console.WriteLine($"Back button pressed - removed: {pageRemoved}");
                    return pageRemoved;
                }
            }

            public void PrintStack()
            {
                if (isEmpty())
                {
                    Console.WriteLine("No pages currently opened.");
                    return;
                }
                else
                {
                    Console.WriteLine("Currently visited pages in Browser:");
                    for(int i = top; i >= 0; i--)
                    {
                        Console.WriteLine(pages[i]);
                    }
                }
                Console.WriteLine($"Total pages visited till now: {top + 1}\n");
            }
        }
        static void Main(string[] args)
        {
            Stack browser = new Stack();

            Console.WriteLine("Visiting 4 web pages:");
            browser.Push("Home Page");
            browser.Push("About Us");
            browser.Push("Services");
            browser.Push("Contact Us");
            browser.PrintStack();

            Console.WriteLine("Pressing back button 2 times:");
            browser.Pop();
            browser.Pop();
            browser.PrintStack();

            Console.WriteLine("Visiting a new page again:");
            browser.Push("Blog page");
            browser.PrintStack();

        }
    }
}
