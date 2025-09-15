using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEEEMDB
{
    public class MovieService
    {
        private List<Movie> movies = new List<Movie>();
        private int nextId = 1;

        public Movie AddMovie(string title, string description, List<string> tags)
        {
            var movie = new Movie { Id = nextId++, Title = title, Description = description, Tags = tags };
            movies.Add(movie);
            return movie;
        }

        public List<Movie> Search(string query)
        {
            return movies.Where(m => m.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                     m.Tags.Any(t => t.Contains(query, StringComparison.OrdinalIgnoreCase)))
                         .ToList();
        }

        public Movie GetMovie(int id) => movies.FirstOrDefault(m => m.Id == id);
    }

}
