using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace RecommendProducts
{   //路由配置類別
    public class RouteConfig
    {   //註冊路線（路線收集路線）
        public static void RegisterRoutes(RouteCollection routes)
        {   //對所有axd的資源進行忽略，直接進行URL訪問
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
