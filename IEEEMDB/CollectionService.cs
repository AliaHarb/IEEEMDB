using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEEEMDB
{
    public class CollectionService
    {
        private List<Collection> collections = new List<Collection>();
        private int nextId = 1;

        public Collection CreateCollection(int userId, string name)
        {
            var collection = new Collection { Id = nextId++, UserId = userId, Name = name };
            collections.Add(collection);
            return collection;
        }

        public void AddMovieToCollection(int collectionId, int movieId)
        {
            var collection = collections.FirstOrDefault(c => c.Id == collectionId);
            if (collection != null)
                collection.MovieIds.Add(movieId);
        }

        public List<Collection> GetUserCollections(int userId) => collections.Where(c => c.UserId == userId).ToList();
    }

}
