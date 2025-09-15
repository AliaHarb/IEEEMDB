namespace IEEEMDB
{
    public class Program
    {
        static void Main()
        {
            var userService = new UserService();
            var movieService = new MovieService();
            var reviewService = new ReviewService();
            var collectionService = new CollectionService();

           
            var user = userService.CreateUser("Alia", "alia@example.com");
            var user2 = userService.CreateUser("Shahd", "Shahd@example.com");


            var movie1 = movieService.AddMovie("ASEL ASWAD", "COMADY", new List<string> { "LIGHT", "COMEADY" });
            var movie2 = movieService.AddMovie("Interstellar", "Space exploration adventure", new List<string> { "Sci-Fi", "Drama" });

           
            reviewService.AddReview(user.Id, movie1.Id, 5, "Amazing movie!");

          
            var collection = collectionService.CreateCollection(user.Id, "Favorite Sci-Fi");
            collectionService.AddMovieToCollection(collection.Id, movie1.Id);
            collectionService.AddMovieToCollection(collection.Id, movie2.Id);

           
            Console.WriteLine($"User: {user.Name}");
            Console.WriteLine("Movies in collection:");
            foreach (var movieId in collection.MovieIds)
            {
                var m = movieService.GetMovie(movieId);
                Console.WriteLine($"- {m.Title}");
            }

            Console.WriteLine("Reviews for Inception:");
            var reviews = reviewService.GetMovieReviews(movie1.Id);
            foreach (var r in reviews)
                Console.WriteLine($"- {userService.GetUser(r.UserId).Name}: {r.Comment} ({r.Rating}⭐)");
        }
    }
}
