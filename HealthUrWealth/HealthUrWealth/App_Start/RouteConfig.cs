using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
namespace HealthUrWealth
{
    public class RouteConfig
    {

        public static void RegisterRoutes(RouteCollection routes)
        {

            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "Getproducts",
url: "Home/Getproducts",
defaults: new { controller = "Home", action = "Getproducts", id = UrlParameter.Optional }
);
            
                  routes.MapRoute(
name: "Useruserinfo",
url: "Home/Useruserinfo",
defaults: new { controller = "Home", action = "Useruserinfo", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "FetchStatus",
url: "Home/FetchStatus",
defaults: new { controller = "Home", action = "FetchStatus", id = UrlParameter.Optional }
);
            
            routes.MapRoute(
name: "Getotp",
url: "Home/Getotp",
defaults: new { controller = "Home", action = "Getotp", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "jsadjcbxzhda",
url: "Home/jsadjcbxzhda",
defaults: new { controller = "Home", action = "jsadjcbxzhda", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "SendsendgridUniversalMail",
url: "Home/SendsendgridUniversalMail",
defaults: new { controller = "Home", action = "SendsendgridUniversalMail", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Getproductadditionalinfo",
url: "Home/Getproductadditionalinfo",
defaults: new { controller = "Home", action = "Getproductadditionalinfo", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Processtransaction",
url: "Home/Processtransaction",
defaults: new { controller = "Home", action = "Processtransaction", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "Gettests",
url: "Home/Gettests",
defaults: new { controller = "Home", action = "Gettests", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "Diagnostics",
url: "Covid",
defaults: new { controller = "Home", action = "Covid", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "Getapishippingcharges",
url: "Home/Getapishippingcharges",
defaults: new { controller = "Home", action = "Getapishippingcharges", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "Getorders",
url: "Home/Getorders",
defaults: new { controller = "Home", action = "Getorders", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "ordersuccess",
url: "Home/ordersuccess",
defaults: new { controller = "Home", action = "ordersuccess", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "getaddress",
url: "Home/getaddress",
defaults: new { controller = "Home", action = "getaddress", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "Mmh",
url: "Home/Mmh",
defaults: new { controller = "Home", action = "Mmh", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "updatealternatenumber",
url: "Home/updatealternatenumber",
defaults: new { controller = "Home", action = "updatealternatenumber", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "RemoveProductFromCartAjax",
url: "Home/RemoveProductFromCartAjax",
defaults: new { controller = "Home", action = "RemoveProductFromCartAjax", id = UrlParameter.Optional }
);

            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "UpdateProductCartQtyajax",
url: "Home/UpdateProductCartQtyajax",
defaults: new { controller = "Home", action = "UpdateProductCartQtyajax", id = UrlParameter.Optional }
);

            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "checkoutajax",
url: "Home/checkoutajax",
defaults: new { controller = "Home", action = "checkoutajax", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "create_account_ajax",
url: "Home/create_account_ajax",
defaults: new { controller = "Home", action = "create_account_ajax", id = UrlParameter.Optional }
);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapRoute(
name: "paymentfailed",
url: "Home/paymentfailed",
defaults: new { controller = "Home", action = "paymentfailed", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Medicines",
url: "Home/Medicines",
defaults: new
{
    controller = "Home",
    action = "Medicines",
    id = UrlParameter.Optional
}
);
            routes.MapRoute(
name: "Appliedoffersajaxcall",
url: "Home/Appliedoffersajaxcall",
defaults: new
{
    controller = "Home",
    action = "Appliedoffersajaxcall",
    id = UrlParameter.Optional
}
);
            routes.MapRoute(
name: "Pay_U_money_ajax",
url: "Home/Pay_U_money_ajax",
defaults: new
{
    controller = "Home",
    action = "Pay_U_money_ajax",
    id = UrlParameter.Optional
}
);
            routes.MapRoute(
name: "userwalletlayoutupdateajax",
url: "Home/userwalletlayoutupdateajax",
defaults: new
{
    controller = "Home",
    action = "userwalletlayoutupdateajax",
    id = UrlParameter.Optional
}
);
            routes.MapRoute(
name: "login_ajax",
url: "Home/login_ajax",
defaults: new { controller = "Home", action = "login_ajax", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "payumoney",
url: "Home/payumoney",
defaults: new { controller = "Home", action = "payumoney", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "razorajaxcall",
url: "Home/razorajaxcall",
defaults: new { controller = "Home", action = "razorajaxcall", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Removeoneimage",
url: "Home/Removeoneimage",
defaults: new { controller = "Home", action = "Removeoneimage", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "RemoveImages",
url: "Home/RemoveImages",
defaults: new { controller = "Home", action = "RemoveImages", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "GetImagefromsession",
url: "Home/GetImagefromsession",
defaults: new { controller = "Home", action = "GetImagefromsession", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Addcashbackfrompopup",
url: "Home/Addcashbackfrompopup",
defaults: new { controller = "Home", action = "Addcashbackfrompopup", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "showimages",
url: "Home/showimages",
defaults: new { controller = "Home", action = "showimages", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Cartss",
url: "Home/Cartss",
defaults: new { controller = "Home", action = "Cartss", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "Prescriptionpage",
url: "Home/Prescriptionpage",
defaults: new { controller = "Home", action = "Prescriptionpage", id = UrlParameter.Optional }
);
            routes.MapRoute(
name: "ajaxforimagesinprescription",
url: "Home/ajaxforimagesinprescription",
defaults: new { controller = "Home", action = "ajaxforimagesinprescription", id = UrlParameter.Optional }
);
            routes.MapRoute(
                name: "storepreviousurl",
                url: "Home/storepreviousurl",
                defaults: new { controller = "Home", action = "storepreviousurl", id = UrlParameter.Optional }
            );
            routes.MapRoute(
name: "bharathpe",
url: "Home/bharathpe",
defaults: new { controller = "Home", action = "bharathpe", id = UrlParameter.Optional }
);

            routes.MapRoute(
    name: "precriptionpurchase",
    url: "Home/precriptionpurchase",
    defaults: new { controller = "Home", action = "precriptionpurchase", id = UrlParameter.Optional }
);
            routes.MapRoute(
                name: "Userinfosss",
                url: "Home/Userinfosss",
                defaults: new { controller = "Home", action = "Userinfosss", id = UrlParameter.Optional }
            );
            routes.MapRoute(
             name: "OrdersAndReturns",
             url: "Home/OrdersAndReturns",
             defaults: new { controller = "Home", action = "OrdersAndReturns", id = UrlParameter.Optional }
         );
            routes.MapRoute(
               name: "Userinfo",
               url: "Home/Userinfo",
               defaults: new { controller = "Home", action = "Userinfo", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "SpecialOffers",
                url: "Home/SpecialOffers",
                defaults: new { controller = "Home", action = "SpecialOffers", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Shipping",
                url: "Home/UpdateShippingCharges",
                defaults: new { controller = "Home", action = "UpdateShippingCharges", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Paytm",
                url: "Home/Paytm",
                defaults: new { controller = "Home", action = "Paytm", id = UrlParameter.Optional }
            );
            routes.MapRoute(
    name: "checkcheckboxsession",
    url: "Home/checkcheckboxsession",
    defaults: new { controller = "Home", action = "checkcheckboxsession", id = UrlParameter.Optional }
);
            routes.MapRoute(
    name: "updatecheckboxsession",
    url: "Home/updatecheckboxsession",
    defaults: new { controller = "Home", action = "updatecheckboxsession", id = UrlParameter.Optional }
);

            routes.MapRoute(
               name: "NeedHelp",
               url: "Home/NeedHelp",
               defaults: new { controller = "Home", action = "NeedHelp", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "NotifyMe",
               url: "Home/NotifyMe",
               defaults: new { controller = "Home", action = "NotifyMe", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "AddCouponCode",
               url: "Home/AddCouponCode",
               defaults: new { controller = "Home", action = "AddCouponCode", id = UrlParameter.Optional }
           );
            routes.MapRoute(
        name: "CashbackCoups",
url: "Home/CashbackCoups",
defaults: new { controller = "Home", action = "CashbackCoups", id = UrlParameter.Optional }
);
            routes.MapRoute(
    name: "Wallet",
    url: "Home/Wallet",
    defaults: new { controller = "Home", action = "Wallet", id = UrlParameter.Optional }
);
            routes.MapRoute(
       name: "WalletTransactionState",
       url: "Home/WalletTransactionState",
       defaults: new { controller = "Home", action = "WalletTransactionState", id = UrlParameter.Optional }
    );
            routes.MapRoute(
name: "userwallet",
url: "Home/userwallet",
defaults: new { controller = "Home", action = "userwallet", id = UrlParameter.Optional }
);

            routes.MapRoute(
              name: "Addcoupondata",
              url: "Home/Addcoupondata",
              defaults: new { controller = "Home", action = "Addcoupondata", id = UrlParameter.Optional }
          );

            routes.MapRoute(
               name: "comingsoon",
               url: "Home/comingsoon",
               defaults: new { controller = "Home", action = "comingsoon", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "ChangePassword",
                url: "Home/ChangePassword",
                defaults: new { controller = "Home", action = "ChangePassword", id = UrlParameter.Optional }
            );

            routes.MapRoute(
               name: "ForgotPassword",
               url: "Home/ForgotPassword",
               defaults: new { controller = "Home", action = "ForgotPassword", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "Order_History",
                url: "Home/Order_History",
                defaults: new { controller = "Home", action = "Order_History", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "NewArrivals",
                url: "Home/NewArrivals",
                defaults: new { controller = "Home", action = "NewArrivals", id = UrlParameter.Optional }
            );

            routes.MapRoute(
               name: "UpdateProductCartQty",
               url: "Home/UpdateProductCartQty",
               defaults: new { controller = "Home", action = "UpdateProductCartQty", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "Privacy",
               url: "Home/PrivacyPolicy",
               defaults: new { controller = "Home", action = "PrivacyPolicy", id = UrlParameter.Optional }
           );


            routes.MapRoute(
               name: "Contact",
               url: "Home/Contact",
               defaults: new { controller = "Home", action = "Contact", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "Disclaimer",
               url: "Home/Disclaimer",
               defaults: new { controller = "Home", action = "Disclaimer", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "Terms",
                url: "Home/TermsandConditions",
                defaults: new { controller = "Home", action = "TermsandConditions", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "About",
                url: "Home/AboutUs",
                defaults: new { controller = "Home", action = "AboutUs", id = UrlParameter.Optional }
            );
            routes.MapRoute(
           name: "SearchAutoCompletList",
           url: "Home/SearchAutoCompletList",
           defaults: new { controller = "Home", action = "SearchAutoCompletList", id = UrlParameter.Optional }
       );

            routes.MapRoute(
                name: "COD",
                url: "Home/CashOnDelivery",
                defaults: new { controller = "Home", action = "CashOnDelivery", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "PaymentStatus",
                url: "Home/PaymentStatus",
                defaults: new { controller = "Home", action = "PaymentStatus", id = UrlParameter.Optional }
            );

            routes.MapRoute(
               name: "AddAddress",
               url: "Home/AddAddress",
               defaults: new { controller = "Home", action = "AddAddress", id = UrlParameter.Optional }
           );

            routes.MapRoute(
              name: "UpdateAddress",
              url: "Home/UpdateAddress",
              defaults: new { controller = "Home", action = "UpdateAddress", id = UrlParameter.Optional }
          );

            routes.MapRoute(
                name: "VerifyOTP",
                url: "Home/VerifyOTP",
                defaults: new { controller = "Home", action = "VerifyOTP", id = UrlParameter.Optional }
            );
            routes.MapRoute(
               name: "Index",
               url: "Home/Index",
               defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "Registration",
               url: "Home/Registration",
               defaults: new { controller = "Home", action = "Registration", id = UrlParameter.Optional }
           );


            routes.MapRoute(
              name: "RemoveCart",
              url: "Home/RemoveProductFromCart",
              defaults: new { controller = "Home", action = "RemoveProductFromCart", id = UrlParameter.Optional }
          );

            routes.MapRoute(
             name: "Category",
             url: "{supercategory}/{category}/{scid}/{cid}",
             defaults: new { controller = "Home", action = "CategoryPage", id = UrlParameter.Optional }
         );

            routes.MapRoute(
               name: "SubCategory",
               url: "{supercategory}/{category}/{subcategory}/{scid}/{cid}/{SubId}",
               defaults: new { controller = "Home", action = "SubCategoryPage", id = UrlParameter.Optional }
           );
          

            

            routes.MapRoute(
               name: "product",
               url: "product/{productname}/{productid}",
               defaults: new { controller = "Home", action = "ProductInfo", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "SearchAutoComplete",
                url: "SearchAutoCompletList",
                defaults: new { controller = "Home", action = "SearchAutoCompletList", id = UrlParameter.Optional }
            );


            routes.MapRoute(
                name: "BrandWise",
                url: "Brandwiseproducts",
                defaults: new { controller = "Home", action = "Brandwiseproducts", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "cart",
                url: "Home/cart",
                defaults: new { controller = "Home", action = "cart", id = UrlParameter.Optional }
            );

            routes.MapRoute(
               name: "checkout",
               url: "Home/checkout",
               defaults: new { controller = "Home", action = "checkout", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "login",
               url: "Home/login",
               defaults: new { controller = "Home", action = "login", id = UrlParameter.Optional }
           );

            routes.MapRoute(
               name: "MyOrders",
               url: "Home/MyOrders",
               defaults: new { controller = "Home", action = "Myorders", id = UrlParameter.Optional }
           );
            routes.MapRoute(
               name: "Search",
               url: "Home/Search",
               defaults: new { controller = "Home", action = "Search", id = UrlParameter.Optional }
           );
            routes.MapRoute(
               name: "KnowMedicines",
               url: "Home/KnowMedicines",
               defaults: new { controller = "Home", action = "KnowMedicines", id = UrlParameter.Optional }
           );
            routes.MapRoute(
              name: "DiagnosticTests",
              url: "Home/DiagnosticTests",
              defaults: new { controller = "Home", action = "DiagnosticTests", id = UrlParameter.Optional }
          );

            routes.MapRoute(
            name: "CategoriesList",
            url: "Home/CategoriesList",
            defaults: new { controller = "Home", action = "CategoriesList", id = UrlParameter.Optional }
        );

            routes.MapRoute(
               name: "Logout",
               url: "Home/Logout",
               defaults: new { controller = "Home", action = "Logout", id = UrlParameter.Optional }
           );

            routes.MapRoute(
                name: "SuperCategory",
                url: "{supercategory}/{scid}",
                defaults: new { controller = "Home", action = "SuperCategoryPage", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
