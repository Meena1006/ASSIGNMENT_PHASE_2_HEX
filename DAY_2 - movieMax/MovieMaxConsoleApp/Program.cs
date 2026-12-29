using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace MovieMaxConsoleApp;

public static class Program
{
    private static IMongoCollection<MovieShow> _shows = null!;
    private static readonly FilterDefinitionBuilder<MovieShow> F =
        Builders<MovieShow>.Filter;
    private static readonly UpdateDefinitionBuilder<MovieShow> U =
        Builders<MovieShow>.Update;

    public static void Main()
    {
        try
        {
            var settings = MongoClientSettings.FromConnectionString(
                "mongodb://localhost:27017");
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);

            var client = new MongoClient(settings);
            var database = client.GetDatabase("hex_moviemax_db");
            database.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
            _shows = database.GetCollection<MovieShow>("showtimes");

            // Also enforce uniqueness at the database level.
            _shows.Indexes.CreateOne(new CreateIndexModel<MovieShow>(
                Builders<MovieShow>.IndexKeys.Ascending(s => s.ShowId),
                new CreateIndexOptions { Unique = true }));

            Console.WriteLine("MongoDB connected successfully.");

            while (true)
            {
                PrintMenu();

                try
                {
                    switch (ReadInt("Enter your choice: "))
                    {
                        case 1: AddShow(); break;
                        case 2: DisplayAll(); break;
                        case 3: SearchById(); break;
                        case 4: SearchByGenre(); break;
                        case 5: SearchByLanguage(); break;
                        case 6: SearchByPriceRange(); break;
                        case 7: DisplayAvailable(); break;
                        case 8: UpdatePrice(); break;
                        case 9: BookTickets(); break;
                        case 10: CancelTickets(); break;
                        case 11: DeleteShow(); break;
                        case 12: SortByPrice(); break;
                        case 13: DisplayGenres(); break;
                        case 0:
                            Console.WriteLine("Thank you for using MovieMax.");
                            return;
                        default:
                            Console.WriteLine("Invalid menu choice.");
                            break;
                    }
                }
                catch (MongoWriteException ex)
                    when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
                {
                    Console.WriteLine("Show ID already exists.");
                }
                catch (MongoException ex)
                {
                    Console.WriteLine("Database error: " + ex.Message);
                }

                Console.WriteLine();
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Input closed. Exiting.");
        }
        catch (MongoException ex)
        {
            Console.WriteLine("MongoDB error: " + ex.Message);
        }
        catch (TimeoutException)
        {
            Console.WriteLine("Cannot connect to MongoDB. Start the local MongoDB server.");
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("""
            ===========================================
             MOVIEMAX - CINEMA MANAGEMENT SYSTEM
            ===========================================
             1. Add a new movie show
             2. Display all movie shows
             3. Search show by Show ID
             4. Search movies by genre
             5. Search movies by language
             6. Search movies by ticket price range
             7. Display available movie shows
             8. Update ticket price
             9. Book movie tickets
            10. Cancel booked tickets
            11. Delete a movie show
            12. Sort movies by ticket price
            13. Display unique movie genres
             0. Exit
            ===========================================
            """);
    }

    // 1. INSERT
    private static void AddShow()
    {
        string showId = ReadShowId();

        if (_shows.Find(F.Eq(s => s.ShowId, showId)).FirstOrDefault() != null)
        {
            Console.WriteLine("Show ID already exists.");
            return;
        }

        var show = new MovieShow
        {
            ShowId = showId,
            MovieName = ReadRequired("Enter movie name: "),
            Genre = ReadRequired("Enter genre: "),
            Language = ReadRequired("Enter language: "),
            TicketPrice = ReadPositivePrice("Enter ticket price: "),
            TotalSeats = ReadPositiveInt("Enter total seats: ")
        };

        show.AvailableSeats = ReadInt("Enter available seats: ");

        if (show.AvailableSeats < 0 || show.AvailableSeats > show.TotalSeats)
        {
            Console.WriteLine("Available seats must be between 0 and total seats.");
            return;
        }

        show.ShowTime = ReadRequired("Enter show time: ");
        show.Active = ReadYesNo("Is the show active? (y/n): ");
        show.Theatre = new Theatre
        {
            Name = ReadRequired("Enter theatre name: "),
            ScreenNumber = ReadPositiveInt("Enter screen number: ")
        };

        Console.Write("Enter facilities separated by commas: ");
        show.Facilities = ReadLine()
            .Split(',', StringSplitOptions.TrimEntries |
                        StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        _shows.InsertOne(show);
        Console.WriteLine("Movie show added successfully.");
    }

    // 2. READ ALL
    private static void DisplayAll()
    {
        Display(_shows.Find(F.Empty).ToList());
    }

    // 3. SEARCH BY SHOW ID
    private static void SearchById()
    {
        var show = _shows.Find(F.Eq(s => s.ShowId, ReadShowId()))
                         .FirstOrDefault();

        if (show == null)
        {
            Console.WriteLine("Show not found.");
            return;
        }

        Display(new List<MovieShow> { show });
    }

    // 4. FILTER BY GENRE (exact match, ignoring case)
    private static void SearchByGenre()
    {
        string genre = ReadRequired("Enter genre: ");
        var filter = F.Regex(s => s.Genre,
            new BsonRegularExpression("^" + Regex.Escape(genre) + "$", "i"));
        Display(_shows.Find(filter).ToList());
    }

    // 5. FILTER BY LANGUAGE
    private static void SearchByLanguage()
    {
        string language = ReadRequired("Enter language: ");
        var filter = F.Regex(s => s.Language,
            new BsonRegularExpression("^" + Regex.Escape(language) + "$", "i"));
        Display(_shows.Find(filter).ToList());
    }

    // 6. FILTER BY INCLUSIVE PRICE RANGE
    private static void SearchByPriceRange()
    {
        decimal min = ReadDecimal("Enter minimum price: ");
        decimal max = ReadDecimal("Enter maximum price: ");

        if (min < 0 || max < min)
        {
            Console.WriteLine("Invalid price range.");
            return;
        }

        var filter = F.Gte(s => s.TicketPrice, min) &
                     F.Lte(s => s.TicketPrice, max);

        Display(_shows.Find(filter).ToList());
    }

    // 7. ACTIVE SHOWS WITH SEATS
    private static void DisplayAvailable()
    {
        var filter = F.Eq(s => s.Active, true) &
                     F.Gt(s => s.AvailableSeats, 0);

        Display(_shows.Find(filter).ToList());
    }

    // 8. UPDATE ONLY THE PRICE
    private static void UpdatePrice()
    {
        string id = ReadShowId();
        decimal price = ReadPositivePrice("Enter new ticket price: ");

        var result = _shows.UpdateOne(
            F.Eq(s => s.ShowId, id),
            U.Set(s => s.TicketPrice, price));

        Console.WriteLine(result.MatchedCount == 0
            ? "Show not found."
            : "Ticket price updated successfully.");
    }

    // 9. BOOK TICKETS (atomic conditional update)
    private static void BookTickets()
    {
        string id = ReadShowId();
        int quantity = ReadPositiveInt("Enter number of tickets: ");

        var filter = F.Eq(s => s.ShowId, id) &
                     F.Eq(s => s.Active, true) &
                     F.Gte(s => s.AvailableSeats, quantity);

        var update = U.Inc(s => s.AvailableSeats, -quantity);

        // The update happens only if all booking conditions still match.
        var before = _shows.FindOneAndUpdate(filter, update,
            new FindOneAndUpdateOptions<MovieShow>
            {
                ReturnDocument = ReturnDocument.Before
            });

        if (before == null)
        {
            var show = _shows.Find(F.Eq(s => s.ShowId, id)).FirstOrDefault();

            if (show == null)
                Console.WriteLine("Show not found.");
            else if (!show.Active)
                Console.WriteLine("Booking rejected: show is inactive.");
            else
                Console.WriteLine("Booking rejected: insufficient seats.");

            return;
        }

        Console.WriteLine($"Movie: {before.MovieName}");
        Console.WriteLine($"Ticket price: Rs. {before.TicketPrice:0.##}");
        Console.WriteLine($"Available seats before booking: {before.AvailableSeats}");
        Console.WriteLine($"Number of tickets booked: {quantity}");
        Console.WriteLine($"Total booking amount: Rs. {before.TicketPrice * quantity:0.##}");
        Console.WriteLine($"Remaining seats: {before.AvailableSeats - quantity}");
        Console.WriteLine("Booking successful.");
    }

    // 10. CANCEL TICKETS (atomic capacity-checked update)
    private static void CancelTickets()
    {
        string id = ReadShowId();
        int quantity = ReadPositiveInt("Enter cancellation quantity: ");

        // MongoDB expression: availableSeats + quantity <= totalSeats.
        var capacityFilter = new BsonDocumentFilterDefinition<MovieShow>(
            new BsonDocument("$expr",
                new BsonDocument("$lte", new BsonArray
                {
                    new BsonDocument("$add", new BsonArray
                    {
                        "$availableSeats", quantity
                    }),
                    "$totalSeats"
                })));

        var filter = F.Eq(s => s.ShowId, id) & capacityFilter;

        var before = _shows.FindOneAndUpdate(
            filter, U.Inc(s => s.AvailableSeats, quantity),
            new FindOneAndUpdateOptions<MovieShow>
            {
                ReturnDocument = ReturnDocument.Before
            });

        if (before == null)
        {
            var show = _shows.Find(F.Eq(s => s.ShowId, id)).FirstOrDefault();
            Console.WriteLine(show == null
                ? "Show not found."
                : "Cancellation rejected: total seat capacity would be exceeded.");
            return;
        }

        Console.WriteLine($"Seats cancelled: {quantity}");
        Console.WriteLine($"Available seats: {before.AvailableSeats + quantity}");
        Console.WriteLine("Cancellation successful.");
    }

    // 11. DELETE WITH CONFIRMATION
    private static void DeleteShow()
    {
        string id = ReadShowId();
        var filter = F.Eq(s => s.ShowId, id);

        if (_shows.Find(filter).FirstOrDefault() == null)
        {
            Console.WriteLine("Show not found.");
            return;
        }

        if (!ReadYesNo("Confirm deletion? (y/n): "))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        var result = _shows.DeleteOne(filter);
        Console.WriteLine(result.DeletedCount == 1
            ? "Movie show deleted successfully."
            : "Show not found.");
    }

    // 12. SORT
    private static void SortByPrice()
    {
        Console.WriteLine("1. Ascending\n2. Descending");
        int choice = ReadInt("Enter sorting option: ");

        if (choice != 1 && choice != 2)
        {
            Console.WriteLine("Invalid sorting option.");
            return;
        }

        var sort = choice == 1
            ? Builders<MovieShow>.Sort.Ascending(s => s.TicketPrice)
            : Builders<MovieShow>.Sort.Descending(s => s.TicketPrice);

        Display(_shows.Find(F.Empty).Sort(sort).ToList());
    }

    // 13. DISTINCT GENRES
    private static void DisplayGenres()
    {
        var genres = _shows.Distinct(s => s.Genre, F.Empty).ToList();

        if (genres.Count == 0)
        {
            Console.WriteLine("No genres found.");
            return;
        }

        foreach (string genre in genres.OrderBy(g => g))
            Console.WriteLine(genre);
    }

    // Common display helper
    private static void Display(List<MovieShow> shows)
    {
        if (shows.Count == 0)
        {
            Console.WriteLine("No movie shows found.");
            return;
        }

        Console.WriteLine("ID | Movie | Genre | Language | Price (Rs.) | Available/Total | Time | Active | Theatre | Screen | Facilities");
        Console.WriteLine(new string('-', 120));

        foreach (MovieShow show in shows)
        {
            Console.WriteLine(
                $"{show.ShowId} | {show.MovieName} | {show.Genre} | " +
                $"{show.Language} | {show.TicketPrice:0.##} | " +
                $"{show.AvailableSeats}/{show.TotalSeats} | {show.ShowTime} | " +
                $"{show.Active} | {show.Theatre?.Name} | {show.Theatre?.ScreenNumber} | " +
                $"{string.Join(", ", show.Facilities ?? new List<string>())}");
        }
    }

    // Input validation helpers
    private static string ReadLine() =>
        Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input;

            Console.WriteLine("Input cannot be empty.");
        }
    }

    private static string ReadShowId() =>
        ReadRequired("Enter Show ID: ").ToUpperInvariant();

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(ReadLine(), out int value))
                return value;

            Console.WriteLine("Enter a valid integer.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value > 0)
                return value;

            Console.WriteLine("Value must be greater than zero.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(ReadLine(), out decimal value))
                return value;

            Console.WriteLine("Enter a valid number.");
        }
    }

    private static decimal ReadPositivePrice(string prompt)
    {
        while (true)
        {
            decimal value = ReadDecimal(prompt);
            if (value > 0)
                return value;

            Console.WriteLine("Ticket price must be greater than zero.");
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine().ToLowerInvariant();
            if (input is "y" or "yes" or "true") return true;
            if (input is "n" or "no" or "false") return false;

            Console.WriteLine("Enter y or n.");
        }
    }
}
