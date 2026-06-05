using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages_BoilerPlate.Pages.Controllers;
using RazorPages_BoilerPlate.Pages.DAL;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace RazorPages_BoilerPlate.Pages
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class UsersModel : PageModel
    {

        private readonly UserAuthh controller = new();

        public DataTable UserTable { get; set; } = new();

        public void OnGet()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            DataSet ds = controller.GetAllUsers();

            if (Common.IsValidDataSet(ds))
            {
                UserTable = ds.Tables[0];
            }
        }

        public IActionResult OnGetDelete(int id)
        {
            controller.DeleteUser(id);

            TempData["SuccessMessage"] = "User deleted successfully.";
            return RedirectToPage();
        }




      


    }
}
