namespace VideoGames
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Create a list of VideoGame objects
            List<VideoGame> games = new List<VideoGame>();
            games.Add(new VideoGame { Name = "Super Mario Bros.", Genre = "Platform", Rating = 4.5 });
            games.Add(new VideoGame { Name = "The Legend of Zelda: Breath of the Wild", Genre = "Adventure", Rating = 4.9 });
            games.Add(new VideoGame { Name = "Cyberpunk 2077", Genre = "RPG", Rating = 3.5 });
            games.Add(new VideoGame { Name = "Halo Infinite", Genre = "Shooter", Rating = 4.2 });
            games.Add(new VideoGame { Name = "Among Us", Genre = "Social Deduction", Rating = 3.8 });
            games.Add(new VideoGame { Name = "God of War", Genre = "Action-Adventure", Rating = 4.8 });
            games.Add(new VideoGame { Name = "Minecraft", Genre = "Sandbox", Rating = 4.7 });

            // Use a LINQ query with a WHERE clause to filter games rated 4 or higher
            var topRatedGames = (from game in games
                                 where game.Rating >= 4
                                 select game).ToList();

            // Use the orderby clause to sort the topRatedGames list by name
            var sortedGames = (from game in topRatedGames
                               orderby game.Name
                               select game).ToList();

            // Use a foreach loop to print the names of the sorted, top-rated games and it's rating 
            Console.WriteLine("\nTop-Rated Games (Rating >= 4) in Alphabetical Order: \n");
            foreach (var game in sortedGames)
            {
                Console.WriteLine($"{game.Name} - Rating: {game.Rating}");
            }
        }
    }
}