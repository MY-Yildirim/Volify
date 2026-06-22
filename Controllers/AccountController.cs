using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Volify.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegisterUser(string username, string password)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Users (Username, Password) VALUES (@username, @password)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    command.ExecuteNonQuery();
                }
            }

            HttpContext.Session.SetString("Username", username);
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
public IActionResult LoginUser(string username, string password)
{
    string connectionString = _configuration.GetConnectionString("DefaultConnection");

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();

        string query = "SELECT ProfilePhoto FROM Users WHERE Username = @username AND Password = @password";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@username", username);
            command.Parameters.AddWithValue("@password", password);

            object result = command.ExecuteScalar();

            if (result != null)
            {
                HttpContext.Session.SetString("Username", username);

                if (result != DBNull.Value)
                {
                    HttpContext.Session.SetString("ProfilePhoto", result.ToString());
                }

                return RedirectToAction("Index", "Dashboard");
            }
        }
    }

    ViewBag.Error = "Kullanıcı adı veya şifre hatalı.";
    return View("Login");
}

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}