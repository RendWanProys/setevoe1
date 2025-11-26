using Faker;
using Lab1;
using Lab1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

//using (RaulLabs1 db = new RaulLabs1())


//1

using (var db = new RaulLabs1())
{
    var books = db.Books.OrderBy(b => b.Code_book).ToList();

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Code_book} - {book.Title_book}");
    }
}


//6

using (var db = new RaulLabs1())
{
    var booksAuthors = db.Books
        .Join(db.Authors,
            b => b.Code_author,
            a => a.Code_author,
            (b, a) => new
            {
                Title = b.Title_book,
                Pages = b.Pages,
                Author = a.Name_author
            })
        .ToList();

    foreach (var item in booksAuthors)
    {
        Console.WriteLine($"{item.Title} - {item.Author} - {item.Pages} стр.");
    }
}


//11

using (var db = new RaulLabs1())
{
    var authors = db.Authors
        .Where(a => EF.Functions.Like(a.Name_author, "Габитов"))
        .ToList();

    foreach (var author in authors)
    {
        Console.WriteLine(author.Name_author);
    }
}


//16

using (var db = new RaulLabs1())
{
    var books = db.Books
        .Where(b => b.Pages >= 200 && b.Pages <= 300)
        .Select(b => new { b.Title_book, b.Pages })
        .ToList();

    foreach (var book in books)
    {
        Console.WriteLine($"{book.Title_book} - {book.Pages} стр.");
    }
}


//21

using (var db = new RaulLabs1())
{
    var authors = db.Authors
        .Where(a => EF.Functions.Like(a.Name_author, "К%"))
        .ToList();

    foreach (var author in authors)
    {
        Console.WriteLine(author.Name_author);
    }
}


//26

using (var db = new RaulLabs1())
{
    var publishers = db.Publishing_house
    .Where(ph => ph.City == "Новосибирск")
    .Join(db.Books,
        ph => ph.Code_publish,
        b => b.Code_publish,
        (ph, b) => new { ph, b })
    .Where(x => EF.Functions.Like(x.b.Title_book, "Труды"))
    .Select(x => x.ph.Publish)
    .Distinct()
    .ToList();
}

//31

using (var db = new RaulLabs1())
{
    var deliveries = db.Purchases
    .Join(db.Books,
            p => p.Code_book,
            b => b.Code_book,
            (p, b) => new { Purchase = p, Book = b })
    .GroupBy(x => new { x.Book.Code_book, x.Book.Title_book })
    .Select(g => new
    {
        Title_book = g.Key.Title_book,
        TotalCost = g.Sum(x => x.Purchase.Amount * x.Purchase.Cost)
    })
    .ToList();
}


//36

using (var db = new RaulLabs1())
{
    var result = db.Books
        .Join(db.Authors,
              b => b.Code_author,
              a => a.Code_author,
              (b, a) => new { Book = b, Author = a })
        .Join(db.Purchases,
              x => x.Book.Code_book,
              p => p.Code_book,
              (x, p) => new { x.Author, Purchase = p })
        .Where(x => x.Author.Name_author.Contains("Акунин"))
        .Select(x => new { x.Purchase.Cost, x.Purchase.Amount })
        .ToList(); 

    if (result.Any()) 
    {
        var averageCost = result.Average(x => x.Cost);
        var averageAmount = result.Average(x => x.Amount);

        Console.WriteLine($"Средняя стоимость: {averageCost:F2}");
        Console.WriteLine($"Среднее количество: {averageAmount:F2}");
    }
}


//41

using (var db = new RaulLabs1())
{
    var result = db.Deliveries
        .Join(db.Purchases,
              d => d.Code_delivery,
              p => p.Code_delivery,
              (d, p) => new { Delivery = d, Purchase = p })
        .Where(x => x.Delivery.Name_company == "ОАО Луч")
        .Select(x => new { Sum_cost = x.Purchase.Cost * x.Purchase.Amount })
        .Sum(x => x.Sum_cost);
    Console.WriteLine($"Общая сумма поставок: {result} руб.");
}


//46

using (var db = new RaulLabs1())
{
    var authors = db.Authors
        .Join(db.Books, a => a.Code_author, b => b.Code_author, (a, b) => new { a, b })
        .Join(db.Publishing_house, x => x.b.Code_publish, ph => ph.Code_publish, (x, ph) => new { x.a, ph })
        .Where(x => new[] { "Мир", "Питер Софт", "Наука" }.Contains(x.ph.Publish))
        .Select(x => x.a.Name_author)
        .Distinct()
        .ToList();

    foreach (var author in authors)
    {
        Console.WriteLine(author);
    }
}


//51

using (var db = new RaulLabs1())
{
    var avgPages = db.Books.Average(b => b.Pages);
    var books = db.Books
        .Where(b => b.Pages > avgPages)
        .Select(b => b.Title_book)
        .ToList();

    foreach (var book in books)
    {
        Console.WriteLine($"{book} (среднее: {avgPages:F0} стр.)");
    }
}


//56

using (var db = new RaulLabs1())
{
    var books = db.Books
        .Join(db.Purchases,
              b => b.Code_book,
              p => p.Code_book,
              (b, p) => new { Book = b, Purchase = p })
        .Join(db.Deliveries,
              x => x.Purchase.Code_delivery,
              d => d.Code_delivery,
              (x, d) => new { x.Book, Delivery = d })
        .Where(x => x.Delivery.Name_company == "ЗАО Квантор")
        .Select(x => x.Book.Title_book)
        .Distinct()
        .ToList();

    foreach (var book in books)
    {
        Console.WriteLine(book);
    }
}


//61

//using (var db = new RaulLabs1())
//{
//    var maxCode = db.Books.Any() ? db.Books.Max(b => b.Code_book) : 0;
//    var newBook = new Books
//    {
//        Code_book = maxCode + 1,
//        Title_book = "Наука. Техника. Инноваци", 
//        Code_author =  
//        Pages =  
//        Code_publish = 
//    };

//    db.Books.Add(newBook);
//    db.SaveChanges();
//}