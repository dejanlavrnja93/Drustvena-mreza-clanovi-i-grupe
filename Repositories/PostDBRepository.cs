using DrustvenaMreza.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.Sqlite;

namespace DrustvenaMreza.Repositories
{
    public class PostDBRepository
    {
        private readonly string connectionString;

        public PostDBRepository(IConfiguration configuration)
        {
            connectionString = configuration["ConnectionString:SQLiteConnection"];
        }

        public List<Objava> GetAllPosts()
        {
            List<Objava> posts = new List<Objava>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT
                    Posts.Id,
                    Posts.Content,
                    Posts.Date,
                    Posts.UserId,
                    Users.Id,
                    Users.Name,
                    Users.Surname,
                    Users.Birthday
                 FROM Posts
                 INNER JOIN Users ON Posts.UserId = Users.Id";



                using SqliteCommand command = new SqliteCommand(query, connection);

                

                using SqliteDataReader reader = command.ExecuteReader();
                {
                    while (reader.Read())
                    {
                        Objava post = new Objava
                        {
                            Id = reader.GetInt32(0),
                            Content = reader.GetString(1),
                            Date = DateTime.Parse(reader.GetString(2)),
                            UserId = reader.GetInt32(3),

                            Korisnik = new Korisnik
                            {

                                Id = reader.GetInt32(4),
                                Ime = reader.GetString(5),
                                Prezime = reader.GetString(6),
                                DatumRodjenja = DateOnly.Parse(reader.GetString(7))
                            }
                        };
                        posts.Add(post);
                    }
                }
            }
            return posts;
        }
    }
}
