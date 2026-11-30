using Infrastructure.Repositories;


using Domain.Models;


var authorRepo = new AuthorRepository();
var bookRepo = new BookRepository();

// authorRepo.Add(new Author
// {
//     Name = "Ali",
//     Country = "Tajikistan"
// });

// authorRepo.Add(new Author
// {
//     Name = "vali",
//     Country = "Tajikistan"
// });



// foreach (var author in authorRepo.GetAll())
// {
//     Console.WriteLine($"{author.Id}  {author.Name}  {author.Country}");
// }


// var authorById = authorRepo.GetById(1);

// Console.WriteLine($"{authorById?.Id}  {authorById?.Name}  {authorById?.Country}");

// authorRepo.Update(new Author
// {
//     Id = 1,
//     Name = "Ahmad",
//     Country = "Uzbekistan"
// });




// // bookRepo.Add(new Book
// // {
// //     Title = "C# Programming",
// //     AuthorId = 1,
// //     Published = 2024
// // });



// // foreach (var book in bookRepo.GetAll())
// // {
// //     Console.WriteLine($"{book.Id} | {book.Title} | {book.AuthorId} | {book.Published}");
// // }



// // var bookById = bookRepo.GetById(1);

// // Console.WriteLine($"{bookById?.Id} | {bookById?.Title} | {bookById?.AuthorId} | {bookById?.Published}");

// // bookRepo.Update(new Book
// // {
// //     Id = 1,
// //     Title = "Advanced C#",
// //     AuthorId = 1,
// //     Published = 2025
// // });
