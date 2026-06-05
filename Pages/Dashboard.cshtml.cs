using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages_BoilerPlate.Pages.Controllers;
using RazorPages_BoilerPlate.Pages.DAL;
using System.Data;

namespace RazorPages_BoilerPlate.Pages
{
   [Authorize(AuthenticationSchemes = "MyCookieAuth")]
    public class DashboardModel : PageModel
    {
        private readonly UserAuthh controller = new();

        public int TotalUsers { get; set; } = 0;
        public string LastLoggedInUser { get; set; } = "No recent logins";
        public string MostRecentRegistration { get; set; } = "No recent registrations";

        public void OnGet()
        {
            DataSet ds = controller.GetDashboard();

            if (Common.IsValidDataSet(ds))
            {
                DataRow dr = ds.Tables[0].Rows[0];

                TotalUsers = Convert.ToInt32(dr["TotalUsers"]);

                MostRecentRegistration = dr["RecentRegUser"] != DBNull.Value
                    ? dr["RecentRegUser"].ToString()
                    : "No records found";

                LastLoggedInUser = dr["LastLoginUser"] != DBNull.Value
                    ? dr["LastLoginUser"].ToString()
                    : "No logins recorded yet";
            }
        }
    }
}
