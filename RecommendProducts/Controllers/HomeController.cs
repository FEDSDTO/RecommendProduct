using System.Web;
using System.Web.Mvc;

namespace RecommendProducts.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index(string Id)
        {
            string url = "https://eshop.feds.com.tw/feds_recmd?id=" + HttpUtility.UrlEncode(Id ?? "");
            return Redirect(url);
        }
    }
}
