using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using RazorPages_BoilerPlate.Pages.Controllers;
using RazorPages_BoilerPlate.Pages.DAL;
using System.Data;
using System.Data.SqlClient;
using System.Security.Claims;

namespace RazorPages_BoilerPlate.Pages
{
    public class LoginModel : PageModel
    {
        // private readonly string _connectionString = "Server=YOUR_SERVER;Database=UserAuth;Trusted_Connection=True;TrustServerCertificate=True;";


        private readonly UserAuthh controller = new();
        private readonly IMemoryCache _cache;

        public LoginModel(IMemoryCache cache)
        {
            _cache = cache;
        }

        public class LoginInput
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [BindProperty]
        public LoginInput Input { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();



            string normalizedEmail = Input.Email.ToLower().Trim();
            string lockoutKey = $"Lockout_{normalizedEmail}";
            string attemptsKey = $"Attempts_{normalizedEmail}";

           
            if (_cache.TryGetValue(lockoutKey, out DateTimeOffset lockoutEnd))
            {
                if (DateTimeOffset.UtcNow < lockoutEnd)
                {
                   
                    ModelState.AddModelError(string.Empty, "Too many failed attempts. Please try again in 2 minutes.");
                    return Page();
                }
                else
                {
                    
                    _cache.Remove(lockoutKey);
                    _cache.Remove(attemptsKey);
                }
            }




            string storedHash = string.Empty;
            string userName = string.Empty;
            int userId = 0;

            DataSet ds = controller.GetUserByEmail(Input.Email);

            if (Common.IsValidDataSet(ds))
            {
                DataRow dr = ds.Tables[0].Rows[0];
                userId = Convert.ToInt32(dr["UserID"]);
                userName = dr["Name"].ToString() ?? "";
                storedHash = dr["PasswordHash"].ToString() ?? "";
            }

            if (!string.IsNullOrEmpty(storedHash) && BCrypt.Net.BCrypt.Verify(Input.Password, storedHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Name, userName),
                    new Claim(ClaimTypes.Email, Input.Email)
                };

                var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("MyCookieAuth", principal);

                controller.UpdateLastLogin(userId);

                return RedirectToPage("/Dashboard");
            }


            int currentAttempts = _cache.GetOrCreate(attemptsKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10); 
                return 0;
            });

            currentAttempts++;

            if (currentAttempts >= 3)
            {
                
                _cache.Set(lockoutKey, DateTimeOffset.UtcNow.AddMinutes(2));

               
                _cache.Remove(attemptsKey);

                ModelState.AddModelError(string.Empty, "Too many failed attempts. Please try again in 2 minutes.");
            }
            else
            {
               
                _cache.Set(attemptsKey, currentAttempts);


                ModelState.AddModelError(string.Empty, "Invalid login attempt. Please check your credentials.");

            }


            return Page();
        }
    }
}
