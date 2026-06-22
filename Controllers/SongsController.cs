using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Volify.Models;

namespace Volify.Controllers
{
    public class SongsController : Controller
    {
        private readonly IConfiguration _configuration;

        public SongsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            List<Song> songs = new List<Song>();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Songs";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        songs.Add(new Song
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            Artist = reader["Artist"].ToString(),
                            ImageUrl = reader["ImageUrl"].ToString(),
                            SoundCloudUrl = reader["SoundCloudUrl"].ToString()
                        });
                    }
                }
            }

            return View(songs);
        }

        public IActionResult Create()
{
    return View();
}

[HttpPost]
public IActionResult Create(Song song)
{
    string connectionString = _configuration.GetConnectionString("DefaultConnection");

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();

        string query = "INSERT INTO Songs (Title, Artist, ImageUrl, SoundCloudUrl) VALUES (@title, @artist, @imageUrl, @soundCloudUrl)";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@title", song.Title);
            command.Parameters.AddWithValue("@artist", song.Artist);
            command.Parameters.AddWithValue("@imageUrl", song.ImageUrl ?? "");
            command.Parameters.AddWithValue("@soundCloudUrl", song.SoundCloudUrl ?? "");

            command.ExecuteNonQuery();
        }
    }

    return RedirectToAction("Index");
}

public IActionResult Edit(int id)
{
    Song song = new Song();

    string connectionString = _configuration.GetConnectionString("DefaultConnection");

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();

        string query = "SELECT * FROM Songs WHERE Id = @id";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@id", id);

            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                song.Id = Convert.ToInt32(reader["Id"]);
                song.Title = reader["Title"].ToString();
                song.Artist = reader["Artist"].ToString();
                song.ImageUrl = reader["ImageUrl"].ToString();
                song.SoundCloudUrl = reader["SoundCloudUrl"].ToString();
            }
        }
    }

    return View(song);
}

[HttpPost]
public IActionResult Edit(Song song)
{
    string connectionString = _configuration.GetConnectionString("DefaultConnection");

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();

        string query = @"UPDATE Songs 
                         SET Title = @title,
                             Artist = @artist,
                             ImageUrl = @imageUrl,
                             SoundCloudUrl = @soundCloudUrl
                         WHERE Id = @id";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@id", song.Id);
            command.Parameters.AddWithValue("@title", song.Title);
            command.Parameters.AddWithValue("@artist", song.Artist);
            command.Parameters.AddWithValue("@imageUrl", song.ImageUrl ?? "");
            command.Parameters.AddWithValue("@soundCloudUrl", song.SoundCloudUrl ?? "");

            command.ExecuteNonQuery();
        }
    }

    return RedirectToAction("Index");
}

public IActionResult Delete(int id)
{
    string connectionString = _configuration.GetConnectionString("DefaultConnection");

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();

        string query = "DELETE FROM Songs WHERE Id = @id";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }
    }

    return RedirectToAction("Index");
}

    }
}