using System;
using System.Collections.Generic;

namespace bookStore
{
    class myStore
    {
        static void Main(string[] args)
        {
            // Added exception handling to prevent duplicate book IDs, this is my choice and not part of the assignment.
            HashSet<int> usedBookIds = new HashSet<int>();

            //Book 1
            Book book1 = new Book();
            book1.SetTrans();
            book1.SetId(1);
            book1.SetTitle("The Hobbit");
            book1.SetAuthor("J.R.R Tolkien");
            usedBookIds.Add(1); //Different from assignment for exception handling

            //Book 2
            Book book2 = new Book();
            book2.SetTrans();
            Console.WriteLine("Enter book ID:");
            book2.SetId(GetUniqueBookId(usedBookIds)); //Different from assignment for exception handling
            Console.WriteLine("Enter book Title:");
            book2.SetTitle(Console.ReadLine());
            Console.WriteLine("Enter book Author:");
            book2.SetAuthor(Console.ReadLine());

            //Book 3
            Book book3 = new Book(3, "1984", "George Orwell");
            book3.SetTrans();
            usedBookIds.Add(3); //Different from assignment for exception handling

            //Book 4
            Console.WriteLine("Enter book ID:");
            int tempId = GetUniqueBookId(usedBookIds); //Different from assignment for exception handling
            Console.WriteLine("Enter book Title:");
            string tempTitle = Console.ReadLine();
            Console.WriteLine("Enter book Author:");
            string tempAuthor = Console.ReadLine();
            Book book4 = new Book(tempId, tempTitle, tempAuthor);
            book4.SetTrans();

            Console.WriteLine($"-_-_-_-_-Total number of transactions: {book1.GetTrans()}-_-_-_-_-");

            displayBooks(book1);
            Console.WriteLine();
            displayBooks(book2);
            Console.WriteLine();
            displayBooks(book3);
            Console.WriteLine();
            displayBooks(book4);
            Console.WriteLine();
        }

        static void displayBooks(Book b)
        {
            Console.WriteLine("-_-_-_-_-_-_-_-_-_-Book Information-_-_-_-_-_-_-_-_-_-");
            Console.WriteLine($"ID: {b.GetId()}");
            Console.WriteLine($"Title: {b.GetTitle()}");
            Console.WriteLine($"Author: {b.GetAuthor()}");
        }

        //Different from assignment for exception handling
        static int GetUniqueBookId(HashSet<int> usedIds) 
        {
            while (true)
            {
                try
                {
                    int id = int.Parse(Console.ReadLine());

                    if (usedIds.Contains(id))
                    {
                        throw new Exception("This book ID already exists. Please try again.");
                    }

                    usedIds.Add(id);
                    return id;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid input. Please enter a numeric book ID:");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

    }
    class Book
    {
        private int _id;
        private string _title;
        private string _author;
        public Book()
        { _id = 0; _title = ""; _author = ""; }
        public Book(int i, string title, string author)
        { _id = i; _title = title; _author = author; }
        public void SetId(int id)
        { _id = id; }
        public int GetId()
        { return _id; }
        public void SetTitle(string title)
        { _title = title; }
        public string GetTitle()
        { return _title; }
        public void SetAuthor(string author)
        { _author = author; }
        public string GetAuthor()
        { return _author; }

        private static int _transactions = 0;
        public void SetTrans() {  _transactions++; }
        public int GetTrans() { return _transactions; }
    }
}