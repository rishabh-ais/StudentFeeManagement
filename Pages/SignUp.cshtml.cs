using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Org.BouncyCastle.Crypto.Generators;
using RazorPages_BoilerPlate.Pages.Controllers;
using RazorPages_BoilerPlate.Pages.DAL;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;

namespace RazorPages_BoilerPlate.Pages
{
    public class SignUpModel : PageModel
    {
        private readonly UserAuthh controller = new();

        private readonly IWebHostEnvironment _hostingEnvironment;

        public SignUpModel(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }
        public class SignUpInput
        {
            [Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;

            
            public IFormFile ProfilePic { get; set; }

            [Required(ErrorMessage = "Email is required.")]
            [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
            ErrorMessage = "Invalid email format. Must look like name@gmail.com")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Date of Birth is required.")]
            public DateOnly DOB { get; set; } = DateOnly.FromDateTime(DateTime.Now);

            [Required(ErrorMessage = "Password is required.")]
            [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
                ErrorMessage = "Password must be at least 8 characters long and contain at least 1 uppercase letter, 1 lowercase letter, 1 number, and 1 special character.")]
            public string Password { get; set; } = string.Empty;
        }

        [BindProperty]
        public SignUpInput Input { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            try
            {
                string profilePicPath = string.Empty;

                // Process and save the uploaded image
                if (Input.ProfilePic != null && Input.ProfilePic.Length > 0)
                {
                    // Set up the path to wwwroot/assets/profile_pic
                    string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "assets", "profile_pic");

                    // Create the directory if it doesn't exist
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generate a unique filename to prevent overwriting
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(Input.ProfilePic.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Save the file asynchronously
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await Input.ProfilePic.CopyToAsync(fileStream);
                    }

                    // Store the relative path to insert into the database
                    profilePicPath = $"/assets/profile_pic/{uniqueFileName}";
                }

                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(Input.Password);

                // FIXED: Passed profilePicPath (string) instead of Input.ProfilePic (IFormFile)
                int count = controller.SignUp(Input.Name, profilePicPath, Input.Email, Input.DOB.ToString("yyyy-MM-dd"), hashedPassword);

                if (count > 0)
                {
                    TempData["SuccessMessage"] = "Registration successful! Please log in.";
                    return RedirectToPage("/Login");
                }

                ModelState.AddModelError(string.Empty, "Could not register user. Please try again.");
                return Page();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    ModelState.AddModelError("Input.Email", "This email address is already registered.");
                }
                else
                {
                   
                        // This will print the exact SQL error to your screen
                        ModelState.AddModelError(string.Empty, "DB Error: " + ex.Message);
                    
                }
                return Page();
            }
        }
    }
}
