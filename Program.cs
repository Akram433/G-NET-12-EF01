using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {



            using (var context = new AppDbContext())
            {
                var author1 = new Author { FName = "John", LName = "Doe" };
                var author2 = new Author { FName = "Jane", LName = "Smith" };
                var category1 = new Category { Name = "Fiction" };
                var category2 = new Category { Name = "Non-Fiction" };
                var book1 = new Book { Title = "Book One", Author = author1, Category = category1 };
                var book2 = new Book { Title = "Book Two", Author = author2, Category = category2 };
                context.Authors.AddRange(author1, author2);
                context.Categories.AddRange(category1, category2);
                context.Books.AddRange(book1, book2);
                context.SaveChanges();
            }



            using (var context = new AppDbContext())
            {
                var books = context.Books.Include(b => b.Author).Include(b => b.Category).ToList();
                foreach (var book in books)
                {
                    Console.WriteLine($"Title: {book.Title}, Author: {book.Author.FName} {book.Author.LName}, Category: {book.Category.Name}");
                }
            }



        }
    }
}
