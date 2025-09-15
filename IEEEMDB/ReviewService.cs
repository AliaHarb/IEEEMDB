using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEEEMDB
{
    public class ReviewService
    {
        private List<Review> reviews = new List<Review>();
        private int nextId = 1;

        public Review AddReview(int userId, int movieId, int rating, string comment)
        {
            var review = new Review { Id = nextId++, UserId = userId, MovieId = movieId, Rating = rating, Comment = comment };
            reviews.Add(review);
            return review;
        }

        public List<Review> GetMovieReviews(int movieId) => reviews.Where(r => r.MovieId == movieId).ToList();
    }

}
