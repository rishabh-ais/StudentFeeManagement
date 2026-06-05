using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages_BoilerPlate.Pages.Controllers;

namespace RazorPages_BoilerPlate.Pages
{
    public class LogoutModel : PageModel
    {
       
        public async Task<IActionResult> OnGetAsync()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");

            TempData["SuccessMessage"] = "You Are Logged Successfully";
            return RedirectToPage("/Login");

        }
    }

}