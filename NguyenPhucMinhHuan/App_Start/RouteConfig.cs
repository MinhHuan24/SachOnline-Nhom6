using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace NguyenPhucMinhHuan
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Trang chủ",
                url: "",
                defaults: new { controller = "NguyenPhucMinhHuan", action = "Index", id = UrlParameter.Optional }
            );
            routes.MapRoute(
                name: "Sach theo chu de",
                url: "sach-theo-chu-de-{id}",
                defaults: new { controller = "NguyenPhucMinhHuan", action = "SachTheoChuDe", MaCD = UrlParameter.Optional },
                namespaces: new string[] { "NguyenPhucMinhHuan.Controller" }
            );
            routes.MapRoute(
                name: "Sach theo NXB",
                url: "sach-theo-nxb-{id}",
                defaults: new { controller = "NguyenPhucMinhHuan", action = "sachtheonhaxuatban", MaNXB = UrlParameter.Optional },
                namespaces: new string[] { "NguyenPhucMinhHuan.Controller" }
            );
            routes.MapRoute(
                name: "Chi tiet sach",
                url: "chi-tiet-sach-{id}",
                defaults: new { controller = "NguyenPhucMinhHuan", action = "ChiTiet", MaSach = UrlParameter.Optional },
                namespaces: new string[] { "NguyenPhucMinhHuan.Controller" }
            );
            routes.MapRoute(
                name: "Dang ky",
                url: "dang-ky",
                defaults: new { controller = "User", action = "Dangki"},
                namespaces: new string[] {"User.Controller"}
            );
            routes.MapRoute(
                name: "Dang nhap",
                url: "dang-nhap",
                defaults: new { controller = "User", action = "DangNhap", url = UrlParameter.Optional },
                namespaces: new string[] { "User.Controller" }
            );
            routes.MapRoute(
                name: "Trang tin",
                url: "{metatitle}",
                defaults: new { controller = "NguyenPhucMinhHuan", action = "TrangTin", metatitle = UrlParameter.Optional },
                namespaces: new string[] { "NguyenPhucMinhHuan.Controller" }
            );
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
                ,namespaces: new[]{"NguyenPhucMinhHuan.Controller"}
            );
        }
    }
}
