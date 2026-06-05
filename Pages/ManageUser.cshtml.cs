using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages_BoilerPlate.Pages.Controllers;
using RazorPages_BoilerPlate.Pages.DAL;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace RazorPages_BoilerPlate.Pages
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class ManageUserModel : PageModel
    {


        private readonly UserAuthh controller = new();
        private IWebHostEnvironment _env;

        public ManageUserModel(IWebHostEnvironment env)
        {
            _env = env;
        }
        public class UserInputModel
        {
            public int UserID { get; set; }

            [Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;

            public IFormFile? ProfilePic { get; set; }

            public string? ExistingProfilePicPath { get; set; } = string.Empty;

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
        public UserInputModel UserInput { get; set; } = new();
        public bool IsEditMode => UserInput.UserID > 0;

        public void OnGet(int? id)
        {
            if (id.HasValue && id > 0)
            {
                DataSet ds = controller.GetUserById(id.Value);

                if (Common.IsValidDataSet(ds))
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    UserInput = new UserInputModel
                    {
                        UserID = Convert.ToInt32(dr["UserID"]),
                        Name = dr["Name"].ToString() ?? "",
                        ExistingProfilePicPath = dr["ProfilePic"].ToString() ?? string.Empty,
                        Email = dr["Email"].ToString() ?? "",
                        DOB = DateOnly.FromDateTime(Convert.ToDateTime(dr["DOB"]))
                    };
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            try
            {
                string formattedDob = UserInput.DOB.ToString("yyyy-MM-dd");
                string profilePicPath = UserInput.ExistingProfilePicPath ?? string.Empty;

                if (!IsEditMode && string.IsNullOrWhiteSpace(UserInput.Password))
                {
                    ModelState.AddModelError("UserInput.Password", "Password is required for new users.");
                    return Page();
                }

                if (UserInput.ProfilePic != null && UserInput.ProfilePic.Length > 0)
                {
                    if (UserInput.ProfilePic.Length > 1048576)
                    {
                        ModelState.AddModelError("UserInput.ProfilePic", "Image size must be less than 1 MB.");
                        return Page();
                    }

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(UserInput.ProfilePic.FileName).ToLowerInvariant();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("UserInput.ProfilePic", "Invalid file type. Only JPG, JPEG, and PNG are allowed.");
                        return Page();
                    }

                    string uploadsFolder = Path.Combine(_env.WebRootPath, "assets", "profile_pic");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueId = Guid.NewGuid().ToString();
                    string fileName = $"{uniqueId}_small.png";
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = UserInput.ProfilePic.OpenReadStream())
                    {
                        using (var image = await SixLabors.ImageSharp.Image.LoadAsync(stream))
                        {
                            image.Mutate(x => x.Resize(new ResizeOptions
                            {
                                Size = new Size(50, 25),
                                Mode = ResizeMode.Crop
                            }));

                            await image.SaveAsPngAsync(filePath);
                        }
                    }

                    profilePicPath = $"/assets/profile_pic/{fileName}";
                }
                if (!IsEditMode)
                {
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(UserInput.Password);
                   
                    controller.SignUp(UserInput.Name, profilePicPath, UserInput.Email, formattedDob, hashedPassword);
                    TempData["SuccessMessage"] = "User created successfully!";
                }
                else
                {
                   
                    controller.UpdateUser(UserInput.UserID, UserInput.Name, profilePicPath, UserInput.Email, formattedDob);
                    TempData["SuccessMessage"] = "User updated successfully!";
                }

                return RedirectToPage("/Users");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    ModelState.AddModelError("UserInput.Email", "This email address is already in use.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "A database error occurred.");
                }
                return Page();
            }
        }
    }
}
