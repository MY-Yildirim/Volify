using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Volify.Controllers
{
    public class DashboardController : Controller
    {

        private readonly IConfiguration _configuration;

          public DashboardController(IConfiguration configuration)
        {
                _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadPhoto(IFormFile photo)
        {
            if (photo != null && photo.Length > 0)
            {
                // uploads klasörünün yolu
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads");

                // Benzersiz dosya adı oluştur
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);

                string filePath = Path.Combine(uploadsFolder, fileName);

                // Dosyayı kaydet
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                // Session'a dosya adını kaydet
                HttpContext.Session.SetString("ProfilePhoto", fileName);

                string username = HttpContext.Session.GetString("Username");

                string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
        {
                connection.Open();

                string query = "UPDATE Users SET ProfilePhoto = @photo WHERE Username = @username";

                using (SqlCommand command = new SqlCommand(query, connection))
        {
                command.Parameters.AddWithValue("@photo", fileName);
                command.Parameters.AddWithValue("@username", username);

                command.ExecuteNonQuery();
        }
        }
            }

            return RedirectToAction("Index");
        }

            [HttpPost]
           public IActionResult AddFavorite(string songName)
        {
              // Session'da eski favorileri al
              string favorites = HttpContext.Session.GetString("Favorites") ?? "";

              // Aynı şarkı daha önce eklenmediyse ekle
             if (!favorites.Contains(songName))
         {
               favorites += songName + "|";
               HttpContext.Session.SetString("Favorites", favorites);
        }

            // Anasayfaya geri dön
           return RedirectToAction("Index", "Home");
        }
             [HttpPost]
             public IActionResult AddRecent(string songName)
        {
             string recents = HttpContext.Session.GetString("Recents") ?? "";

            var recentList = recents
            .Split('|', StringSplitOptions.RemoveEmptyEntries)
            .ToList();

          recentList.Remove(songName);
          recentList.Insert(0, songName);

          if (recentList.Count > 5)
         {
            recentList = recentList.Take(5).ToList();
         }

    HttpContext.Session.SetString("Recents", string.Join("|", recentList));

    return RedirectToAction("Index", "Home");
}

[HttpPost]
public IActionResult AddPlaylist(string playlistName)
{
    if (!string.IsNullOrWhiteSpace(playlistName))
    {
        string playlists = HttpContext.Session.GetString("Playlists") ?? "";

        if (!playlists.Contains(playlistName))
        {
            playlists += playlistName + "|";
            HttpContext.Session.SetString("Playlists", playlists);
        }
    }

    return RedirectToAction("Index");
}
    }
}