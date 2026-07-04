using BookStore.Data;
using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Queries;

public static class BookStoreQueries
{
    public static void ListAllBooks(BookStoreContext context)
    {
        var books = context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Author)
            .ToList();

        Console.WriteLine("\n--- All Books ---");
        foreach (var b in books)
            Console.WriteLine($"  {b.Title} | {b.Author.Name} | {b.Category.Name} | ${b.Price}");
    }

    public static void Top5BestSellingBooks(BookStoreContext context)
    {
        var top = context.Books
            .AsNoTracking()
            .Select(b => new
            {
                b.Title,
                SaleCount = b.Purchases.Count
            })
            .OrderByDescending(x => x.SaleCount)
            .Take(5)
            .ToList();

        Console.WriteLine("\n--- Top 5 Best-Selling Books ---");
        foreach (var b in top)
            Console.WriteLine($"  {b.Title} | Sales: {b.SaleCount}");
    }

    public static void CustomersWithPurchaseCount(BookStoreContext context)
    {
        var customers = context.Customers
            .AsNoTracking()
            .Select(c => new
            {
                c.Name,
                PurchaseCount = c.Purchases.Count
            })
            .ToList();

        Console.WriteLine("\n--- Customers and Purchase Count ---");
        foreach (var c in customers)
            Console.WriteLine($"  {c.Name} | Purchases: {c.PurchaseCount}");
    }

    public static void CategoriesWithMoreThan5Books(BookStoreContext context)
    {
        var categories = context.Categories
            .AsNoTracking()
            .Where(c => c.Books.Count > 5)
            .Select(c => new { c.Name, BookCount = c.Books.Count })
            .ToList();

        Console.WriteLine("\n--- Categories With More Than 5 Books ---");
        if (!categories.Any())
            Console.WriteLine("  None found.");
        foreach (var c in categories)
            Console.WriteLine($"  {c.Name} | Books: {c.BookCount}");
    }

    public static void BooksAboveAveragePrice(BookStoreContext context)
    {
        var avg = context.Books.AsNoTracking().Average(b => b.Price);

        var books = context.Books
            .AsNoTracking()
            .Where(b => b.Price > avg)
            .Select(b => new { b.Title, b.Price })
            .ToList();

        Console.WriteLine($"\n--- Books Above Average Price (${avg:F2}) ---");
        foreach (var b in books)
            Console.WriteLine($"  {b.Title} | ${b.Price}");
    }

    public static void CustomersWithNoPurchases(BookStoreContext context)
    {
        var customers = context.Customers
            .AsNoTracking()
            .Where(c => !c.Purchases.Any())
            .Select(c => c.Name)
            .ToList();

        Console.WriteLine("\n--- Customers With No Purchases ---");
        if (!customers.Any())
            Console.WriteLine("  None found.");
        foreach (var c in customers)
            Console.WriteLine($"  {c}");
    }

    public static void TotalRevenueByMonth(BookStoreContext context)
    {
        var revenue = context.Purchases
            .AsNoTracking()
            .GroupBy(p => new { p.Date.Year, p.Date.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Total = g.Sum(p => p.PriceAtPurchase)
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToList();

        Console.WriteLine("\n--- Total Revenue by Month ---");
        foreach (var r in revenue)
            Console.WriteLine($"  {r.Year}-{r.Month:D2} | ${r.Total:F2}");
    }

    public static void SearchBooksByKeyword(BookStoreContext context, string keyword)
    {
        var books = context.Books
            .AsNoTracking()
            .Where(b => EF.Functions.Like(b.Title, $"%{keyword}%"))
            .Select(b => new { b.Title, b.Price })
            .ToList();

        Console.WriteLine($"\n--- Books Matching '{keyword}' ---");
        if (!books.Any())
            Console.WriteLine("  None found.");
        foreach (var b in books)
            Console.WriteLine($"  {b.Title} | ${b.Price}");
    }

    public static void GetBooksPaged(BookStoreContext context, int pageNumber, int pageSize)
    {
        var books = context.Books
            .AsNoTracking()
            .OrderBy(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new { b.Id, b.Title, b.Price })
            .ToList();

        Console.WriteLine($"\n--- Books Page {pageNumber} (size {pageSize}) ---");
        foreach (var b in books)
            Console.WriteLine($"  [{b.Id}] {b.Title} | ${b.Price}");
    }

    public static void AddUpdateDeleteBook(BookStoreContext context)
    {
        var newBook = new Book
        {
            Title = "Domain-Driven Design",
            Price = 44.99m,
            CategoryId = context.Categories.First(c => c.Name == "Technology").Id,
            AuthorId = context.Authors.First().Id
        };

        context.Books.Add(newBook);
        context.SaveChanges();
        Console.WriteLine($"\n--- Added book: {newBook.Title} with ID {newBook.Id}");

        newBook.Price = 49.99m;
        context.SaveChanges();
        Console.WriteLine($"--- Updated price to ${newBook.Price}");

        context.Books.Remove(newBook);
        context.SaveChanges();
        Console.WriteLine($"--- Deleted book: {newBook.Title}");
    }
}
