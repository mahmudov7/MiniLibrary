
using Domain.Models;
using Domain.Interfaces;
using Infrastructure.Repositories;

IAuthorRepository authorRepository = new AuthorRepository();
IBookRepository bookRepository = new BookRepository();

while (true)
{
    Console.WriteLine("\n===== MINI LIBRARY =====");

    Console.WriteLine("1. Show all authors");
    Console.WriteLine("2. Get author by ID");
    Console.WriteLine("3. Add author");
    Console.WriteLine("4. Update author");
    Console.WriteLine("5. Delete author");

    Console.WriteLine("6. Show all books");
    Console.WriteLine("7. Get book by ID");
    Console.WriteLine("8. Add book");
    Console.WriteLine("9. Update book");
    Console.WriteLine("10. Delete book");

    Console.WriteLine("0. Exit");

    Console.Write("Choose: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            var authors = await authorRepository.GetAll();

            foreach (var author in authors)
            {
                Console.WriteLine($"ID: {author.Id}");
                Console.WriteLine($"Name: {author.Name}");
                Console.WriteLine($"Country: {author.Country}");
                Console.WriteLine("----------------------");
            }
            break;

        case 2:
            Console.Write("Enter author ID: ");
            int authorId = Convert.ToInt32(Console.ReadLine());

            var authorById = await authorRepository.GetById(authorId);

            if (authorById != null)
            {
                Console.WriteLine($"ID: {authorById.Id}");
                Console.WriteLine($"Name: {authorById.Name}");
                Console.WriteLine($"Country: {authorById.Country}");
            }
            else
            {
                Console.WriteLine("Author not found!");
            }
            break;

        case 3:
            Author newAuthor = new Author();

            Console.Write("Enter author name: ");
            newAuthor.Name = Console.ReadLine()!;

            Console.Write("Enter country: ");
            newAuthor.Country = Console.ReadLine()!;

            await authorRepository.Add(newAuthor);

            Console.WriteLine("Author added successfully!");
            break;

        case 4:
            Author updateAuthor = new Author();

            Console.Write("Enter author ID: ");
            updateAuthor.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter new name: ");
            updateAuthor.Name = Console.ReadLine()!;

            Console.Write("Enter new country: ");
            updateAuthor.Country = Console.ReadLine()!;

            await authorRepository.Update(updateAuthor);

            Console.WriteLine("Author updated successfully!");
            break;

        case 5:
            Console.Write("Enter author ID: ");
            int deleteAuthorId = Convert.ToInt32(Console.ReadLine());

            await authorRepository.Delete(deleteAuthorId);

            Console.WriteLine("Author deleted successfully!");
            break;

        case 6:
            var books = await bookRepository.GetAll();

            foreach (var book in books)
            {
                Console.WriteLine($"ID: {book.Id}");
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author ID: {book.AuthorId}");
                Console.WriteLine($"Published: {book.Published}");
                Console.WriteLine("----------------------");
            }
            break;

        case 7:
            Console.Write("Enter book ID: ");
            int bookId = Convert.ToInt32(Console.ReadLine());

            var bookById = await bookRepository.GetById(bookId);

            if (bookById != null)
            {
                Console.WriteLine($"ID: {bookById.Id}");
                Console.WriteLine($"Title: {bookById.Title}");
                Console.WriteLine($"Author ID: {bookById.AuthorId}");
                Console.WriteLine($"Published: {bookById.Published}");
            }
            else
            {
                Console.WriteLine("Book not found!");
            }
            break;

        case 8:
            Book newBook = new Book();

            Console.Write("Enter book title: ");
            newBook.Title = Console.ReadLine()!;

            Console.Write("Enter author ID: ");
            newBook.AuthorId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter publication year: ");
            newBook.Published = Convert.ToInt32(Console.ReadLine());

            await bookRepository.Add(newBook);

            Console.WriteLine("Book added successfully!");
            break;

        case 9:
            Book updateBook = new Book();

            Console.Write("Enter book ID: ");
            updateBook.Id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter new title: ");
            updateBook.Title = Console.ReadLine()!;

            Console.Write("Enter author ID: ");
            updateBook.AuthorId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter publication year: ");
            updateBook.Published = Convert.ToInt32(Console.ReadLine());

            await bookRepository.Update(updateBook);

            Console.WriteLine("Book updated successfully!");
            break;

        case 10:
            Console.Write("Enter book ID: ");
            int deleteBookId = Convert.ToInt32(Console.ReadLine());

            await bookRepository.Delete(deleteBookId);

            Console.WriteLine("Book deleted successfully!");
            break;

        case 0:
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}
