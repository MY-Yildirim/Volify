using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Volify.Models;

namespace Volify.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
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

                string query = "SELECT TOP 4 * FROM Songs ORDER BY Id DESC";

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

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}