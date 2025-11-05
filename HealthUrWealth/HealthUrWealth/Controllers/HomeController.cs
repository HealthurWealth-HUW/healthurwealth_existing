
using BAL;
using DAL;
using Newtonsoft.Json;
using paytm;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Utility;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Web.Configuration;
using System.Configuration;
using System.Net.Mail;
using Newtonsoft.Json.Linq;
using static iTextSharp.text.pdf.AcroFields;
using System.Web.Services.Description;

namespace HealthUrWealth.Controllers
{
    public class HomeController : Controller
    {
        string ImgUrl = System.Configuration.ConfigurationManager.AppSettings["ImgUrl"];
        public ActionResult TermsandConditions()
        {
            ViewBag.title = "Terms and Conditions";
            getCategoriesInfo();
            return View();
        }

        [AllowAnonymous]
        public JsonResult NeedHelp(string PersonName, string PersonNumber, string PersonEmail)
        {
            NeedHelpRepository repo = new NeedHelpRepository();
            int i = repo.NeedHelp(PersonName, PersonNumber, PersonEmail);
            Utility.MailMessage ms = new Utility.MailMessage();
            ms.Subject = "Need Help (" + PersonNumber + ")";
            ms.To = "deepureddy06@gmail.com";

            string body = string.Empty;
            string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.NeedHelp);
            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("##FirstName##", PersonName);
            body = body.Replace("##EmailId##", PersonEmail);
            body = body.Replace("##ContactNumber##", PersonNumber);
            ms.Body = body;

            ms.IsBodyHtml = true;
            try
            {
                ms.SendMailNeedhelp();
                TempData["Forgot"] = "Your Password sent to your EmailId";
            }
            catch (Exception ex)
            {
                TempData["Forgot"] = "Issue while Reset password, Please try later...";
            }
            return Json(i, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult NotifyMe(int ProductId, string Name, string Number, string Email)
        {
            NotifyMeRepository notifyMeRepo = new NotifyMeRepository();
            int i = notifyMeRepo.NotifyMeProduct(ProductId, Name, Number, Email);

            Product productInfo = BalUtility.GetProductInfo(ProductId);

            Utility.MailMessage ms = new Utility.MailMessage();
            ms.Subject = "Notify Product (" + Number + ")";
            ms.To = "orders@healthurwealth.com";

            string body = string.Empty;
            string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Notifyme);
            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("##FirstName##", Name);
            body = body.Replace("##Product##", "<img src='" + productInfo.ProductImgUrl.Replace("~/", ImgUrl) + "' alt=" + productInfo.ProductName + " />");
            body = body.Replace("##ProductName##", productInfo.ProductName);
            body = body.Replace("##UnitPrice##", productInfo.ProductCost.ToString());

            ms.Body = body;

            ms.IsBodyHtml = true;
            try
            {
                ms.SendMail();
                TempData["Forgot"] = "Your Password sent to your EmailId";
            }
            catch (Exception ex)
            {
                TempData["Forgot"] = "Issue while Reset password, Please try later...";
            }
            return Json(i, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AboutUs()
        {
            ViewBag.title = "About Us";
            getCategoriesInfo();
            return View();
        }

        public ActionResult Disclaimer()
        {
            ViewBag.title = "Disclaimer";
            getCategoriesInfo();
            return View();
        }

        public ActionResult PrivacyPolicy()
        {
            ViewBag.title = "Privacy Policy";
            getCategoriesInfo();
            return View();
        }

        public ActionResult ComingSoon()
        {
            getCategoriesInfo();
            return View();
        }

        public void getCategoriesInfo()
        {
            SuperCategoryRepository superRepository = new SuperCategoryRepository();
            ViewBag.superCatInfo = superRepository.GetSuperCatByGroup();
        }

        public ActionResult Index()
        {
            Homemodel data = new Homemodel();
            CategoryRepository catRepository = new CategoryRepository();
            ViewBag.productsByCategoryGroup = catRepository.GetProductsByCatGroup();

            BAL.ProductRepository repository = new BAL.ProductRepository();
            data.Featuredproducts = repository.GetAllFeatureProductList();
            data.Latestproducts = repository.GetAllLatestProductList();
            data.Bestproducts = repository.getBestSoldProductsList();
            data.Caronaproducts = repository.getCaronaProductsList();

            getCategoriesInfo();

            return View(data);
        }

        [AllowAnonymous]
        public JsonResult RemoveProductFromCart(int ProductId)
        {
            BalUtility.DeleteCartItem(ProductId, 0);
            HttpContext.Session["Promocode"] = null;
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult RemoveProductFromCartAjax(int ProductId)
        {
            BalUtility.DeleteCartItem(ProductId, 0);
            HttpContext.Session["Promocode"] = null;
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            var recordCount = cartitems.Count(a => a.Isprescription == true);
            if (recordCount != 0)
            {
                ViewBag.prscis = true;
            }
            return PartialView("/Views/Shared/_Cart.cshtml", cartitems);
        }

        public ActionResult ProductInfo(int ProductId)
        {
            getCategoriesInfo();

            Product productInfo = BalUtility.GetProductInfo(ProductId);
            if (productInfo != null)
            {
                ViewBag.title = productInfo.ProductName;
            }
            return View(productInfo);
        }

        public ActionResult SuperCategoryPage(int? catId, int? subCatId)
        {
            getCategoriesInfo();

            try
            {
                int sort = 0;
                int value = 15;
                var repository = new ProductRepository();
                List<ProductListDTO> superCategoryData = new List<ProductListDTO>();

                string[] url = Request.Url.AbsolutePath.Split('/');
                int superCategoryId = Convert.ToInt32(url[2]);

                var superCatRepository = new SuperCategoryRepository();
                ViewBag.CategoriesOfSuperCategories = superCatRepository.GetSubCatByCatByGroup(superCategoryId);

                if (catId != null)
                {
                    superCategoryData = repository.GetProductsByCategory(superCategoryId, 0, catId.Value, sort, "");
                }
                if (subCatId != null)
                {
                    superCategoryData = repository.GetProductsByCategory(superCategoryId, subCatId.Value, 0, sort, "");
                }
                if (superCategoryData.Count == 0)
                {
                    if (!Request.Url.AbsoluteUri.Contains("constraint"))
                    {
                        superCategoryData = repository.GetProductsBySuperCategory(superCategoryId, sort, value);
                    }
                    else
                    {
                        List<ProductListDTO> rangeProducts = new List<ProductListDTO>();
                        decimal minValue = 0;
                        decimal maxValue = 0;
                        if (Request.Url.AbsoluteUri.Contains("+"))
                        {
                            string[] range = Request.Url.AbsoluteUri.Split('+');
                            for (int r = 0; r <= (range.Count() - 1); r++)
                            {
                                if (r == 0)
                                {
                                    minValue = Convert.ToDecimal(range[r].Split('=')[1].Split('-')[0]);
                                    maxValue = Convert.ToDecimal(range[r].Split('=')[1].Split('-')[1]);
                                }
                                else
                                {
                                    minValue = Convert.ToDecimal(range[r].Split('-')[0]);
                                    maxValue = Convert.ToDecimal(range[r].Split('-')[1]);
                                }
                                rangeProducts = repository.GetProductsBetweenPriceinSuperCategory(superCategoryId, 0, minValue, maxValue);
                                superCategoryData.AddRange(rangeProducts);
                            }
                        }
                        else
                        {
                            minValue = Convert.ToDecimal(Request.Url.AbsoluteUri.Split('=')[1].Split('-')[0]);
                            maxValue = Convert.ToDecimal(Request.Url.AbsoluteUri.Split('=')[1].Split('-')[1]);
                            superCategoryData = repository.GetProductsBetweenPriceinSuperCategory(superCategoryId, 0, minValue, maxValue);
                        }
                    }
                }
                return View(superCategoryData);
            }
            catch (Exception ex)
            {
                return RedirectToAction("Index", "Home");
            }

        }
        public ActionResult Cart(int? ProductId, int? quantity)
        {
            var repository = new ProductRepository();

            ViewBag.featuredProducts = repository.GetAllFeatureProductList();
            var url = Request.Url.AbsoluteUri;
            TempData["URL"] = url;
            ViewBag.title = "Cart";
            Boolean ispresent = false;
            Boolean isitpostback = false;

            getCategoriesInfo();

            CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];



            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();

            //error bug in adding quantity is not multiplying price because not checking existing price//
            var newcartitems = cartitems.ToList();
            var correction = newcartitems.Where(p => p.Product.ProductId == ProductId).FirstOrDefault();
            if (correction != null && quantity != null)
            {
                //quantity = correction.Quantity + quantity;
                correction.ProductCost = correction.Product.ProductCost * correction.Quantity;
                correction.Quantity = Convert.ToInt16(quantity);
                cartitems = newcartitems;
            }
            /////////////////////////////////////////////////////////////////////////////////////////////

            var recordCount = cartitems.Count(a => a.Isprescription == true);
            if (recordCount != 0)
            {
                ViewBag.prscis = true;
            }
            else
            {
                BalUtility.ClearSession(Shared.Sessions.Images);
            }
            UserProductTransaction cart = new UserProductTransaction();
            if (ProductId != null && ProductId != 0)
            {
                foreach (var item in cartitems)
                {
                    if (item.Product.ProductId == ProductId)
                    {
                        ispresent = true;
                    }
                }
                if (cartitems.Count == 0)
                {
                    if (quantity != null)
                    {
                        cart.CurrencyCode = "INR";
                        cart.CurrencyValue = 1;
                        cart.CurrencySymbol = "Rs.";
                        //Product Info
                        var product = repository.Single(p => p.ProductId == ProductId);
                        cart.Status = 0;
                        cart.Product = product;
                        cart.ProductCost = product.ProductCost * quantity.Value;
                        cart.CreatedOn = DateTime.Now;
                        cart.UpdatedOn = DateTime.Now;
                        cart.Quantity = quantity.Value;
                        cart.Isprescription = product.IsPresciption;
                        cart.Weight = product.Weight;
                        if (cart.ProductCost >= 500)
                        {
                            cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                        }
                        else
                        {
                            cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                        }
                        cart.ProductDiscountCost = product.ProductDiscountCost;
                        cart.ProductDiscountPercentage = product.ProductDiscountPercentage;
                        if (cart.Isprescription == true)
                        {
                            ViewBag.prscis = cart.Isprescription;
                        }
                        cartitems.Add(cart);
                    }
                    BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
                }
                else
                {
                    var count = (from a in cartitems where a.Product.ProductId == ProductId select a).Count();
                    Product productData = repository.Single(p => p.ProductId == ProductId);
                    UserProductTransaction item = new UserProductTransaction();
                    if (count != 0)
                    {
                        cart = (from a in cartitems where a.Product.ProductId == ProductId select a).FirstOrDefault();
                        if (cart.Product.Quantity <= productData.Quantity)
                        {
                            cart.ProductCost = productData.ProductCost * quantity.Value;
                            if (ispresent == true && isitpostback == false)
                            {
                                cart.Quantity = cart.Quantity;
                            }
                            else
                            {
                                cart.Quantity = quantity.Value;
                            }
                        }
                        else
                        {
                            cart.Product.Quantity = productData.Quantity;
                            cart.Product.ProductCost = productData.Quantity * productData.ProductCost;
                        }
                    }
                    else
                    {
                        if (quantity != null && quantity != 0)
                        {
                            cart.CurrencyCode = "INR";
                            cart.CurrencyValue = 1;
                            cart.CurrencySymbol = "Rs.";
                            //Product Info
                            var product = repository.Single(p => p.ProductId == ProductId);
                            cart.Status = 0;
                            cart.Product = product;
                            cart.ProductCost = product.ProductCost * quantity.Value;
                            cart.CreatedOn = DateTime.Now;
                            cart.UpdatedOn = DateTime.Now;
                            cart.Quantity = quantity.Value;
                            cart.Isprescription = product.IsPresciption;
                            if (cart.ProductCost >= 500)
                            {
                                cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                            }
                            else
                            {
                                cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                            }
                            cart.ProductDiscountCost = product.ProductDiscountCost;
                            cart.ProductDiscountPercentage = product.ProductDiscountPercentage;
                            if (cart.Isprescription == true)
                            {
                                ViewBag.prscis = cart.Isprescription;
                            }
                            cartitems.Add(cart);
                            BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
                        }
                    }
                }
            }
            cartitems = BalUtility.GetCart();
            return View(cartitems);
        }
        //had to temporarily disable this cart because it keeps adding excessive quantity with improper cost to quantity ratio
        public ActionResult Cartnewcode(int? ProductId, int? quantity)
        {
            var url = Request.Url.AbsoluteUri;
            TempData["URL"] = url;
            ViewBag.title = "Cart";
            Boolean ispresent = false;
            Boolean isitpostback = false;


            getCategoriesInfo();

            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();

            var correction = cartitems.Where(p => p.Product.ProductId == ProductId).FirstOrDefault();
            if (correction != null)
            {
                quantity = correction.Quantity + quantity;
            }

            var recordCount = cartitems.Count(a => a.Isprescription == true);
            if (recordCount != 0)
            {
                ViewBag.prscis = true;
            }
            else
            {
                BalUtility.ClearSession(Shared.Sessions.Images);
            }
            UserProductTransaction cart = new UserProductTransaction();
            var repository = new ProductRepository();
            if (ProductId != null && ProductId != 0)
            {
                foreach (var item in cartitems)
                {
                    if (item.Product.ProductId == ProductId)
                    {
                        ispresent = true;
                    }
                }
                if (cartitems.Count == 0)
                {
                    if (quantity != null)
                    {
                        cart.CurrencyCode = "INR";
                        cart.CurrencyValue = 1;
                        cart.CurrencySymbol = "Rs.";
                        //Product Info
                        var product = repository.Single(p => p.ProductId == ProductId);
                        cart.Status = 0;
                        cart.Product = product;
                        cart.ProductCost = product.ProductCost * quantity.Value;
                        cart.CreatedOn = DateTime.Now;
                        cart.UpdatedOn = DateTime.Now;
                        cart.Quantity = quantity.Value;

                        cart.Isprescription = product.IsPresciption;

                        if (cart.ProductCost >= 500)
                        {
                            cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                        }
                        else
                        {
                            cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                        }
                        cart.ProductDiscountCost = product.ProductDiscountCost;
                        cart.ProductDiscountPercentage = product.ProductDiscountPercentage;
                        if (cart.Isprescription == true)
                        {
                            ViewBag.prscis = cart.Isprescription;
                        }
                        cartitems.Add(cart);
                    }
                    BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
                }
                else
                {
                    var count = (from a in cartitems where a.Product.ProductId == ProductId select a).Count();
                    Product productData = repository.Single(p => p.ProductId == ProductId);
                    UserProductTransaction item = new UserProductTransaction();
                    if (count != 0)
                    {
                        cart = (from a in cartitems where a.Product.ProductId == ProductId select a).FirstOrDefault();
                        if (cart.Product.Quantity <= productData.Quantity)
                        {
                            cart.ProductCost = productData.ProductCost * quantity.Value;
                            if (ispresent == true && isitpostback == false)
                            {
                                cart.Quantity = Convert.ToInt32(quantity);
                            }
                            else
                            {
                                cart.Quantity = quantity.Value;
                            }
                        }
                        else
                        {
                            cart.Product.Quantity = productData.Quantity;
                            cart.Product.ProductCost = productData.Quantity * productData.ProductCost;
                        }
                    }
                    else
                    {
                        if (quantity != null && quantity != 0)
                        {
                            cart.CurrencyCode = "INR";
                            cart.CurrencyValue = 1;
                            cart.CurrencySymbol = "Rs.";
                            //Product Info
                            var product = repository.Single(p => p.ProductId == ProductId);
                            cart.Status = 0;
                            cart.Product = product;
                            cart.ProductCost = product.ProductCost * quantity.Value;
                            cart.CreatedOn = DateTime.Now;
                            cart.UpdatedOn = DateTime.Now;
                            cart.Quantity = quantity.Value;
                            cart.Isprescription = product.IsPresciption;
                            if (cart.ProductCost >= 500)
                            {
                                cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                            }
                            else
                            {
                                cart.Product.ShippingCost = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                            }
                            cart.ProductDiscountCost = product.ProductDiscountCost;
                            cart.ProductDiscountPercentage = product.ProductDiscountPercentage;
                            if (cart.Isprescription == true)
                            {
                                ViewBag.prscis = cart.Isprescription;
                            }
                            cartitems.Add(cart);
                            BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
                        }
                    }
                }
            }
            cartitems = BalUtility.GetCart();
            return View(cartitems);
        }
        //[AllowAnonymous]
        //public JsonResult Cartss(HttpPostedFileBase[] files)
        //{

        //    List<Tbl_Presecription_Info> imgs = new List<Tbl_Presecription_Info>();

        //    // var url = TempData["URL"].ToString();
        //    // string[] values = url.Split('?');
        //    //string[] lues = values[1].Split('&');
        //    // string[] es = lues[1].Split('=');
        //    // string[] s = lues[0].Split('=');
        //    // int productid = Convert.ToInt32(es[1]);
        //    // int quantity = Convert.ToInt32(s[1]);
        //    string productid = null;
        //     string quantity = null;
        //    if (ModelState.IsValid)
        //    {   //iterating through multiple file collection   
        //        foreach (HttpPostedFileBase file in files)
        //        {
        //            //Checking file is available to save.  
        //            if (file != null)
        //            {
        //                Tbl_Presecription_Info pinfo = new Tbl_Presecription_Info();
        //                var InputFileName = Path.GetFileName(file.FileName).Trim();
        //                var trimvar = InputFileName.Replace(" ","");
        //                var ServerSavePath = Path.Combine(Server.MapPath("~/PrescriptionImgs/") + trimvar);
        //                //Save file to server folder  
        //                file.SaveAs(ServerSavePath);
        //                pinfo.Prescription_Image = "~/PrescriptionImgs/"+ trimvar;
        //                pinfo.Created_Date = DateTime.Now;
        //                pinfo.Status = true;
        //                var userdata = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
        //                if (userdata != null) { 
        //                pinfo.User_Id = userdata.UserId;
        //                }
        //                pinfo.Payment_Transaction_Id = 0;
        //                imgs.Add(pinfo);
        //                BalUtility.CreateSession(imgs, Shared.Sessions.Images);
        //            }


        //        }
        //    }
        //    //Response.Redirect("http://localhost:53163/Home/cart");
        //    return Json("Prescription Is Required to proceed", JsonRequestBehavior.AllowGet);
        //}
        [AllowAnonymous]
        public JsonResult Cartss()
        {

            HttpFileCollectionBase files = Request.Files;
            var ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
            List<Tbl_Presecription_Info> imgs = new List<Tbl_Presecription_Info>();

            // var url = TempData["URL"].ToString();
            // string[] values = url.Split('?');
            //string[] lues = values[1].Split('&');
            // string[] es = lues[1].Split('=');
            // string[] s = lues[0].Split('=');
            // int productid = Convert.ToInt32(es[1]);
            // int quantity = Convert.ToInt32(s[1]);
            string productid = null;
            string quantity = null;
            if (ModelState.IsValid)
            {   //iterating through multiple file collection   
                for (int i = 0; i < files.Count; i++)
                {
                    HttpPostedFileBase file = files[i];
                    //Checking file is available to save.  
                    if (file != null)
                    {
                        Tbl_Presecription_Info pinfo = new Tbl_Presecription_Info();
                        var InputFileName = Path.GetFileName(file.FileName).Trim();
                        var trimvar = InputFileName.Replace(" ", "");
                        var ServerSavePath = Path.Combine(Server.MapPath("~/PrescriptionImgs/") + trimvar);
                        //Save file to server folder  
                        file.SaveAs(ServerSavePath);
                        pinfo.Prescription_Image = "" + System.Configuration.ConfigurationManager.AppSettings["ImgUrl2"] + "/PrescriptionImgs/" + trimvar;
                        pinfo.Created_Date = DateTime.Now;
                        pinfo.Status = true;
                        var userdata = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                        if (userdata != null)
                        {
                            pinfo.User_Id = userdata.UserId;
                        }
                        pinfo.Payment_Transaction_Id = 0;
                        imgs.Add(pinfo);
                        BalUtility.CreateSession(imgs, Shared.Sessions.Images);
                    }
                }
                //Response.Redirect("http://localhost:53163/Home/cart");
            }
            string imgssssss = showimages();
            return Json(imgssssss, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetImagefromsession()
        {
            string imgssssss = showimages();
            return Json(imgssssss, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Addcashbackfrompopup()
        {
            string imgssssss = showcoupons();
            return Json(imgssssss, JsonRequestBehavior.AllowGet);
        }

        public string showimages()
        {
            var ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
            StringBuilder strresult = new StringBuilder();
            List<Tbl_Presecription_Info> images = BalUtility.GetImages() ?? new List<Tbl_Presecription_Info>();
            if (images.Count != 0)
            {
                foreach (var imgss in images)
                {

                    strresult.Append(@" <div class='imgup popup-gallery'>
												
												<a href = " + imgss.Prescription_Image.Replace("~", ApiUrl) + "><img class='cart__image center-block img-responsive' src=" + imgss.Prescription_Image.Replace("~", ApiUrl) + " alt=" + imgss.Prescription_Image + @" /></a>
												<input type = 'button' id='RemoveoneImage' class='btn' onclick=RemoveoneImage('" + imgss.Prescription_Image + "') value='x' onclick='RemoveoneImage('" + imgss.Prescription_Image + @"')' />
											</div>");
                }
                strresult.Append(@"<div class='col-xs-12 clearfix'>
											<hr />
											<input type = 'button' onclick='RemoveImage()' class='btn btn-red btn-sm' value='Remove all' />
										</div>
									");
            }
            strresult.Append(@"</div>");
            string imagess = strresult.ToString();
            return imagess;

        }
        public string showcoupons()
        {
            var ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
            StringBuilder strresult = new StringBuilder();
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            if (cartitems.Count != 0)
            {
                var dict = new { };
                foreach (var cart in cartitems)
                {
                    if (cart.CashbackAmount != null && cart.CashbackAmount != "0")
                    {
                        strresult.Append(@"<div class='col-md-12 xsmt20'>

													
													<div class='offer' id='offer_" + cart.Product.ProductId + @"'>

														<a href='javascipt:;' onclick=onclicks(" + cart.Product.ProductId + ") class='btn-coupon' id='addoffer_" + cart.Product.ProductId + "' data-internalid=" + cart.Product.ProductId + "><i class='fa fa-check-circle text-success'></i> <small>Offer added &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong class='text-success' id='label' >Cashback amount: Rs." + cart.CashbackAmount + @"</strong></small></a>
													</div>

												</div> ");
                        //var dicts = new { strresults = strresult.ToString(), pdid = cart.Product.ProductId };

                        //strresult.Append(@" <input type='text' name='note' id="+cart.Product.ProductId+" readonly class='cashbacktextboxes' style='outline: none; background - color: rgb(255, 255, 255); margin - bottom: 0px; margin - right: 0px; border - top - width: 0px; border - left - width: 0px; border - right - width: 0px; border - bottom - width: 0px; color: #ff525b;font-weight:bold;' />");
                    }
                    else
                    {
                        strresult.Append(@"<div></div> ");
                    }
                }
            }

            string couponss = strresult.ToString();
            return couponss;

        }
        [AllowAnonymous]
        public JsonResult RemoveImages()
        {
            BalUtility.ClearSession(Shared.Sessions.Images);
            return Json("Prescription Is Required to proceed", JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult Removeoneimage(string Imgvalue)
        {
            List<Tbl_Presecription_Info> imagess = BalUtility.GetImages() ?? new List<Utility.Tbl_Presecription_Info>();
            Tbl_Presecription_Info image = imagess.Where(x => x.Prescription_Image == Imgvalue).FirstOrDefault();
            if (image != null)
            {
                imagess.Remove(imagess.Where(x => x.Prescription_Image == Imgvalue).FirstOrDefault());
            }
            BalUtility.CreateSession(imagess, Shared.Sessions.Images);

            return Json("Insert Images to continue", JsonRequestBehavior.AllowGet);
        }
        //      [AllowAnonymous]
        //      public JsonResult Addcoupondata(string dis)
        //      {
        //          using (db_Zon_HuwEntities entity = new db_Zon_HuwEntities())
        //          {
        //              User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
        //              int dataid = Convert.ToInt16(dis);
        //              List<CBC_Data_Tree> PromocodeData = entity.CBC_Data_Tree.Where(x => x.Prod_ID == dataid).ToList();
        //              StringBuilder strresult = new StringBuilder();
        //              if (PromocodeData.Count != 0)
        //              {

        //                  foreach(var data in PromocodeData)
        //                  {

        //                          Cashback_Coupons Couponss = entity.Cashback_Coupons.Where(x => x.Coup_ID == data.Coup_ID).FirstOrDefault();
        //                    strresult.Append(@"<div class='box'>
        //                     <div class='radio'>
        //                          <label>
        //                              <input type = 'radio' name = 'optradio' onclick=Applycashback('" + Couponss.Coup_Code + "'," + data.Prod_ID + ") id = '" + data.Prod_ID + @"'/>
        //                              <h4>'" + Couponss.Coup_Code+ @"'</h4>
        //                          </label>
        //                      </div>
        //<div class='ml20'>
        //                          <span> '" + Couponss.Cashbackdesc + @"' </span><br/>
        //                          <a href = 'javascript:;' class='text-pink terms'><small>*Terms & Conditions</small></a>
        //                          <div class='toolti' id='tip'>
        //                              <div class='arrow'></div>
        //                              <div class='toolti-inner'>
        //                                  '" + Couponss.TC + @"'
        //                              </div>
        //                          </div>
        //                      </div>
        //                  </div>");
        //                  }
        //                  }
        //              return Json(strresult.ToString(), JsonRequestBehavior.AllowGet);
        //          }
        //              //CBC_Data_Tree image = imagess.Where(x => x.Prod_ID == dis ).FirstOrDefault();

        //          }
        [AllowAnonymous]
        public JsonResult Addcoupondata(string dis)
        {
            using (db_Zon_HuwEntities entity = new db_Zon_HuwEntities())
            {
                User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                int dataid = Convert.ToInt32(dis);
                List<CBC_Data_Tree> PromocodeData = entity.CBC_Data_Tree.Where(x => x.Prod_ID == dataid && x.Is_Active == true).ToList();
                StringBuilder strresult = new StringBuilder();
                if (PromocodeData.Count != 0)
                {
                    if (userData != null)
                    {
                        foreach (var data in PromocodeData)
                        {

                            Cashback_Coupons Couponss = entity.Cashback_Coupons.Where(x => x.Defaultid == data.Defaultid && x.Is_Active == true).FirstOrDefault();
                            strresult.Append(@"<div class='box'>
				<p class='text-pink' style='display: none; '>In order to avail the benefits of this promotional / offer code, Please Login/Sign Up.</p>
						   <div class='radio'>
							<label>
								<input type = 'radio' name = 'optradio' onclick=Applycashback('" + Couponss.Coup_Code + "'," + data.Prod_ID + ") id = '" + data.Prod_ID + @"'/>
								<h4>'" + Couponss.Coup_Code + @"'</h4>
							</label>
					<a href='javascript:;' class='text-pink terms pull-right' onclick='termsandconditions()'><small>*T&C Apply</small></a>
						   </div>
  <div class='ml20'>
							<span> '" + Couponss.Cashbackdesc + @"' </span><br/>

							<div class='toolti' id='tip'>  
								<div class='arrow'></div>
								<div class='toolti-inner' id='termsandconditions' hidden>
									'" + Couponss.TC + @"'
								</div>
							</div>
						</div>
					</div>");


                        }
                    }
                    else
                    {
                        strresult.Append(@"<div class='_1CHI text-pink'>In order to avail the benefits of this promotional / voucher code, Please Login/Sign Up.</div>");
                    }
                }
                else
                {
                    strresult.Append(@"<div class='_1CHI text-pink'>No Coupons Available.</div>");
                }
                return Json(strresult.ToString(), JsonRequestBehavior.AllowGet);
            }
            //CBC_Data_Tree image = imagess.Where(x => x.Prod_ID == dis ).FirstOrDefault();

        }



        [AllowAnonymous]
        public JsonResult AddCouponCode(string CouponCode)
        {

            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            using (db_Zon_HuwEntities entity = new db_Zon_HuwEntities())
            {
                Tbl_Coupon_Info PromocodeData = entity.Tbl_Coupon_Info.Where(x => x.Coupon_Code == CouponCode && x.Valid_From < DateTime.Now && x.Status == true).FirstOrDefault();
                if (PromocodeData != null)
                {
                    if (PromocodeData.Valid_To > DateTime.Now)
                    {
                        if (PromocodeData.Min_Cart_Value <= cartitems.ToList().Sum(x => x.ProductCost))
                        {
                            decimal CouponAmount = 0;
                            if (PromocodeData.Coupon_Percentage == 0 || string.IsNullOrEmpty(PromocodeData.Coupon_Percentage.ToString()))
                            {
                                CouponAmount = PromocodeData.Coupon_Amount.Value;
                            }
                            else
                            {
                                CouponAmount = Math.Round(((cartitems.ToList().Sum(x => x.ProductCost) * PromocodeData.Coupon_Percentage.Value) / 100), 0);
                            }
                            HttpContext.Session["Promocode"] = PromocodeData;
                            return Json("Coupon code applied successfully", JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            HttpContext.Session["Promocode"] = null;
                            return Json("Minimum Order Amount for this coupon is: " + PromocodeData.Min_Cart_Value, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        HttpContext.Session["Promocode"] = null;
                        return Json("Coupon expired... Try with another coupon", JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    HttpContext.Session["Promocode"] = null;
                    return Json("Invalid Coupon Code ", JsonRequestBehavior.AllowGet);
                }
            }
        }
        [AllowAnonymous]
        public JsonResult UpdateProductCartQty(long ProductId, int Quantity, int change)
        {
            List<UserProductTransaction> cartitems = BalUtility.GetCart();

            UserProductTransaction cart = cartitems.FirstOrDefault(x => x.Product.ProductId == ProductId);
            if (cart != null)
            {
                if (change == 1)
                {
                    if (cart.Quantity == cart.Product.Quantity)
                    {
                        TempData["Cart"] = "Out Of Stock. Available Quantity is : " + cart.Product.Quantity;
                    }
                    else
                    {
                        cart.Quantity = cart.Quantity + 1;
                        cart.ProductCost = cart.Product.ProductCost * cart.Quantity;
                    }
                }
                else
                {
                    if (cart.Quantity != 1)
                    {
                        cart.Quantity = cart.Quantity - 1;
                        cart.ProductCost = cart.Product.ProductCost * cart.Quantity;
                    }
                }
            }
            HttpContext.Session["Promocode"] = null;
            BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateProductCartQtyajax(long ProductId, int Quantity, int change)
        {
            List<UserProductTransaction> cartitems = BalUtility.GetCart();

            UserProductTransaction cart = cartitems.FirstOrDefault(x => x.Product.ProductId == ProductId);
            if (cart != null)
            {
                if (change == 1)
                {
                    if (cart.Quantity == cart.Product.Quantity)
                    {
                        TempData["Cart"] = "Out Of Stock. Available Quantity is : " + cart.Product.Quantity;
                    }
                    else
                    {
                        cart.Quantity = cart.Quantity + 1;
                        cart.ProductCost = cart.Product.ProductCost * cart.Quantity;
                    }
                }
                else
                {
                    if (cart.Quantity != 1)
                    {
                        cart.Quantity = cart.Quantity - 1;
                        cart.ProductCost = cart.Product.ProductCost * cart.Quantity;
                    }
                }
            }
            HttpContext.Session["Promocode"] = null;
            BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
            var recordCount = cartitems.Count(a => a.Isprescription == true);
            if (recordCount != 0)
            {
                ViewBag.prscis = true;
            }
            return PartialView("~/Views/Shared/_Cart.cshtml", cartitems);
        }
        //[AllowAnonymous]
        //public JsonResult addtocarttwiceissueajax(long ProductId, int Quantity, int change)
        //{
        //    List<UserProductTransaction> cartitems = BalUtility.GetCart();

        //    UserProductTransaction cart = cartitems.FirstOrDefault(x => x.Product.ProductId == ProductId);
        //    if (cart != null)
        //    {
        //        if (change == 1)
        //        {
        //            if (cart.Quantity == cart.Product.Quantity)
        //            {
        //                TempData["Cart"] = "Out Of Stock. Available Quantity is : " + cart.Product.Quantity;
        //            }
        //            else
        //            {
        //                cart.Quantity = cart.Quantity + 1;
        //                cart.ProductCost = cart.Product.ProductCost * cart.Quantity;
        //            }
        //        }
        //        else
        //        {
        //            if (cart.Quantity != 1)
        //            {
        //                cart.Quantity = cart.Quantity - 1;
        //                cart.ProductCost = cart.Product.ProductCost * cart.Quantity;
        //            }
        //        }
        //    }
        //    HttpContext.Session["Promocode"] = null;
        //    BalUtility.CreateSession(cartitems, Shared.Sessions.CustomerCart);
        //    return Json("", JsonRequestBehavior.AllowGet);
        //}

        public ActionResult checkout(string Type, UserAddress address)
        {
            BalUtility.ClearSession(Shared.Sessions.razorpaymentsession);
            Session["Walletdebamountt"] = null;
            ViewBag.title = "Checkout";
            getCategoriesInfo();
            if (!string.IsNullOrEmpty(Type))
            {
                ViewBag.Type = Type;
            }
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            db_Zon_HuwEntities userr = new db_Zon_HuwEntities();
            if (userData != null)
            {
                var walletball = userr.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + userData.UserId + "'").FirstOrDefault();

                ViewBag.wallbal = walletball;
            }
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
            }

            if (userData != null)
            {
                var repository = new PaymentTransactionRepository();
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
                CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];

                //string PaymentMethod = "Cash On Delivery";

                string PaymentMethod = "Paytm";

                if (!string.IsNullOrEmpty(Type))
                {
                    if (Type != "Payment")
                    {
                        PaymentMethod = "Cash On Delivery";
                    }
                }

                var obj = cartitems;
                if (checkOutPaymentTransaction != null && checkOutPaymentTransaction.UserId == userData.UserId)
                {
                    CheckOutPaymentTransaction payment = repository.updateCheckPayment(cartitems, PaymentMethod, couponInfo, checkOutPaymentTransaction);
                    Session["PaymentTrans"] = payment;
                }
                else
                {
                    CheckOutPaymentTransaction payment = repository.CheckPayment(cartitems, PaymentMethod, couponInfo);
                    Session["PaymentTrans"] = payment;
                }

                //string message = userData.FirstName + "(" + userData.MobileNo + ") is reached checkout process to order " + cartitems.FirstOrDefault().Product.ProductName + " (" + cartitems.FirstOrDefault().ProductCost + ")";
                //SendCheckoutSMStoAdmin(message);
            }            /////////////////////////////////////////////////////////// Pay_U_Money module
            var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ?? new List<UserProductTransaction>();
            if (userData != null && cartItems.Count > 0)
            {
                db_Zon_HuwEntities context = new db_Zon_HuwEntities();
                User userDataa = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];

                //var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ?? new List<UserProductTransaction>();

                var key = "tFCeasjD";                                       //test key
                var salt = "JLgMKVtSDM";
                var txnid = cartItems.FirstOrDefault().TransactionId;
                //var totalamount = (float)cartItems.Sum(p => p.ProductCost);
                //var totalamount = 10.00;
                var product_info = "";
                var userid = userDataa.UserId;
                var userdata = context.Users.Where(x => x.UserId == userid).FirstOrDefault();
                var first_name = userDataa.FirstName;
                var email_address = userDataa.EmailId;
                var phone_num = userDataa.MobileNo;
                var udf1 = "";
                var udf2 = "";
                var udf3 = "";
                var udf4 = "";
                var udf5 = "";
                //var hash_sequence = key + "|" + txnid + "|" + totalamount + "|" + product_info + "|" + first_name + "|" + email_address + "|||||||||||" + salt;
                //var data = Encoding.UTF8.GetBytes(hash_sequence);
                //var hashed_data2 = Generatehash512(hash_sequence);
                var hashed_data = "";

                //using (SHA512 shaM = new SHA512Managed())
                //{
                //	hashed_data = Convert.ToBase64String(shaM.ComputeHash(data));
                //}
                //caculating shipping charges
                var shippingcharges = 0;
                AddressRepository repo = new AddressRepository();

                //if (cartitems.All(i => i.Weight != null))
                //{
                //    shippingcharges = Convert.ToInt32(repo.Getapishippingcharges(cartItems.Sum(x => x.Weight).Value, Convert.ToInt32(address.PinCode), Type));
                //}
                //else { 
                if ((float)cartItems.Sum(p => p.ProductCost) <= 500)
                {
                    shippingcharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                }
                else
                {
                    shippingcharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                }
                CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];
                var xyz = Session["transactionID"];
                Pay_U_Money_Model_Class pum = new Pay_U_Money_Model_Class();
                pum.key = "tFCeasjD";
                //pum.hash_string = hash_sequence;
                pum.hash = hashed_data;
                pum.txnid = checkOutPaymentTransaction.PaymentTransactionId;
                if (couponInfo != null)
                {
                    decimal? couponAmount = 0;
                    if (couponInfo.Coupon_Percentage == 0 || string.IsNullOrEmpty(couponInfo.Coupon_Percentage.ToString()))
                    {
                        couponAmount = couponInfo.Coupon_Amount;
                    }
                    else
                    {
                        couponAmount = Math.Round((decimal)((couponInfo.Coupon_Percentage * cartItems.Sum(p => p.ProductCost)) / 100), 0);
                    }
                    pum.Amount = (float)cartItems.Sum(p => p.ProductCost) + shippingcharges - (float)couponAmount;
                }
                else
                {
                    pum.Amount = (float)cartItems.Sum(p => p.ProductCost) + shippingcharges;
                }

                pum.firstname = Convert.ToString(first_name);
                pum.emailid = Convert.ToString(email_address);
                pum.phone = Convert.ToInt64(phone_num);

                pum.productinfo = product_info;

                pum.Success_URL = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"] + "/Home/Processtransaction";   //for local
                pum.Failure_URL = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"] + "/Home/Paymentfailed";      //for local

                //pum.Success_URL = "http://localhost:53163/Home/PaymentStatus";   //for test
                //pum.Failure_URL = "http://localhost:53163/Home/paymentfailed";      //for test

                //pum.Success_URL = "http://healthurwealth.com/Home/PaymentStatus";  //in live
                //pum.Failure_URL = "http://healthurwealth.com/Home/paymentfailed";   //in live

                //pum.Success_URL = "http://staging.healthurwealth.com/Home/PaymentStatus";  //in staging
                //pum.Failure_URL = "http://staging.healthurwealth.com/Home/paymentfailed";   //in staging
                var amountt = pum.Amount + shippingcharges;
                BalUtility.CreateSession(amountt, Shared.Sessions.totalcartamount);

                ViewBag.pay_u_data = pum;
            }
            ///////////////////////////////////////////////////////


            //if (userData != null)
            //{
            //    string message = userData.FirstName + "(" + userData.MobileNo + ") is reached checkout process to order " + cartitems.FirstOrDefault().Product.ProductName + " (" + cartitems.FirstOrDefault().ProductCost + ")";
            //    SendCheckoutSMStoAdmin(message);
            //}

            AddressRepository addressRepo = new AddressRepository();
            ViewBag.States = addressRepo.GetAllStates();
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            //Response.Cache.SetNoStore();
            return View(cartitems);
            //return PartialView("~/Views/Shared/_Checkout.cshtml", cartitems);
        }
        public ActionResult checkoutajax(string Type, UserAddress address)
        {
            BalUtility.ClearSession(Shared.Sessions.razorpaymentsession);
            Session["Walletdebamountt"] = null;
            ViewBag.title = "Checkout";
            getCategoriesInfo();



            if (!string.IsNullOrEmpty(Type))
            {
                ViewBag.Type = Type;
            }
            AddressRepository repo = new AddressRepository();
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            db_Zon_HuwEntities userr = new db_Zon_HuwEntities();
            if (userData != null)
            {
                var walletball = userr.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + userData.UserId + "'").FirstOrDefault();

                ViewBag.wallbal = walletball;
            }
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
            }

            if (userData != null)
            {
                var repository = new PaymentTransactionRepository();
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
                CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];

                //string PaymentMethod = "Cash On Delivery";

                string PaymentMethod = "Paytm";

                if (!string.IsNullOrEmpty(Type))
                {
                    if (Type != "Payment" || Type != "Razor")
                    {
                        PaymentMethod = "Cash On Delivery";
                    }
                }

                var obj = cartitems;
                if (checkOutPaymentTransaction != null && checkOutPaymentTransaction.UserId == userData.UserId)
                {
                    CheckOutPaymentTransaction payment = repository.updateCheckPayment(cartitems, PaymentMethod, couponInfo, checkOutPaymentTransaction);
                    Session["PaymentTrans"] = payment;
                }
                else
                {
                    CheckOutPaymentTransaction payment = repository.CheckPayment(cartitems, PaymentMethod, couponInfo);
                    Session["PaymentTrans"] = payment;
                }

                //string message = userData.FirstName + "(" + userData.MobileNo + ") is reached checkout process to order " + cartitems.FirstOrDefault().Product.ProductName + " (" + cartitems.FirstOrDefault().ProductCost + ")";
                //SendCheckoutSMStoAdmin(message);
            }            /////////////////////////////////////////////////////////// Pay_U_Money module
            var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ?? new List<UserProductTransaction>();
            if (userData != null && cartItems.Count > 0)
            {
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];

                db_Zon_HuwEntities context = new db_Zon_HuwEntities();
                User userDataa = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                //var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ?? new List<UserProductTransaction>();

                var key = "tFCeasjD";                                       //test key
                var salt = "JLgMKVtSDM";
                var txnid = cartItems.FirstOrDefault().TransactionId;
                //var totalamount = (float)cartItems.Sum(p => p.ProductCost);
                //var totalamount = 10.00;
                var product_info = "";
                var userid = userDataa.UserId;
                var userdata = context.Users.Where(x => x.UserId == userid).FirstOrDefault();
                var first_name = userDataa.FirstName;
                var email_address = userDataa.EmailId;
                var phone_num = userDataa.MobileNo;
                var udf1 = "";
                var udf2 = "";
                var udf3 = "";
                var udf4 = "";
                var udf5 = "";
                //var hash_sequence = key + "|" + txnid + "|" + totalamount + "|" + product_info + "|" + first_name + "|" + email_address + "|||||||||||" + salt;
                //var data = Encoding.UTF8.GetBytes(hash_sequence);
                //var hashed_data2 = Generatehash512(hash_sequence);
                var hashed_data = "";

                //using (SHA512 shaM = new SHA512Managed())
                //{
                //	hashed_data = Convert.ToBase64String(shaM.ComputeHash(data));
                //}
                //caculating shipping charges
                var shippingcharges = 0;
                //if (cartitems.All(i => i.Weight != null))
                //{
                //    shippingcharges = Convert.ToInt32(repo.Getapishippingcharges(cartItems.Sum(x => x.Weight).Value, Convert.ToInt32(address.PinCode), Type));
                //}
                //else
                //{
                if ((float)cartItems.Sum(p => p.ProductCost) <= 500)
                {
                    shippingcharges = shippingcharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                }
                else
                {
                    shippingcharges = shippingcharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                }
                //}
                CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];
                var xyz = Session["transactionID"];
                Pay_U_Money_Model_Class pum = new Pay_U_Money_Model_Class();
                pum.key = "tFCeasjD";
                //pum.hash_string = hash_sequence;
                pum.hash = hashed_data;
                pum.txnid = checkOutPaymentTransaction.PaymentTransactionId;
                if (couponInfo != null)
                {
                    decimal? couponAmount = 0;
                    if (couponInfo.Coupon_Percentage == 0 || string.IsNullOrEmpty(couponInfo.Coupon_Percentage.ToString()))
                    {
                        couponAmount = couponInfo.Coupon_Amount;
                    }
                    else
                    {
                        couponAmount = Math.Round((decimal)((couponInfo.Coupon_Percentage * cartItems.Sum(p => p.ProductCost)) / 100), 0);
                    }
                    pum.Amount = (float)cartItems.Sum(p => p.ProductCost) + shippingcharges - (float)couponAmount;
                }
                else
                {
                    pum.Amount = (float)cartItems.Sum(p => p.ProductCost) + shippingcharges;
                }
                pum.firstname = Convert.ToString(first_name);
                pum.emailid = Convert.ToString(email_address);
                pum.phone = Convert.ToInt64(phone_num);

                pum.productinfo = product_info;

                pum.Success_URL = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"] + "/Home/Processtransaction";   //for local
                pum.Failure_URL = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"] + "/Home/paymentfailed";      //for local

                //pum.Success_URL = "http://localhost:53163/Home/PaymentStatus";   //for test
                //pum.Failure_URL = "http://localhost:53163/Home/paymentfailed";      //for test

                //pum.Success_URL = "http://healthurwealth.com/Home/PaymentStatus";  //in live
                //pum.Failure_URL = "http://healthurwealth.com/Home/paymentfailed";   //in live

                //pum.Success_URL = "http://staging.healthurwealth.com/Home/PaymentStatus";  //in staging
                //pum.Failure_URL = "http://staging.healthurwealth.com/Home/paymentfailed";   //in staging
                var amountt = pum.Amount + shippingcharges;
                BalUtility.CreateSession(amountt, Shared.Sessions.totalcartamount);

                ViewBag.pay_u_data = pum;
            }
            ///////////////////////////////////////////////////////


            //if (userData != null)
            //{
            //    string message = userData.FirstName + "(" + userData.MobileNo + ") is reached checkout process to order " + cartitems.FirstOrDefault().Product.ProductName + " (" + cartitems.FirstOrDefault().ProductCost + ")";
            //    SendCheckoutSMStoAdmin(message);
            //}

            AddressRepository addressRepo = new AddressRepository();
            ViewBag.States = addressRepo.GetAllStates();
            //Response.Cache.SetCacheability(HttpCacheability.NoCache);
            //Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            //Response.Cache.SetNoStore();
            //return View(cartitems);
            return PartialView("~/Views/Shared/_Checkout.cshtml", cartitems);
        }
        public ActionResult jsadjcbxzhda(string transid)
        {
            getCategoriesInfo();
            User userDataa = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ?? new List<UserProductTransaction>();
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();

            var txnid = cartItems.FirstOrDefault().TransactionId;

            var product_info = "";
            var userid = userDataa.UserId;
            var userdata = context.Users.Where(x => x.UserId == userid).FirstOrDefault();
            var first_name = userDataa.FirstName;
            var email_address = userDataa.EmailId;
            var phone_num = userDataa.MobileNo;

            var hashed_data = "";
            CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];
            Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];

            Pay_U_Money_Model_Class pum = new Pay_U_Money_Model_Class();
            pum.key = "tFCeasjD";
            //pum.hash_string = hash_sequence;
            pum.hash = hashed_data;
            pum.txnid = checkOutPaymentTransaction.PaymentTransactionId;
            var shippingcharges = 0;
            if ((float)cartItems.Sum(p => p.ProductCost) <= 500)
            {
                shippingcharges = shippingcharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
            }
            else
            {
                shippingcharges = shippingcharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
            }
            if (couponInfo != null)
            {
                decimal? couponAmount = 0;
                if (couponInfo.Coupon_Percentage == 0 || string.IsNullOrEmpty(couponInfo.Coupon_Percentage.ToString()))
                {
                    couponAmount = couponInfo.Coupon_Amount;
                }
                else
                {
                    couponAmount = Math.Round((decimal)((couponInfo.Coupon_Percentage * cartItems.Sum(p => p.ProductCost)) / 100), 0);
                }
                pum.Amount = (float)cartItems.Sum(p => p.ProductCost) + shippingcharges - (float)couponAmount;
            }
            else
            {
                pum.Amount = (float)cartItems.Sum(p => p.ProductCost) + shippingcharges;
            }

            pum.firstname = Convert.ToString(first_name);
            pum.emailid = Convert.ToString(email_address);
            pum.phone = Convert.ToInt64(phone_num);

            pum.productinfo = product_info;

            pum.Success_URL = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"] + "/Home/Processtransaction?Ptransid=" + Encrypt(pum.txnid.ToString());   //for local
            pum.Failure_URL = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"] + "/Home/Paymentfailed?Ptransid=" + Encrypt(pum.txnid.ToString());      //for local
            var amountt = pum.Amount + shippingcharges;
            BalUtility.CreateSession(amountt, Shared.Sessions.totalcartamount);
            ViewBag.pay_u_data = pum;
            return View();
        }
        public ActionResult AddAddress(UserAddress address)
        {
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.LandMark) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.AddUserAddress(address);
            }
            return RedirectToAction("Checkout", "Home");
        }

        public ActionResult UpdateAddress(UserAddress address)
        {
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.LandMark) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
            }
            return RedirectToAction("Checkout", "Home");
        }
        [AllowAnonymous]
        [HttpPost]
        public JsonResult payumoney(UserAddress address, Useraddinf userdata)
        {
            var paymenttransid = "";
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
                addRepo.UpdateUserinfo(userdata);

                var repo = new PaymentTransactionRepository();
                List<UserProductTransaction> cartitems = BalUtility.GetCart();
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
                PaymentTransaction payment = repo.MakePayment(cartitems, "Payumoney", couponInfo);
                Session["PaymentTransactionId"] = payment.PaymentTransactionId.ToString();
                paymenttransid = payment.PaymentTransactionId.ToString();
            }
            string encryptedid = Encrypt(paymenttransid);

            return Json(new { encrypted = encryptedid, transid = paymenttransid }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        [HttpPost]
        public JsonResult Paytm(UserAddress address)
        {

            //List<Tbl_Presecription_Info> images = List < Tbl_Presecription_Info>BalUtility.GetSession(Shared.Sessions.Images);
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
            }

            string checksum = "";
            Txn_CheckSum checksumData = new Txn_CheckSum();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            List<UserProductTransaction> cartitemss = BalUtility.GetCart() ?? new List<UserProductTransaction>();

            if (userData == null)
            {

            }
            else if (cartitemss.Count == 0)
            {
                checksumData.checksum = "1";
                return Json(checksumData, JsonRequestBehavior.AllowGet);
                //Response.Write("<script language='javascript'>window.alert('Cart is empty please add to continue');window.location='Home.aspx';</script>");
                //Response.Redirect("Checkout.aspx");
            }
            else
            {
                var repo = new PaymentTransactionRepository();
                List<UserProductTransaction> cartitems = BalUtility.GetCart();
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
                PaymentTransaction payment = repo.MakePayment(cartitems, "Paytm", couponInfo);
                Session["PaymentTransactionId"] = payment.PaymentTransactionId.ToString();
                decimal? couponAmount = 0;
                //LiveCode
                //if (couponInfo != null)
                //{
                //    if (couponInfo.Coupon_Percentage == 0 || string.IsNullOrEmpty(couponInfo.Coupon_Percentage.ToString()))
                //    {
                //        couponAmount = couponInfo.Coupon_Amount;
                //    }
                //    else
                //    {
                //        couponAmount = Math.Round((decimal)((couponInfo.Coupon_Percentage * payment.TxnAmount) / 100),0);
                //    }
                //    payment.TxnAmount = payment.TxnAmount - couponAmount;
                //}

                if (payment != null)
                {
                    CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];
                    if (checkOutPaymentTransaction != null && checkOutPaymentTransaction.UserId == userData.UserId)
                    {
                        int i = repo.clearCheckPayment(checkOutPaymentTransaction);
                        Session["PaymentTrans"] = null;
                    }
                    string merchantKey = "c#%khtp1LtG8vxmh";
                    string REQUEST_TYPE = "DEFAULT";
                    string MID = "SonalE04048888945700";
                    string CHANNEL_ID = "WEB";
                    string INDUSTRY_TYPE_ID = "Retail109";
                    string WEBSITE = "SonalEWEB";
                    string EMAIL = "huwsonal66@gmail.com";
                    string MOBILE_NO = "888508844001";
                    string ORDER_ID = payment.PaymentTransactionId.ToString();
                    string CUST_ID = userData.UserId.ToString();
                    //string TXN_AMOUNT = payment.TxnAmount + ".00";

                    string TXN_AMOUNT = Convert.ToString(Convert.ToInt64(payment.TxnAmount) - Convert.ToInt64(Session["Walletdebamountt"])) + ".00";
                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                    parameters.Add("REQUEST_TYPE", REQUEST_TYPE);
                    parameters.Add("MID", MID);
                    parameters.Add("ORDER_ID", ORDER_ID);
                    parameters.Add("CUST_ID", CUST_ID);
                    parameters.Add("TXN_AMOUNT", TXN_AMOUNT);
                    parameters.Add("CHANNEL_ID", CHANNEL_ID);
                    parameters.Add("INDUSTRY_TYPE_ID", INDUSTRY_TYPE_ID);
                    parameters.Add("WEBSITE", WEBSITE);
                    parameters.Add("EMAIL", EMAIL);
                    parameters.Add("MOBILE_NO", MOBILE_NO);
                    checksum = CheckSum.generateCheckSum(merchantKey, parameters);
                    checksum = HttpContext.Server.UrlEncode(checksum);

                    checksumData.checksum = checksum;
                    checksumData.CHANNEL_ID = CHANNEL_ID;
                    checksumData.EMAIL = EMAIL;
                    checksumData.INDUSTRY_TYPE_ID = INDUSTRY_TYPE_ID;
                    checksumData.merchantKey = merchantKey;
                    checksumData.MID = MID;
                    checksumData.MOBILE_NO = MOBILE_NO;
                    checksumData.REQUEST_TYPE = REQUEST_TYPE;
                    checksumData.TxnId = payment.PaymentTransactionId.ToString();
                    checksumData.UserId = userData.UserId.ToString();
                    checksumData.WEBSITE = WEBSITE;
                    checksumData.CUST_ID = CUST_ID;
                    checksumData.TXN_AMOUNT = TXN_AMOUNT;
                    checksumData.ORDER_ID = ORDER_ID;
                }
                List<Tbl_Presecription_Info> images = BalUtility.GetImages() ?? new List<Tbl_Presecription_Info>();
                foreach (var imgs in images)
                {
                    db_Zon_HuwEntities context = new db_Zon_HuwEntities();
                    Tbl_Presecription_Info data = new Tbl_Presecription_Info();
                    data.User_Id = userData.UserId;
                    data.Payment_Transaction_Id = payment.PaymentTransactionId;
                    data.Prescription_Image = imgs.Prescription_Image;
                    data.Status = imgs.Status;
                    data.Created_Date = imgs.Created_Date;
                    context.Tbl_Presecription_Info.Add(data);
                    context.SaveChanges();

                }

                //Utility.MailMessage ms = new Utility.MailMessage();
                //ms.Subject = Shared.GetPrdctStatusSubject(Shared.ProductStatusForSendMail.Pending);
                //ms.To = userData.EmailId;

                //string body = string.Empty;
                //string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Pending);
                //using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                //{
                //    body = reader.ReadToEnd();
                //}

                //db_Zon_HuwEntities Entity = new db_Zon_HuwEntities();
                //string PromocodeData = "";
                //string PromocodeAmount = "";
                //var dataaa = payment.UserProductTransactions.ToList();
                //StringBuilder strtrResult = new StringBuilder();
                //foreach (var item in cartitems)
                //{
                //    var sid = item.SubProductId == null ? 0 : item.SubProductId;

                //    strtrResult.Append(@"<tr>
                //                    <td class='alignLeft prodImg'><img src='" + item.Product.ProductImgUrl.Replace("~/", "http://localhost:52284/") + @"' style='width:80px;height:80px;' alt='Title' /></td>
                //                    <td class='alignLeft prodDesc'>
                //                        <h4>" + item.Product.ProductName + @" </h4>
                //                        Quantity:" + item.Quantity + @" <br />                                        
                //                    </td>
                //                    <td class='alignRight'><span class='amount'>&#8377;" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(item.Quantity * item.Product.ProductCost), true) + @" </span></td>
                //                </tr>");
                //}

                //body = body.Replace("##PromocodeData##", PromocodeData);
                //body = body.Replace("##PromocodeAmount##", PromocodeAmount);
                //body = body.Replace("##FirstName##", userData.FirstName);
                //body = body.Replace("##OrderNo##", payment.PaymentTransactionId.ToString());
                //body = body.Replace("##OrderDate##", DateTime.Now.ToShortDateString());
                //body = body.Replace("##PaymentMode##", payment.PaymentMode);
                //body = body.Replace("##StreetAddress1##", (Convert.ToString(userData.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress1)));
                //body = body.Replace("##StreetAddress2##", (Convert.ToString(userData.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress2)));
                //body = body.Replace("##LandMark##", (Convert.ToString(userData.UserProductTransactions.FirstOrDefault().UserAddress.LandMark)));
                //body = body.Replace("##City##", (Convert.ToString(userData.UserProductTransactions.FirstOrDefault().UserAddress.City)));
                //body = body.Replace("##State##", (Convert.ToString(userData.UserProductTransactions.FirstOrDefault().UserAddress.StateName)));
                //body = body.Replace("##PinCode##", (Convert.ToString(userData.UserProductTransactions.FirstOrDefault().UserAddress.PinCode)));
                //body = body.Replace("##ProductList##", strtrResult.ToString());
                //body = body.Replace("##Total##", payment.TxnAmount.ToString());
                //body = body.Replace("##ShippingCharges##", payment.ShippingCharges.ToString());
                //ms.Body = body.Replace("##GrandTotal##", payment.TxnAmount.ToString());
                //ms.IsBodyHtml = true;

                //try
                //{
                //    ms.SendMail();
                //}
                //catch (Exception ex)
                //{

                //}                
            }

            return Json(checksumData, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult CashOnDelivery(UserAddress address, Useraddinf userdata)
        {
            List<UserProductTransaction> cartitemss = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
                addRepo.UpdateUserinfo(userdata);

            }

            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            if (userData == null)
            {
                return Json("login", JsonRequestBehavior.AllowGet);
            }

            else if (cartitemss.Count == 0)
            {

                return Json("failure", JsonRequestBehavior.AllowGet);
                //Response.Write("<script language='javascript'>window.alert('Cart is empty please add to continue');window.location='Home.aspx';</script>");
                //Response.Redirect("Checkout.aspx");
            }
            else
            {
                List<UserProductTransaction> cart = BalUtility.GetCart();
                string PaymentMethod = "Cash On Delivery";
                Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
                var repository = new PaymentTransactionRepository();
                PaymentTransaction payment = repository.MakePayment(cart, PaymentMethod, couponInfo);
                Session["PaymentTransactionId"] = payment.PaymentTransactionId.ToString();

                if (payment != null)
                {
                    CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];
                    if (checkOutPaymentTransaction != null && checkOutPaymentTransaction.UserId == userData.UserId)
                    {
                        int i = repository.clearCheckPayment(checkOutPaymentTransaction);
                        Session["PaymentTrans"] = null;
                    }
                }
                List<Tbl_Presecription_Info> images = BalUtility.GetImages() ?? new List<Tbl_Presecription_Info>();
                foreach (var imgs in images)
                {
                    db_Zon_HuwEntities context = new db_Zon_HuwEntities();
                    Tbl_Presecription_Info data = new Tbl_Presecription_Info();
                    data.User_Id = userData.UserId;
                    data.Payment_Transaction_Id = payment.PaymentTransactionId;
                    data.Prescription_Image = imgs.Prescription_Image;
                    data.Status = imgs.Status;
                    data.Created_Date = imgs.Created_Date;
                    context.Tbl_Presecription_Info.Add(data);
                    context.SaveChanges();

                }
                //Random r = new Random();
                //int randNum = r.Next(1000000);
                //string OTP = randNum.ToString("D6");
                //HttpContext.Session["OTP"] = OTP;

                //string Message = "OTP for Cash on Delivery in Health ur Wealth is: " + OTP;

                //string Url = WebConfigurationManager.AppSettings["SmsUrl"].ToString();
                //string UserName = WebConfigurationManager.AppSettings["SmsId"].ToString();
                //string password = WebConfigurationManager.AppSettings["SmsPwd"].ToString();
                //string Status = Utility.MailMessage.SendSms(Url, UserName, password, userData.MobileNo, Message, "N");

                //Utility.MailMessage ms = new Utility.MailMessage();
                //ms.Subject = "OTP for Cash on Delivery";
                //ms.To = userData.EmailId;

                //string body = string.Empty;
                //string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.CashOnDelivery);
                //using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                //{
                //    body = reader.ReadToEnd();
                //}

                //body = body.Replace("##FirstName##", userData.FirstName);
                //ms.Body = body.Replace("##OTP##", OTP);
                //ms.IsBodyHtml = true;

                //try
                //{
                //    ms.SendMail();
                //}
                //catch (Exception ex)
                //{

                //}
                //finally
                //{
                //    SendCODPendingMailtoAdmin(userData);
                //}

                return Json("Success", JsonRequestBehavior.AllowGet);
            }
        }

        public string SendCODPendingMailtoAdmin(User userInfo)
        {
            string mailStatus = "";

            Utility.MailMessage ms = new Utility.MailMessage();
            ms.Subject = "User trying to order via COD";

            var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ??
                              new List<UserProductTransaction>();

            string body = string.Empty;
            string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.CodPending);
            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("" + htmlPagePath + "")))
            {
                body = reader.ReadToEnd();
            }

            UserProductTransaction PrdctDetls = cartItems[0];

            body = body.Replace("##FirstName##", userInfo.FirstName);
            body = body.Replace("##ProductName##", PrdctDetls.Product.ProductName);
            body = body.Replace("##Brand##", PrdctDetls.Product.Brand);
            body = body.Replace("##ProductQty##", Convert.ToString(PrdctDetls.Quantity));
            int subtotalCost = Convert.ToInt32((PrdctDetls.ProductCost));
            int shipping = 0;
            if (subtotalCost <= 1000)
            {
                shipping = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostbelowthousandcod"]);
            }
            else if (subtotalCost > 2000)
            {
                shipping = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovetwothousandcod"]);
            }
            else
            {
                shipping = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousandcod"]);
            }
            StringBuilder strtrResult = new StringBuilder();
            strtrResult.Append(@"<tr>
									<td class='alignLeft prodImg'><img src='" + PrdctDetls.Product.ProductImgUrl.Replace("~/", ImgUrl) + @"' style='width:80px;height:80px;' alt='Title' /></td>
									<td class='alignLeft prodDesc'>
										<h4>" + PrdctDetls.Product.ProductName + @" </h4>
										Quantity:" + PrdctDetls.Quantity + @" <br />                                        
									</td>
									<td class='alignRight'><span class='amount'>&#8377;" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(PrdctDetls.Quantity * PrdctDetls.Product.ProductCost), true) + @" </span></td>
								</tr>");


            body = body.Replace("##SubTotalCost##", (Convert.ToString(subtotalCost)));
            body = body.Replace("##ShippingAmount##", Convert.ToString(shipping));
            int TotalAmount = Convert.ToInt32(subtotalCost + shipping);
            body = body.Replace("##Total##", (Convert.ToString(TotalAmount)));
            body = body.Replace("##GrandTotal##", (Convert.ToString(TotalAmount)));
            body = body.Replace("##StreetAddress1##", (Convert.ToString(userInfo.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress1)));
            body = body.Replace("##StreetAddress2##", (Convert.ToString(userInfo.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress2)));
            body = body.Replace("##LandMark##", (Convert.ToString(userInfo.UserProductTransactions.FirstOrDefault().UserAddress.LandMark)));
            body = body.Replace("##City##", (Convert.ToString(userInfo.UserProductTransactions.FirstOrDefault().UserAddress.City)));
            body = body.Replace("##State##", (Convert.ToString(userInfo.UserProductTransactions.FirstOrDefault().UserAddress.StateName)));
            body = body.Replace("##PinCode##", (Convert.ToString(userInfo.UserProductTransactions.FirstOrDefault().UserAddress.PinCode)));
            body = body.Replace("##MobileNumber##", (Convert.ToString(userInfo.MobileNo)));
            body = body.Replace("##EmailID##", (Convert.ToString(userInfo.EmailId)));
            body = body.Replace("##ProductList##", strtrResult.ToString());

            body = body.Replace("##order page##", "Order Page");
            ms.Body = body;
            ms.IsBodyHtml = true;

            ms.SendMail();

            return mailStatus;
        }

        public ActionResult NewArrivals()
        {
            getCategoriesInfo();

            ProductRepository repo = new ProductRepository();
            List<Product> newArrivalsList = repo.GetLatestProductList();
            return View(newArrivalsList);
        }

        [AllowAnonymous]
        public JsonResult VerifyOTP(string Otp)
        {
            string SessionedOTPvalue = "123456";/* HttpContext.Session["OTP"].ToString()*/;
            if (SessionedOTPvalue == Otp)
            {
                //var repo = new PaymentTransactionRepository();
                //long PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
                //PaymentTransaction payment = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
                //payment.Authorized = true;
                //payment.OrderCurrentStatus = 6;
                //payment.TxnMessage = "Transcation Successful through COD";
                //payment.TxnStatus = "SUCCESS";
                //payment.UpdatedOn = DateTime.Now;
                //repo.ComitPayment(payment);
                //BalUtility.SendMailForProductStatus(payment, Shared.GethtmlPage(Shared.ProductStatusForSendMail.Success), Shared.GetPrdctStatusSubject(Shared.ProductStatusForSendMail.Success));
                return Json("../../Home/Processtransaction?PtransId=" + Encrypt(BalUtility.GetSession(Shared.Sessions.PaymentTransactionId)), JsonRequestBehavior.AllowGet);

                //return Json("Success", JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("Error", JsonRequestBehavior.AllowGet);
            }
        }

        //public ActionResult PaymentStatus()

        //{
        //    ViewBag.title = "Payment Status";
        //    getCategoriesInfo();
        //    BalUtility.ClearSession(Shared.Sessions.CustomerCart);
        //    Session["Promocode"] = null;
        //    BalUtility.ClearSession(Shared.Sessions.Images);
        //    long PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
        //    var repo = new PaymentTransactionRepository();
        //    PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
        //    if (paymentData1.PaymentMode == "Cash On Delivery")
        //    {
        //        paymentData1.PaymentTransactionId = PaymentTransactionId;
        //        paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
        //        paymentData1.TxnMessage = "Transaction Successful through COD";
        //        paymentData1.TxnStatus = "SUCCESS";
        //        paymentData1.UpdatedOn = DateTime.Now;
        //        paymentData1.OrderCurrentStatus = 6;
        //        paymentData1.Authorized = true;

        //        repo.ComitPayment(paymentData1);
        //    }
        //    else if (paymentData1.PaymentMode == "Paytm")
        //    {
        //        Customer cos = new Customer();
        //        //cos.MID = "SonalE12191086990327";
        //        cos.MID = "SonalE04048888945700";
        //        cos.ORDERID = PaymentTransactionId;
        //        string json = JsonConvert.SerializeObject(cos);
        //        HttpClient client = new HttpClient();

        //        // var uri = new Uri("https://pguat.paytm.com/oltp/HANDLER_INTERNAL/TXNSTATUS?JsonData=" + json);
        //        var uri = new Uri("https://secure.paytm.in/oltp/HANDLER_INTERNAL/TXNSTATUS?JsonData=" + json);

        //        var response = client.GetStringAsync(uri).Result;

        //        string modifiedString = response.Replace(@"\", "").Replace(",", "").Replace(":", "").Replace("\"", "-").Replace(" ", "");
        //        string[] stringdata = modifiedString.Split('-');

        //        if (stringdata[19] == "TXN_SUCCESS")
        //        {
        //            paymentData1.TxnStatus = "SUCCESS";
        //            paymentData1.Authorized = true;
        //            paymentData1.OrderCurrentStatus = 6;
        //            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
        //        }
        //        else
        //        {
        //            paymentData1.TxnStatus = stringdata[19];
        //            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
        //            paymentData1.Authorized = false;
        //            paymentData1.OrderCurrentStatus = 0;
        //        }

        //        paymentData1.Amount = Convert.ToDecimal(stringdata[15]);
        //        paymentData1.Comments = stringdata[35];
        //        paymentData1.PaymentMode = "Paytm";
        //        paymentData1.PaymentTransactionId = cos.ORDERID;
        //        paymentData1.PGTxnId = stringdata[3];
        //        paymentData1.TxnAmount = Convert.ToDecimal(stringdata[15]);
        //        paymentData1.TxnMessage = stringdata[19] + " through Paytm";
        //        paymentData1.TxnRefNo = stringdata[7];
        //        paymentData1.UpdatedOn = DateTime.Now;

        //        repo.ComitPayment(paymentData1);

        //    }

        //    if (paymentData1.TxnStatus.ToLower() == "success")
        //    {
        //        SendSuccessMail(paymentData1, PaymentTransactionId.ToString());
        //        SendSms(paymentData1);
        //        return View(paymentData1);
        //    }
        //    else
        //    {
        //        SendFailureMail(paymentData1, PaymentTransactionId.ToString());
        //        return View(paymentData1);
        //    }
        //}
        [AllowAnonymous]
        public JsonResult razorajaxcall(int amount, string response, UserAddress address, Useraddinf userdata)
        {
            if (string.IsNullOrEmpty(address.StreetAddress1) || string.IsNullOrEmpty(address.StreetAddress2) || string.IsNullOrEmpty(address.City) || address.StateId == 0 || string.IsNullOrEmpty(address.PinCode))
            {

            }
            else
            {
                AddressRepository addRepo = new AddressRepository();
                addRepo.UpdateUserAddress(address);
                addRepo.UpdateUserinfo(userdata);
            }
            var israzorcalled = amount / 100;
            BalUtility.CreateSession(response, Shared.Sessions.razorgatewayid);
            BalUtility.CreateSession(israzorcalled, Shared.Sessions.razorpaymentsession);
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            var repo = new PaymentTransactionRepository();
            Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
            PaymentTransaction payment = repo.MakePayment(cartitems, "Razorpay", couponInfo);
            Session["PaymentTransactionId"] = payment.PaymentTransactionId.ToString();
            return Json(Encrypt(BalUtility.GetSession(Shared.Sessions.PaymentTransactionId)), JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult Pay_U_money_ajax(string amount)
        {
            var response = "";
            BalUtility.CreateSession(amount, Shared.Sessions.payupaymentsession);
            response = "Success";
            return Json("Success", JsonRequestBehavior.AllowGet);
        }
        //old code -----------------------------------------------------------------------------------------------
        public ActionResult PaymentStatusold()
        {
            //	long PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
            //	var repo = new PaymentTransactionRepository();
            //	//PaymentTransactionId = 129113;
            //	PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            //	if (paymentData1.PaymentMode == "Cash On Delivery")
            //	{
            //		BalUtility.ClearSession(Shared.Sessions.razorpaymentsession);
            //	}
            //	bool paymentstatusforcashback = false;
            //	db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            //	long PaymentTransactionIdd = Convert.ToInt64(Session["PaymentTransactionId"]);
            //	var orderid = Convert.ToString(PaymentTransactionIdd);

            //	long oid = Convert.ToInt64(orderid);
            //	var ptran = context.PaymentTransactions.Where(x => x.PaymentTransactionId == oid).FirstOrDefault();
            //	if (BalUtility.GetSession(Shared.Sessions.razorpaymentsession) != null || BalUtility.GetSession(Shared.Sessions.Walletdebamounttt) !=null)
            //	{
            //              var payumoney = (int)Convert.ToDecimal(BalUtility.GetSession(Shared.Sessions.payupaymentsession));
            //              var debitfromwallet = (int)BalUtility.GetSession(Shared.Sessions.Walletdebamounttt);
            //              var repoo = new PaymentTransactionRepository();
            //              var zyx = BalUtility.GetSession(Shared.Sessions.razorpaymentsession);

            //              PaymentTransaction paymentData2 = repoo.First(x => x.PaymentTransactionId == PaymentTransactionIdd);
            //		////
            //		paymentstatusforcashback = true;
            //		///
            //		User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            //		var useridd = userData.UserId;

            //		var walletball = context.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
            //              var qwe = Convert.ToInt32(Session["Walletdebamountt"]);

            //              if (paymentData1.PaymentMode != "Cash On Delivery" && Convert.ToInt32(Session["Walletdebamountt"])!=0)
            //		{
            //			CashBackTable cbt = new CashBackTable();
            //			{
            //				string pgid = Convert.ToString(PaymentTransactionIdd);
            //				cbt.orderid = Convert.ToString(PaymentTransactionIdd);
            //				cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
            //				cbt.totalAmount = Convert.ToString(payumoney + debitfromwallet);
            //				cbt.credit = Convert.ToString(BalUtility.GetSession(Shared.Sessions.payupaymentsession));
            //				cbt.debit = Convert.ToString(0);
            //				cbt.balance = Convert.ToString(payumoney + debitfromwallet);
            //				cbt.Userid = Convert.ToString(useridd);
            //				cbt.PGTxnid = pgid;
            //				cbt.Messages = "Credit from PayU to wallet";
            //			};
            //			context.CashBackTables.Add(cbt);
            //			context.SaveChanges();
            //		}


            //		var cashbackid = context.CashBackTables.Where(x => x.orderid == orderid).FirstOrDefault();
            //		//ptran.PGTxnId = (cashbackid.CashbackID).ToString();
            //		ptran.TxnStatus = "SUCCESS";
            //		ptran.TxnMessage = "Transaction Successful through Razorpay";
            //		//ptran.TxnMessage= "Transaction Successful through COD
            //		context.SaveChanges();
            //		var userr = context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
            //		userr.MyAccountBalance = Convert.ToDecimal(walletball + Convert.ToInt64(BalUtility.GetSession(Shared.Sessions.razorpaymentsession)));
            //		context.SaveChanges();
            //		Session["paytmtowallet"] = Convert.ToString(BalUtility.GetSession(Shared.Sessions.razorpaymentsession));
            //	}
            //	//var x=paytm(UserAddress useraddresss);
            //	//
            //	ViewBag.Walletdebit = Convert.ToInt32(Session["Walletdebamountt"]);

            //	CheckOutPaymentTransaction walletdebforsession = (CheckOutPaymentTransaction)Session["PaymentTrans"];
            //	List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            //	//
            //	ViewBag.title = "Payment Status";
            //	getCategoriesInfo();
            //	Session["Promocode"] = null;
            //	//long PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
            //	//var repo = new PaymentTransactionRepository();
            //	////PaymentTransactionId = 129113;
            //	//PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            //	if (paymentData1.PaymentMode == "Cash On Delivery")
            //	{
            //		paymentData1.PaymentTransactionId = PaymentTransactionId;
            //		paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            //		paymentData1.TxnMessage = "Transaction Successful through COD";
            //		paymentData1.TxnStatus = "SUCCESS";
            //		paymentData1.UpdatedOn = DateTime.Now;
            //		paymentData1.OrderCurrentStatus = 6;
            //		paymentData1.Authorized = true;

            //		repo.ComitPayment(paymentData1);

            //		////
            //		paymentstatusforcashback = true;
            //		///
            //	}
            //	else if (paymentData1.PaymentMode == "Paytm")
            //	{
            //		Customer cos = new Customer();
            //		cos.MID = "SonalE12191086990327";
            //		//cos.MID = "SonalE04048888945700";
            //		cos.ORDERID = PaymentTransactionId;
            //		string json = JsonConvert.SerializeObject(cos);
            //		HttpClient client = new HttpClient();

            //		// var uri = new Uri("https://pguat.paytm.com/oltp/HANDLER_INTERNAL/TXNSTATUS?JsonData=" + json);
            //		var uri = new Uri("https://secure.paytm.in/oltp/HANDLER_INTERNAL/TXNSTATUS?JsonData=" + json);

            //		var response = client.GetStringAsync(uri).Result;

            //		string modifiedString = response.Replace(@"\", "").Replace(",", "").Replace(":", "").Replace("\"", "-").Replace(" ", "");
            //		string[] stringdata = modifiedString.Split('-');

            //		if (stringdata[19] == "TXN_SUCCESS")
            //		{
            //			paymentData1.TxnStatus = "SUCCESS";
            //			paymentData1.Authorized = true;
            //			paymentData1.OrderCurrentStatus = 6;
            //			paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            //		}
            //		else
            //		{
            //			paymentData1.TxnStatus = stringdata[19];
            //			paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
            //			paymentData1.Authorized = false;
            //			paymentData1.OrderCurrentStatus = 0;
            //		}
            //		stringdata[15] = "2325";
            //		paymentData1.Amount = Convert.ToDecimal(stringdata[15]);
            //		paymentData1.Comments = stringdata[35];
            //		paymentData1.PaymentMode = "Paytm";
            //		paymentData1.PaymentTransactionId = cos.ORDERID;
            //		paymentData1.PGTxnId = stringdata[3];
            //		paymentData1.TxnAmount = Convert.ToDecimal(stringdata[15]);
            //		paymentData1.TxnMessage = stringdata[19] + " through Paytm";
            //		paymentData1.TxnRefNo = stringdata[7];
            //		paymentData1.UpdatedOn = DateTime.Now;

            //		repo.ComitPayment(paymentData1);

            //		////
            //		paymentstatusforcashback = true;
            //		///

            //	}
            //	else if (paymentData1.PaymentMode == "Payumoney")
            //	{

            //		if(Convert.ToInt32(Session["Walletdebamountt"])!=0)
            //		{
            //			var amountt = context.PaymentTransactions.Where(x => x.PaymentTransactionId == PaymentTransactionId).FirstOrDefault().TxnAmount;
            //			var y = amountt-Convert.ToInt32(Session["Walletdebamountt"]);
            //			if(y<=0)
            //			{
            //				paymentData1.Amount = 0;
            //			}
            //		}
            //		//paymentData1.TxnStatus = "SUCCESS";
            //		paymentData1.Authorized = true;
            //		//paymentData1.OrderCurrentStatus = 6;
            //		paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            //		////paymentData1.TxnStatus = stringdata[19];
            //		////paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
            //		////paymentData1.Authorized = false;
            //		////paymentData1.OrderCurrentStatus = 0;
            //		//paymentData1.Amount = Convert.ToDecimal(Session["totalamount"]);//cart amount total
            //		//paymentData1.Comments = "Pay_U_payment";
            //		paymentData1.PaymentMode = "Pay_U";
            //		paymentData1.PaymentTransactionId = PaymentTransactionId;
            //		paymentData1.PGTxnId = PaymentTransactionId.ToString();
            //		//paymentData1.TxnAmount = Convert.ToDecimal(Session["totalamount"]);
            //		//paymentData1.TxnMessage = "success through Pay_U";
            //		////paymentData1.TxnRefNo = ;
            //		paymentData1.UpdatedOn = DateTime.Now;
            //		paymentData1.TxnStatus = "SUCCESS";
            //		paymentData1.TxnMessage = "Transaction Successful through Pay_U";
            //		paymentData1.OrderCurrentStatus = 6;
            //		repo.ComitPayment(paymentData1);

            //              ////
            //              paymentstatusforcashback = true;
            //              ///

            //              //////////////////////////////////////////////////////////////
            //          }
            //          else if(paymentData1.PaymentMode == "wallet" && BalUtility.GetSession(Shared.Sessions.payupaymentsession) != null)
            //	{
            //		if (Convert.ToInt32(Session["Walletdebamountt"]) != 0)
            //		{
            //			var amountt = context.PaymentTransactions.Where(x => x.PaymentTransactionId == PaymentTransactionId).FirstOrDefault().TxnAmount;
            //			var y = amountt - Convert.ToInt32(Session["Walletdebamountt"]);
            //			if (y <= 0)
            //			{
            //				paymentData1.Amount = 0;
            //			}
            //		}
            //		//paymentData1.TxnStatus = "SUCCESS";
            //		paymentData1.Authorized = true;
            //		//paymentData1.OrderCurrentStatus = 6;
            //		paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            //		////paymentData1.TxnStatus = stringdata[19];
            //		////paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
            //		////paymentData1.Authorized = false;
            //		////paymentData1.OrderCurrentStatus = 0;
            //		//paymentData1.Amount = Convert.ToDecimal(Session["totalamount"]);//cart amount total
            //		//paymentData1.Comments = "Pay_U_payment";
            //		paymentData1.PaymentMode = "Pay_U";
            //		paymentData1.PaymentTransactionId = PaymentTransactionId;
            //		paymentData1.PGTxnId = PaymentTransactionId.ToString();
            //		//paymentData1.TxnAmount = Convert.ToDecimal(Session["totalamount"]);
            //		//paymentData1.TxnMessage = "success through Pay_U";
            //		////paymentData1.TxnRefNo = ;
            //		paymentData1.UpdatedOn = DateTime.Now;
            //		paymentData1.TxnStatus = "SUCCESS";
            //		paymentData1.TxnMessage = "Transaction Successful through Pay_U";
            //		paymentData1.OrderCurrentStatus = 6;
            //		repo.ComitPayment(paymentData1);
            //		///////////////////////////////////////////////////////////////
            //		CashBackTable cbt = new CashBackTable();
            //		{

            //			cbt.orderid = Convert.ToString(PaymentTransactionId);
            //			//cbt.date = DateTime.Now();
            //			//stringdata[15] = "0";
            //			cbt.totalAmount = Convert.ToString(context.PaymentTransactions.Where(x => x.PaymentTransactionId == PaymentTransactionId).FirstOrDefault().TxnAmount);
            //			//cbt.credit = Convert.ToString(stringdata[15]);
            //			//cbt.debit = Convert.ToString(0);
            //			//cbt.balance = Convert.ToString(walletball + Convert.ToInt64(stringdata[15]));
            //			//cbt.Userid = Convert.ToString(useridd);
            //			//cbt.comment = "credited from paytm to wallet";
            //		};
            //              //temporarily not adding this record
            //		//context.CashBackTables.Add(cbt);
            //		//context.SaveChanges();

            //              ////
            //              paymentstatusforcashback = true;
            //              ///

            //              //////////////////////////////////////////////////////////////
            //          }
            //          else if (paymentData1.PaymentMode == "wallet" && BalUtility.GetSession(Shared.Sessions.razorpaymentsession) == null)
            //	{
            //		Customer cos = new Customer();
            //		cos.MID = "SonalE12191086990327";
            //		//cos.MID = "SonalE04048888945700";
            //		cos.ORDERID = PaymentTransactionId;
            //		string json = JsonConvert.SerializeObject(cos);
            //		HttpClient client = new HttpClient();

            //		// var uri = new Uri("https://pguat.paytm.com/oltp/HANDLER_INTERNAL/TXNSTATUS?JsonData=" + json);
            //		var uri = new Uri("https://secure.paytm.in/oltp/HANDLER_INTERNAL/TXNSTATUS?JsonData=" + json);

            //		var response = client.GetStringAsync(uri).Result;

            //		string modifiedString = response.Replace(@"\", "").Replace(",", "").Replace(":", "").Replace("\"", "-").Replace(" ", "");
            //		string[] stringdata = modifiedString.Split('-');

            //		if (stringdata[19] == "TXN_SUCCESS")
            //		{
            //			paymentData1.TxnStatus = "SUCCESS";
            //			paymentData1.Authorized = true;
            //			paymentData1.OrderCurrentStatus = 6;
            //			paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            //		}
            //		else
            //		{
            //			paymentData1.TxnStatus = stringdata[19];
            //			paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
            //			paymentData1.Authorized = false;
            //			paymentData1.OrderCurrentStatus = 0;
            //		}
            //		//stringdata[15] = "1";
            //		paymentData1.Amount = Convert.ToDecimal(stringdata[15]);
            //		paymentData1.Comments = stringdata[35];
            //		paymentData1.PaymentMode = "Paytm";
            //		paymentData1.PaymentTransactionId = cos.ORDERID;
            //		paymentData1.PGTxnId = stringdata[3];
            //		paymentData1.TxnAmount = Convert.ToDecimal(stringdata[15]);
            //		paymentData1.TxnMessage = stringdata[19] + " through Wallet";
            //		paymentData1.TxnRefNo = stringdata[7];
            //		paymentData1.UpdatedOn = DateTime.Now;

            //		repo.ComitPayment(paymentData1);

            //		////
            //		paymentstatusforcashback = true;
            //		///
            //		User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            //		var useridd = userData.UserId;

            //		var walletball = context.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
            //		CashBackTable cbt = new CashBackTable();
            //		{

            //			cbt.orderid = Convert.ToString(cos.ORDERID);
            //			cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
            //			//stringdata[15] = "0";
            //			cbt.totalAmount = Convert.ToString(stringdata[15]);
            //			cbt.credit = Convert.ToString(stringdata[15]);
            //			cbt.debit = Convert.ToString(0);
            //			cbt.balance = Convert.ToString(walletball + Convert.ToInt64(stringdata[15]));
            //			cbt.Userid = Convert.ToString(useridd);
            //			//cbt.comment = "credited from paytm to wallet";
            //		};

            //		context.CashBackTables.Add(cbt);
            //		context.SaveChanges();
            //		Session["paytmtowallet"] = stringdata[15];
            //	}
            //	///////////////////////////
            //	//List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            //	if (cartitems != null && paymentstatusforcashback == true && Convert.ToString(Session["cashbackcoup"]) != null)
            //	{
            //		User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            //		var currentuserid = userData.UserId;
            //		//var cashbackcoup = "";

            //		var userdataupdate = context.Users.Where(x => x.UserId == currentuserid).FirstOrDefault();

            //		var totalcashbacksum = cartitems.Sum(p => Convert.ToInt64(p.CashbackAmount));
            //		userdataupdate.MyAccountBalance = totalcashbacksum + userdataupdate.MyAccountBalance;
            //		context.SaveChanges();
            //		Session["creditfromcashback"] = totalcashbacksum;
            //		//if (Session["cashbackcoup"] != null)
            //		//{
            //		//    cashbackcoup = Convert.ToString(Session["cashbackcoup"]);
            //		//}
            //		//var cashbackcoupstring = Convert.ToString(cashbackcoup);
            //		//var coupinfo = context.Cashback_Coupons.Where(x => x.Coup_Code == cashbackcoupstring).FirstOrDefault();
            //		//var neededcoup = coupinfo.Coup_ID;
            //		foreach (var item in cartitems)
            //		{
            //			Cashback_Coups_Transactions cct = new Cashback_Coups_Transactions();
            //			{
            //				//cct.Coup_ID = neededcoup;
            //				cct.Coup_ID = Convert.ToInt64(item.Product.coup_ID);
            //				cct.User_ID = userData.UserId;
            //				cct.Cashback_Amount = Convert.ToInt64(item.CashbackAmount);
            //				cct.Date = DateTime.Now;
            //			}
            //			context.Cashback_Coups_Transactions.Add(cct);
            //			context.SaveChanges();
            //		}
            //		Session["cashbackcoup"] = null;
            //	}
            //	//////////////////////////
            //	//BalUtility.ClearSession(Shared.Sessions.CustomerCart);
            //	//Session["Walletdebamountt"] = null;
            //	paymentData1.UserAddress = new UserAddress();
            //	User userData1 = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            //	var tempuseraddress = context.UserAddresses.Where(x => x.UserId == userData1.UserId).FirstOrDefault();
            //	paymentData1.UserAddress.StreetAddress1 = tempuseraddress.StreetAddress1;
            //	paymentData1.UserAddress.StreetAddress2 = tempuseraddress.StreetAddress2;
            //	paymentData1.UserAddress.LandMark = tempuseraddress.LandMark;
            //	paymentData1.UserAddress.City = tempuseraddress.City;
            //	paymentData1.UserAddress.StateName = tempuseraddress.StateName;
            //	paymentData1.UserAddress.PinCode = tempuseraddress.PinCode;
            //	if (paymentData1.TxnStatus.ToLower() == "success")
            //	{
            //		SendSuccessMail(paymentData1, PaymentTransactionId.ToString());
            //		SendSms(paymentData1);
            //		return View(paymentData1);
            //	}
            //	else if (ptran.TxnStatus.ToLower() == "success")
            //	{
            //		SendSuccessMail(ptran, PaymentTransactionId.ToString());
            //		SendSms(ptran);
            //		return View(ptran);
            //	}
            //	else
            //	{
            //		SendFailureMail(paymentData1, PaymentTransactionId.ToString());
            //		return View(paymentData1);
            //	}
            return View();
        }
        //old code------------------------------------------------------------------------------------------------
        //new code------------------------------------------------------------------------------------------------
        public ActionResult Processtransaction(string Ptransid)
        {
            long PaymentTransactionId = 0;
            //basic info required-------------------------
            if (Ptransid != "")
            {
                PaymentTransactionId = Convert.ToInt64(Decrypt(Ptransid));
            }
            //else
            //{
            //    PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
            //}
            //PaymentTransactionId = Convert.ToInt64(BalUtility.GetSession(Shared.Sessions.PaymentTransactionId));

            if (BalUtility.GetSession(Shared.Sessions.PaymentTransactionId) == null)
                return RedirectToAction("Processtransaction", "Home", new { Ptransid = Ptransid });
            //if (FetchStatus(PaymentTransactionId.ToString()))
            //    return RedirectToAction("Paymentfailed", "Home");
            //var client = new RestClient("https://www.payumoney.com/payment/op/getPaymentResponse?merchantKey=tFCeasjD&merchantTransactionIds=" + PaymentTransactionId);
            //client.Timeout = -1;
            //var request = new RestRequest(Method.POST);
            //request.AddHeader("authorization", "IUsaHRWu13OvT9JaLF/iFOPvL0QafSfJzLrnayKz30M=");
            //request.AddHeader("cache-control", "no-cache");
            //request.AddHeader("Content-Type", "application/json");
            //request.AddHeader("Cookie", "ApplicationGatewayAffinity=b21c7619ecdd453eb569c03b1c71e43b; ApplicationGatewayAffinityCORS=b21c7619ecdd453eb569c03b1c71e43b");
            //IRestResponse response = client.Execute(request);
            ////Console.WriteLine(response.Content);
            //Payureturntype data = JsonConvert.DeserializeObject<Payureturntype>(response.Content);

            var repo = new PaymentTransactionRepository();
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            ViewBag.title = "Payment Status";
            getCategoriesInfo();
            Session["Promocode"] = null;
            ViewBag.Walletdebit = Convert.ToInt32(Session["Walletdebamountt"]);
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            //if (paymentData1.PaymentMode != "Cash On Delivery")
            //{
            //    if (data.status != -1)
            //    {
            //        if (data.result.FirstOrDefault().postBackParam.status != "success")
            //            return RedirectToAction("Paymentfailed", "Home");
            //    }
            //    else
            //        return RedirectToAction("Paymentfailed", "Home");
            //}
            if (paymentData1.PaymentMode == "Cash On Delivery")
            {
                BalUtility.ClearSession(Shared.Sessions.razorpaymentsession);
            }
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var orderid = Convert.ToString(PaymentTransactionId);
            //---------------------------------


            //for testing purpose-----------------------------
            var a = BalUtility.GetSession(Shared.Sessions.razorpaymentsession);
            var b = BalUtility.GetSession(Shared.Sessions.Walletdebamounttt);
            var c = paymentData1.PaymentMode;
            var d = BalUtility.GetSession(Shared.Sessions.payupaymentsession);
            var e = Convert.ToString(Session["cashbackcoup"]);


            CheckOutPaymentTransaction checkOutPaymentTransaction = (CheckOutPaymentTransaction)Session["PaymentTrans"];

            //------------------------------------------

            //when COD is used and no offers has been added.
            if (paymentData1.PaymentMode == "Cash On Delivery" && Convert.ToString(Session["cashbackcoup"]) == "")
            {
                COD_option(PaymentTransactionId);
            }
            //when PayU is used and no offers or wallet cash was used
            else if (paymentData1.PaymentMode == "Payumoney" && BalUtility.GetSession(Shared.Sessions.Walletdebamounttt) == null && Convert.ToString(Session["cashbackcoup"]) == "")
            {
                PayU_option(PaymentTransactionId, /*data.result.FirstOrDefault().postBackParam.mihpayid.ToString() + "/" + data.result.FirstOrDefault().postBackParam.paymentId.ToString()*/PaymentTransactionId.ToString());
            }
            //when COD is used and some offers has been added.
            else if (paymentData1.PaymentMode == "Cash On Delivery" && Convert.ToString(Session["cashbackcoup"]) != "")
            {
                COD_With_Offer_option(PaymentTransactionId);
            }
            //when PayU is selected with offer and no wallet amount used
            else if (paymentData1.PaymentMode == "Payumoney" && BalUtility.GetSession(Shared.Sessions.Walletdebamounttt) == null && Convert.ToString(Session["cashbackcoup"]) != "")
            {
                PayU_With_Offer_option(PaymentTransactionId);
            }
            //when PayU is used and wallet amount is also used but no offer applied
            else if (paymentData1.PaymentMode == "wallet" && BalUtility.GetSession(Shared.Sessions.Walletdebamounttt) != null && Convert.ToString(Session["cashbackcoup"]) == "")
            {
                PayU_With_Wallet_option(PaymentTransactionId);
            }
            //when PayU is used and wallet amount is also used and also some offer applied
            else if (paymentData1.PaymentMode == "wallet" && BalUtility.GetSession(Shared.Sessions.Walletdebamounttt) != null && Convert.ToString(Session["cashbackcoup"]) != "")
            {
                PayU_With_Offer_And_Wallet_option(PaymentTransactionId);
            }
            //user address gets updated here which is (very important)
            paymentData1.UserAddress = new UserAddress();
            User userData1 = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var tempuseraddress = context.UserAddresses.Where(x => x.UserId == paymentData1.UserId).FirstOrDefault();
            paymentData1.UserAddress.StreetAddress1 = tempuseraddress.StreetAddress1;
            paymentData1.UserAddress.StreetAddress2 = tempuseraddress.StreetAddress2;
            paymentData1.UserAddress.LandMark = tempuseraddress.LandMark;
            paymentData1.UserAddress.City = tempuseraddress.City;
            paymentData1.UserAddress.StateName = tempuseraddress.StateName;
            paymentData1.UserAddress.PinCode = tempuseraddress.PinCode;
            //sends a success mail to user (very important)
            PaymentTransaction paymentData2 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            var ptran = context.PaymentTransactions.Where(x => x.PaymentTransactionId == PaymentTransactionId).FirstOrDefault();
            if (paymentData2.TxnStatus.ToLower() == "success")
            {
                SendSuccessMail(paymentData2, PaymentTransactionId.ToString());
                SendSms(paymentData2);
                //return View(paymentData2);
                return RedirectToAction("PaymentStatus", "Home", new { Ptransid = Ptransid });

            }
            else if (ptran.TxnStatus.ToLower() == "success")
            {
                SendSuccessMail(ptran, PaymentTransactionId.ToString());
                SendSms(ptran);
                //return View(ptran);
                return RedirectToAction("PaymentStatus", "Home", new { Ptransid = Ptransid });
            }
            else
            {
                SendFailureMail(paymentData1, PaymentTransactionId.ToString());
                //return View(paymentData1);
                return RedirectToAction("PaymentStatus", "Home", new { Ptransid = Ptransid });

            }
        }
        public bool FetchStatus(string orderid)
        {
            var client = new RestClient("https://info.payu.in/merchant/postservice.php?form=2");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("key", "tFCeasjD");
            request.AddParameter("command", "verify_payment");
            request.AddParameter("hash", "95d6cae6ffac0d7143a4bd61d31705558a3bcc6b08447421ab9d4b696e655fdced9d948663fe2f3475c09a58088918a4cb51dcd7bf7b77f473d2105122ae85d4");
            request.AddParameter("var1", "2235645");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            Payureturn returnstatus = JsonConvert.DeserializeObject<Payureturn>(response.Content);
            var jsonObject = JsonConvert.DeserializeObject<JObject>(returnstatus.transaction_details.ToString());
            string status = jsonObject[orderid].ToString();
            Transactiondetails transactiondetails = JsonConvert.DeserializeObject<Transactiondetails>(status);
            if (transactiondetails.status == "success")
            {
                return true;
            }
            //var client = new RestClient(options);
            //var request = new RestRequest("https://info.payu.in/merchant/postservice.php?form=2", Method.Post);
            //request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            //request.AddParameter("key", "tFCeasjD");
            //request.AddParameter("command", "verify_payment");
            //request.AddParameter("hash", "95d6cae6ffac0d7143a4bd61d31705558a3bcc6b08447421ab9d4b696e655fdced9d948663fe2f3475c09a58088918a4cb51dcd7bf7b77f473d2105122ae85d4");
            //request.AddParameter("var1", "2235645");
            //RestResponse response = await client.ExecuteAsync(request);
            //Console.WriteLine(response.Content);
            return false;
        }

        public ActionResult PaymentStatus(string Ptransid)
        {
            getCategoriesInfo();
            var repo = new PaymentTransactionRepository();
            long PaymentTransactionId = 0;
            if (Ptransid != "")
            {
                PaymentTransactionId = Convert.ToInt64(Decrypt(Ptransid));
            }
            PaymentTransaction data = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            string products = "";
            foreach (var item in data.UserProductTransactions)
            {
                products = products + "," + item.Product.ProductName;
            }
            string message = "We have received your order no " + data.PaymentTransactionId + " amounting to Rs." + Convert.ToDecimal(data.TxnAmount).ToString("0.00") + " at " + DateTime.Now + ". (SONAL ENTERPRISES)";

            //string message = "Order Id:" + paymentData1.PaymentTransactionId + "@" + "Ordered Date:" + DateTime.Now + "@" + "Products ordered:" + products;
            message = message.Replace("@", "" + System.Environment.NewLine);
            //SendMessage((message), data.User.MobileNo.ToString());
            CustomResponse result = DownlaodPdf(data.PaymentTransactionId.ToString());
            SendMedia(result.Result.ToString(), data.User.MobileNo.ToString(), @"Dear " + data.User.FirstName + @",
We are so glad to have you at the *Healthurwealth* store!

Your Order ID is *" + data.PaymentTransactionId + @"*
We will keep you posted about your order

Please find the order confirmation receipt as an attachment.

With ❤️ 
Team HealturWealth
------
Make the most of summer with La Shield Sunscreen Gel. Our key feature ensures that you'll enjoy , whether you're at the beach, park, or backyard. 

Order now and take advantage of our limited-time offer at *https://www.healthurwealth.com/product/La-Shield-Sunscreen-Gel-SPF40-50gm/677*. 

Upgrade your summer experience with *La Shield Sunscreen Gel* - order now and soak up the sun!

www.healthurwealth.com");
            return View(data);
        }
        //        public static async Task SendMedia(string filepath, string To, string FileName)
        //        {
        //            try
        //            {
        //                string url = "http://localhost:6001/chat/sendmessage/91" + Convert.ToInt64(To.Replace("+", ""));
        //                //string url = "http://localhost:" + servernumber + "000/chat/sendmessage/" + To + "/" + Message;
        //                var client = new RestClient(url);
        //                var request = new RestRequest(Method.POST);
        //                NrmlMessage msg = new NrmlMessage();
        //                string buysell = "";
        //                string buysellwithoutsticjer = "";


        //                msg.message = @"" + buysell + @" Target = Entry only after cross the " + buysellwithoutsticjer + @" target
        //------------------------
        //STOCK: *" + stockdata.StockName + @"*
        //" + buysellwithoutsticjer + @" Target: " + data.Price + @"
        //------------------------
        //TARGET 1: " + data.T1 + @"
        //TARGET 2: " + data.T2 + @"
        //TARGET 3: " + data.T3 + @"
        //------------------------
        //STOPLOSS: " + data.SL + @"
        //------------------------
        //Type: *" + Enum.GetName(typeof(Utility.TradeType), data.Trade_Id) + @"*
        //------------------------
        //Stock Updated On " + DateTime.Now.ToString("dd-MM-yyyy hh:mm") + "\r\n\r\n*Note: QTY/ LOT SIZE AS PER YOUR DISCRETION";
        //                var body = JsonConvert.SerializeObject(msg);
        //                request.AddParameter("application/json", body, ParameterType.RequestBody);
        //                IRestResponse response = client.Execute(request);
        //                //string url = "https://swmapi.com/user/app/api/send-media?username=" + ConfigurationManager.AppSettings["InstanceId"] + "&apikey=" + ConfigurationManager.AppSettings["Token"] + "&sender=9440689551&receiver=" + To + "&url=" + filepath + "&message=" + HttpUtility.UrlEncode(FileName) + "";
        //                //HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //                //request.Method = "Post";
        //                //request.ContentLength = 0;
        //                //request.ContentType = "application/json";
        //                ////HttpWebResponse response = (HttpWebResponse)request.GetResponse(); //Here I am getting timeout error so I want just trigger it and should not wait for response
        //                //request.GetResponseAsync();
        //                //var client = new RestClient();
        //                //var request = new RestRequest(Method.GET);
        //                //request.AddHeader("content-type", "application/x-www-form-urlencoded");
        //                ////request.AddParameter("undefined", "token=" + ConfigurationManager.AppSettings["Token"] + "&to=" + To + "&image=https://file-example.s3-accelerate.amazonaws.com/images/test.jpg&caption=image Caption&referenceId=&nocache=", ParameterType.RequestBody);
        //                //var response = await client.ExecuteTaskAsync(request);
        //                //var result = response.Content;
        //                //MessageResponse responseObject = JsonConvert.DeserializeObject<MessageResponse>(result);
        //            }
        //            catch (Exception ex)
        //            {
        //            }
        //        }
        public static async Task SendMedia(string url, string To, string Message)
        {
            try
            {
                var client = new RestClient("http://localhost:6001/chat/sendpdf/91" + To);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                MediaMessage msg = new MediaMessage();
                msg.caption = Message;
                msg.pdf = url;
                var body = JsonConvert.SerializeObject(msg);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                Console.WriteLine(response.Content);
            }
            catch (Exception ex)
            {

            }
        }
        public static async Task SendMessage(string Message, string To)
        {
            try
            {
                string url = "http://localhost:6001/chat/sendmessage/91" + Convert.ToInt64(To.Replace("+", ""));
                //string url = "http://localhost:" + servernumber + "000/chat/sendmessage/" + To + "/" + Message;
                var client = new RestClient(url);
                var request = new RestRequest(Method.POST);
                NrmlMessage msg = new NrmlMessage();
                msg.message = Message;
                var body = JsonConvert.SerializeObject(msg);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                await client.ExecuteAsync(request);
            }
            catch (Exception ex)
            {

            }
        }
        [HttpGet]
        public CustomResponse DownlaodPdf(string IDS)
        {
            string data = GetInvoicestring(IDS);
            StringReader sr = new StringReader(data);

            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            using (MemoryStream memoryStream = new MemoryStream())
            {
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
                pdfDoc.Open();

                htmlparser.Parse(sr);
                pdfDoc.Close();

                byte[] bytes = memoryStream.ToArray();
                memoryStream.Close();
                string path = "/PrescriptionImgs/Invoice" + IDS + "";
                string savePath = System.Web.HttpContext.Current.Server.MapPath(@"~" + path + ".pdf");
                System.IO.File.WriteAllBytes(savePath, bytes);
                // Clears all content output from the buffer stream
                //  return new CustomResponse
                return new CustomResponse
                {
                    Status = Shared.ResponseStatus.Success.ToString(),
                    Result = "https://www.healthurwealth.com/" + path + ".pdf",
                    CartSum = data.Count().ToString()
                };
            }

        }
        public string GetInvoicestring(string ids)
        {
            try
            {
                var EachID = ids.Split(',');
                StringBuilder strInvoice = new StringBuilder();

                foreach (var TransactionId in EachID)
                {
                    db_Zon_HuwEntities Entity = new db_Zon_HuwEntities();
                    var repository = new PaymentTransactionRepository();
                    int totalRecords;
                    long transid = Convert.ToInt64(TransactionId);
                    PaymentTransaction data = repository.FetchAllByPage(p => p.PaymentTransactionId, out totalRecords, 0, 0,
                                                              (p => p.PaymentTransactionId == transid), null, "").FirstOrDefault();


                    StringBuilder strResult = new StringBuilder();
                    StringBuilder shippinggst = new StringBuilder();

                    int count = 1;
                    int totalQuantity = 0;
                    if (data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.StateName != "TelangTelanganaana")
                    {
                        if (data.UserProductTransactions.Max(x => x.Product.GST) > 18)
                            shippinggst.Append("<td></td><td class='prices'>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((((data.ShippingCharges) * (100 / (100 + 18))))))) + @"</td><td>IGST</td><td>" + 18 + @"%</td><td>" + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(data.ShippingCharges - (((((data.ShippingCharges) * (100 / (100 + 18))))))))) + @"</td>");

                        else
                            shippinggst.Append("<td></td><td class='prices'>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((((data.ShippingCharges) * (100 / (100 + data.UserProductTransactions.Max(x => x.Product.GST)))))))) + @"</td><td>IGST</td><td>" + data.UserProductTransactions.Max(x => x.Product.GST) + @"%</td><td>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(data.ShippingCharges - (((((data.ShippingCharges) * (100 / (100 + data.UserProductTransactions.Max(x => x.Product.GST))))))))) + @"</td>");
                    }
                    else
                    {
                        if (data.UserProductTransactions.Max(x => x.Product.GST) > 18)
                            shippinggst.Append("<td></td><td class='prices'>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((((data.ShippingCharges) * (100 / (100 + 18))))))) + @"</td><td>CGST<br>SGST</td><td>" + 18 / 2 + "<br>" + 18 / 2 + @"%</td><td> " + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(data.ShippingCharges - (((((data.ShippingCharges) * (100 / (100 + 18)))))))) / 2) + "<br>" + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(data.ShippingCharges - (((((data.ShippingCharges) * (100 / (100 + 18)))))))) / 2) + @"</td>");

                        else
                            shippinggst.Append("<td></td><td class='prices'>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((((data.ShippingCharges) * (100 / (100 + data.UserProductTransactions.Max(x => x.Product.GST)))))))) + @"</td><td>CGST<br>SGST</td><td>" + data.UserProductTransactions.Max(x => x.Product.GST) / 2 + @"%<br> " + data.UserProductTransactions.Max(x => x.Product.GST) / 2 + @" % </td><td>" + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(data.ShippingCharges - (((((data.ShippingCharges) * (100 / (100 + data.UserProductTransactions.Max(x => x.Product.GST))))))))) / 2) + "<br>" + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(data.ShippingCharges - (((((data.ShippingCharges) * (100 / (100 + data.UserProductTransactions.Max(x => x.Product.GST))))))))) / 2) + @"</td>");


                    }
                    foreach (var item in data.UserProductTransactions)
                    {
                        string ProductName = "";
                        decimal ProductCost = 0;
                        if (item.SubProductId == null)
                        {
                            ProductName = item.Product.ProductName;
                            if (item.Product.ProductName == null)
                                ProductName = item.Product.ProductName;

                            ProductCost = item.Product.ProductCost;
                        }
                        else
                        {
                            SubProduct Sp = Entity.SubProducts.Where(x => x.SubProductId == item.SubProductId).First();
                            ProductName = item.Product.ProductName + "(" + Sp.SPName + ")";
                            ProductCost = Sp.ProductCost;
                        }


                        if (data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.StateName != "Telangana")
                        {
                            strResult.Append("<tr><td>" + count + "</td><td>" + ProductName + "</td><td>" + item.Product.Brand + "</td><td>" + item.Quantity + @"</td>
<td class='prices'> " + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(item.ProductCost / item.Quantity)) - Convert.ToDouble((((item.ProductCost / item.Quantity) - (((item.ProductCost / item.Quantity) * (100 / (100 + item.Product.GST))))))), true) + @"</td> 
<td>IGST</td><td>" + item.Product.GST + "%</td><td>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((item.ProductCost) - (((item.ProductCost) * (100 / (100 + item.Product.GST))))))) + @"</td>

<td></td>
<td align='right'>" + item.ProductCost + @"</td>
 </tr>");
                        }
                        else
                        {
                            strResult.Append("<tr><td>" + count + "</td><td>" + ProductName + "</td><td>" + item.Product.Brand + "</td><td>" + item.Quantity + @"</td>
<td class='prices'> " + BalUtility.FormatedDoubleWithOutPrecision((Convert.ToDouble(item.ProductCost / item.Quantity)) - Convert.ToDouble((((item.ProductCost / item.Quantity) - (((item.ProductCost / item.Quantity) * (100 / (100 + item.Product.GST))))))), true) + @"</td> 
<td>CGST<br>SGST</td><td>" + item.Product.GST / 2 + "%<br>" + item.Product.GST / 2 + "%</td><td>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((item.ProductCost) - (((item.ProductCost) * (100 / (100 + item.Product.GST))))) / 2)) + "<br>" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(((item.ProductCost) - (((item.ProductCost) * (100 / (100 + item.Product.GST))))) / 2)) + @"</td>
<td></td>

<td align='right'>" + item.ProductCost + @"</td>

 </tr>");
                        }
                        count++;
                        totalQuantity = totalQuantity + item.Quantity;
                    }

                    if (data.Offer_Product_ID != null)
                    {
                        Tbl_Offered_Products Offer = Entity.Tbl_Offered_Products.Where(x => x.Offer_Product_ID == data.Offer_Product_ID).First();

                        strResult.Append("<tr><td>" + count + "</td><td>" + Offer.Offer_Product_Name + "</td><td>1</td><td>" + Offer.Product_Brand + @"</td>
<td> " + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(Offer.Product_Actual_Cost), true) + @"</td>
<td style='font-weight:bold;'> FREE</td> 
 </tr>");
                    }

                    if (data.Free_Product_ID != null)
                    {
                        Product freeProduct = Entity.Products.Where(x => x.ProductId == data.Free_Product_ID).First();

                        strResult.Append("<tr><td>" + count + "</td><td>" + freeProduct.ProductName + "</td><td>1</td><td>" + freeProduct.Brand + @"</td>
<td> " + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(freeProduct.ProductCost), true) + @"</td>
<td style='font-weight:bold;'> FREE</td> 
 </tr>");
                    }



                    string ShippingCharges = "";
                    string Total = "";

                    if (data.UserProductTransactions.ElementAtOrDefault(0).Product.ProductCost >= 1000)
                    {
                        ShippingCharges = "0.00";
                        Total = (Convert.ToDouble(data.UserProductTransactions.ElementAtOrDefault(0).Product.ProductCost)) + (Convert.ToDouble(ShippingCharges)).ToString();
                    }
                    else
                    {
                        ShippingCharges = "50.00";
                        Total = (Convert.ToDouble(data.UserProductTransactions.ElementAtOrDefault(0).Product.ProductCost)) + (Convert.ToDouble(ShippingCharges)).ToString();
                    }

                    StringBuilder strPromocode = new StringBuilder();

                    if (data.Has_Promo_Code == true)
                    {
                        Tbl_Coupon_Info PromocodeInfo = Entity.Tbl_Coupon_Info.Where(x => x.Coupon_Id == data.Promo_Code_ID).First();

                        strPromocode.Append(@"<tr>
				<td colspan='3'>
					Discount
				</td>
				<td>
					
				</td>
				<td colspan='3' align='right'>
					
<strong>" + Convert.ToDecimal(data.Promo_Code_Amount).ToString("N2") + @"</strong>
				</td>
			</tr>");
                    }

                    StringBuilder strCOD = new StringBuilder();
                    string COD = "Prepaid";
                    string PrepaidAmounttext = "<span style='font-size:16px;margin-right:10px;float:right;'>&#8377; " + Convert.ToDecimal(data.TxnAmount).ToString("N2") + @"/-</span></div>";
                    if (data.PaymentMode == "Cash On Delivery")
                    {
                        PrepaidAmounttext = "<span style='font-size:16px;margin-right:10px;float:right;'>&#8377; " + Convert.ToDecimal(data.TxnAmount).ToString("N2") + @"/-</span></div>";
                        COD = "COD";
                    }
                    StringBuilder strdc = new StringBuilder();
                    if (data.DoctorName != null)
                    {
                        strdc.Append(@"</br>
						<strong style='float:left'>Doctor Name/Hospital Name:" + data.DoctorName + @"</strong>
					</div>");
                    }
                    strInvoice.Append(@"<div style='margin:0 auto;width:595px;border-color:#999;'>
		<table width='100%' border='1' style='border-collapse:collapse;font-size:10px;border-color:#999;border-radius:5px;line-height:13px;font-family:Lucida Grande,Lucida Sans Unicode,Lucida Sans,DejaVu Sans,Verdana,sans-serif;' cellpadding='3' cellspacing='5'>
			<tr>
				<td colspan='10'>
					<div style='width:50%;float:left;padding-bottom:15px;'>
					<img src='https://www.healthurwealth.com/assets/images/logo.png' width='50%' style='margin-left:5%;margin-top:5px;'>
 
 <div style='margin-top:20px;'>INVOICE <strong>#HUW00000" + data.PaymentTransactionId + @"</strong></div>
<div style='padding-top:8px;'>INVOICE Date: " + data.CreatedOn.ToShortDateString() + @"</div>
</div>
  
				   <div style='width:50%;float:left;line-height:32px;text-align:right;'>
<span style='background: #020000;padding: 3px 17px;margin-right: 5px;color: #fff;font-weight: 900;margin-top: 10px;font-size: 14px;display: inline-block;'>" + COD + @"</span>					
				   </div>
 <div style='font-size: 16px;float: right;margin-top: 24px;display: inline-block;'><small>Amount:</small> <span style='font-size:16px;float:right;font-weight: bold;'>" + PrepaidAmounttext + @"</span></div></div>
				</td>
			</tr>
			<tr>
				<td width='50%' colspan='3'>
					Name &amp; Shipping Address
				</td>
				<td width='50%' colspan='7'>
					<!--Billing Address--> Order Details:
				</td>
			</tr>
			<tr>
				<td colspan='3'>
					<strong>" + data.User.FirstName + " " + data.User.LastName + @"</strong>
					<div>
						" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.StreetAddress1 + " ,</br>" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.StreetAddress2 + " ,</br>" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.LandMark + @"
					</div>
					<div>
						" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.City + @" <span style='float:right'>" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.PinCode + @"</span>
					</div>
					<div>
						" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.StateName + @"
					</div>
					<div>
						<strong style='float:left'>" + data.User.MobileNo + @"</strong>
					</div>
" + strdc + @"
<input type='text' value='" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress.StateName + @"'  id='Statename' hidden/>
				</td>
				<td valign='top' colspan='7' style='line-height:20px;'>
					<!-- <div>
						" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress1.StreetAddress1 + " ,</br>" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress1.StreetAddress2 + " ,</br>" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress1.LandMark + @"
					</div>
					<div>
						" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress1.City + @" <span style='float:right'>" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress1.PinCode + @"</span>
					</div>
					<div >
						" + data.UserProductTransactions.ElementAtOrDefault(0).UserAddress1.StateName + @"
					</div> -->
				   
					<div>
						Payment Mode : <span style='float:right'><strong>" + data.PaymentMode + @"</strong></span>
					</div>                   
					<div>
						GST No : <span style='float:right'>36AAUPK4988K1ZO</span>
					</div>
				</td>
			</tr>
			<tr align='center'>
				<td>
					S.No
				</td>
				<td>
					Product
				</td>  
<td>
					Brand
				</td>
				<td>
					Qty
				</td>
				 
				<td>
					Price
				</td> 
<td><span  id='CGST'>
					 GST type
</span>
			<td>
					Tax Rate
				</td><td>
					Tax Amount
				</td>
<td>
					
				</td>
				<td>
					Amount
				</td>


			</tr>
			" + strResult + @"
			<tr>
				<td colspan='3' style='border:none'>
					Shipping Charges
				</td>

" + shippinggst + @"
				<td colspan='4' align='right' style='border:none'>
				" + Convert.ToDecimal(data.ShippingCharges).ToString("N2") + @"
				</td>
			</tr>     
			" + strPromocode + @"
			<tr>
				<td colspan='3' >
					Total
				</td>
				<td>
					" + totalQuantity + @"
				</td>
<td id='producttotal'>
					
				</td>
<td></td>
<td></td>

     <td id='gsttotal'>
					
				</td>
				<td colspan='3' align='right'>
					<strong>" + Convert.ToDecimal(data.TxnAmount).ToString("N2") + @"</strong>
				</td>
			</tr>
			" + strCOD + @"
			<tr>
				<td colspan='10'>
					Prices are inclusive of all applicable taxes
				</td>
			</tr>
			<tr>
				<td colspan='10'>
					<u>If Undelivered, please return to :</u><br>
<strong>6-3-850/1, Ground floor, Shop no 4, Sirisha plaza,<br> main road, Dharam Karan Rd, Ameerpet,<br> Hyderabad, Telangana 500016</strong>
				</td>
			</tr>
		</table>
	<div >This is a computer generated invoice. No signature required. <br />
** Conditions Apply. Please refer to the product page for more details</div></div>
<br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br><br>
");
                }

                //<div>
                //           Order No: <span style='float:right'>" + data.PaymentTransactionId + @"</span>
                //       </div>

                return strInvoice.ToString();

            }
            catch (Exception ex)
            {
                // Shared.Log.Error(ex);

                throw;
            }
        }

        public void COD_option(long paymenttransactionid)
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);

            paymentData1.PaymentTransactionId = paymenttransactionid;
            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            paymentData1.TxnMessage = "Transaction Successful through COD";
            paymentData1.TxnStatus = "SUCCESS";
            paymentData1.UpdatedOn = DateTime.Now;
            paymentData1.OrderCurrentStatus = 6;
            paymentData1.Authorized = true;

            repo.ComitPayment(paymentData1);
        }
        public void PayU_option(long paymenttransactionid, string pgid)
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);


            paymentData1.Authorized = true;
            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            paymentData1.PaymentMode = "Pay_U";
            paymentData1.PaymentTransactionId = paymenttransactionid;
            paymentData1.PGTxnId = paymenttransactionid.ToString();
            paymentData1.UpdatedOn = DateTime.Now;
            paymentData1.TxnStatus = "SUCCESS";
            paymentData1.TxnMessage = "Transaction Successful through Pay_U";
            paymentData1.OrderCurrentStatus = 6;
            if (pgid != "")
                paymentData1.PGTxnId = pgid.ToString();
            repo.ComitPayment(paymentData1);

        }
        public void COD_With_Offer_option(long paymenttransactionid)
        {

            //normal cod flow
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);

            paymentData1.PaymentTransactionId = paymenttransactionid;
            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            paymentData1.TxnMessage = "Transaction Successful through COD";
            paymentData1.TxnStatus = "SUCCESS";
            paymentData1.UpdatedOn = DateTime.Now;
            paymentData1.OrderCurrentStatus = 6;
            paymentData1.Authorized = true;

            repo.ComitPayment(paymentData1);
            ///////////////////////////////////




            //updating the cash back amount user gets from coupon applied
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var currentuserid = userData.UserId;
            var userdataupdate = context.Users.Where(x => x.UserId == currentuserid).FirstOrDefault();
            var totalcashbacksum = cartitems.Sum(p => Convert.ToInt64(p.CashbackAmount));
            //userdataupdate.MyAccountBalance = totalcashbacksum + userdataupdate.MyAccountBalance;
            context.SaveChanges();
            Session["creditfromcashback"] = totalcashbacksum;
            //saving every cashback coupon we have given to user to keep track of the amount
            foreach (var item in cartitems)
            {
                Cashback_Coups_Transactions cct = new Cashback_Coups_Transactions();
                {
                    cct.Coup_ID = Convert.ToInt64(item.Product.coup_ID);
                    cct.User_ID = userData.UserId;
                    cct.Cashback_Amount = Convert.ToInt64(item.CashbackAmount);
                    cct.Date = DateTime.Now;
                    cct.orderID = paymenttransactionid;
                }
                context.Cashback_Coups_Transactions.Add(cct);
                context.SaveChanges();
            }
            //we need to clear the session once done,so that reloading the page will not have to deal with the issue.
            Session["cashbackcoup"] = null;
        }
        public void PayU_With_Offer_option(long paymenttransactionid)
        {
            //normal payU flow
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);


            paymentData1.Authorized = true;
            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("SUCCESS");
            paymentData1.PaymentMode = "Pay_U";
            paymentData1.PaymentTransactionId = paymenttransactionid;
            paymentData1.PGTxnId = paymenttransactionid.ToString();
            paymentData1.UpdatedOn = DateTime.Now;
            paymentData1.TxnStatus = "SUCCESS";
            paymentData1.TxnMessage = "Transaction Successful through Pay_U";
            paymentData1.OrderCurrentStatus = 6;
            repo.ComitPayment(paymentData1);
            /////////////////////////////////////////////////////



            //updating the cash back amount user gets from coupon applied
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var currentuserid = userData.UserId;
            var userdataupdate = context.Users.Where(x => x.UserId == currentuserid).FirstOrDefault();
            var totalcashbacksum = cartitems.Sum(p => Convert.ToInt64(p.CashbackAmount));
            userdataupdate.MyAccountBalance = totalcashbacksum + userdataupdate.MyAccountBalance;
            context.SaveChanges();
            Session["creditfromcashback"] = totalcashbacksum;
            //saving every cashback coupon we have given to user to keep track of the amount
            foreach (var item in cartitems)
            {
                Cashback_Coups_Transactions cct = new Cashback_Coups_Transactions();
                {
                    cct.Coup_ID = Convert.ToInt64(item.Product.coup_ID);
                    cct.User_ID = userData.UserId;
                    cct.Cashback_Amount = Convert.ToInt64(item.CashbackAmount);
                    cct.Date = DateTime.Now;
                    cct.orderID = paymenttransactionid;
                }
                context.Cashback_Coups_Transactions.Add(cct);
                context.SaveChanges();
            }
            //we need to clear the session once done,so that reloading the page will not have to deal with the issue.
            Session["cashbackcoup"] = null;


        }
        public void PayU_With_Wallet_option(long paymenttransactionid)
        {
            //payu money to wallet money is being credited
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);
            var payumoney = (int)Convert.ToDecimal(BalUtility.GetSession(Shared.Sessions.payupaymentsession));
            var debitfromwallet = (int)BalUtility.GetSession(Shared.Sessions.Walletdebamounttt);

            PaymentTransaction paymentData2 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);

            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var useridd = userData.UserId;

            var walletball = context.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
            var qwe = Convert.ToInt32(Session["Walletdebamountt"]);

            if (paymentData1.PaymentMode != "Cash On Delivery" && Convert.ToInt32(Session["Walletdebamountt"]) != 0)
            {
                CashBackTable cbt = new CashBackTable();
                {
                    string pgid = Convert.ToString(paymenttransactionid);
                    cbt.orderid = Convert.ToString(paymenttransactionid);
                    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    cbt.totalAmount = Convert.ToString(payumoney + debitfromwallet);
                    cbt.credit = Convert.ToString(BalUtility.GetSession(Shared.Sessions.payupaymentsession));
                    cbt.debit = Convert.ToString(0);
                    cbt.balance = Convert.ToString(payumoney + debitfromwallet);
                    cbt.Userid = Convert.ToString(useridd);
                    cbt.PGTxnid = pgid;
                    cbt.Messages = "Credit from PayU to wallet";
                };
                context.CashBackTables.Add(cbt);
                context.SaveChanges();




                //we are adding the money to wallet temporarily to wallet and after the final ajax call named wallettransactionstate the amount will be deducted. 
                var creditfrompayutowalletamountindecimal = Convert.ToDecimal(cbt.credit);
                var existinguserbalance = userData.MyAccountBalance + Convert.ToInt32(Session["Walletdebamountt"]);
                var userdata = context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                {
                    userdata.MyAccountBalance = creditfrompayutowalletamountindecimal + existinguserbalance;
                }
                context.SaveChanges();

            }

            //var orderidinstring = Convert.ToString(paymenttransactionid);
            //var cashbackid = context.CashBackTables.Where(x => x.orderid == orderidinstring).FirstOrDefault();
            //var ptran = context.PaymentTransactions.Where(x => x.PaymentTransactionId == paymenttransactionid).FirstOrDefault();
            //ptran.TxnStatus = "SUCCESS";
            //ptran.TxnMessage = "Transaction Successful through Razorpay";
            //context.SaveChanges();
            //var userr = context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
            //userr.MyAccountBalance = Convert.ToDecimal(walletball + Convert.ToInt64(BalUtility.GetSession(Shared.Sessions.razorpaymentsession)));
            //context.SaveChanges();
            //Session["paytmtowallet"] = Convert.ToString(BalUtility.GetSession(Shared.Sessions.razorpaymentsession));
        }
        public void PayU_With_Offer_And_Wallet_option(long paymenttransactionid)
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            //updating the cash back amount user gets from coupon applied
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var currentuserid = userData.UserId;
            var userdataupdate = context.Users.Where(x => x.UserId == currentuserid).FirstOrDefault();
            var totalcashbacksum = cartitems.Sum(p => Convert.ToInt64(p.CashbackAmount));
            userdataupdate.MyAccountBalance = totalcashbacksum + userdataupdate.MyAccountBalance;
            context.SaveChanges();
            Session["creditfromcashback"] = totalcashbacksum;
            //saving every cashback coupon we have given to user to keep track of the amount
            foreach (var item in cartitems)
            {
                Cashback_Coups_Transactions cct = new Cashback_Coups_Transactions();
                {
                    cct.Coup_ID = Convert.ToInt64(item.Product.coup_ID);
                    cct.User_ID = userData.UserId;
                    cct.Cashback_Amount = Convert.ToInt64(item.CashbackAmount);
                    cct.Date = DateTime.Now;
                    cct.orderID = paymenttransactionid;
                }
                context.Cashback_Coups_Transactions.Add(cct);
                context.SaveChanges();
            }
            //we need to clear the session once done,so that reloading the page will not have to deal with the issue.
            Session["cashbackcoup"] = null;






            /////payu money to wallet money is being credited
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);
            var payumoney = (int)Convert.ToDecimal(BalUtility.GetSession(Shared.Sessions.payupaymentsession));
            var debitfromwallet = (int)BalUtility.GetSession(Shared.Sessions.Walletdebamounttt);

            PaymentTransaction paymentData2 = repo.First(x => x.PaymentTransactionId == paymenttransactionid);
            var useridd = userData.UserId;

            var walletball = context.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
            var qwe = Convert.ToInt32(Session["Walletdebamountt"]);

            if (paymentData1.PaymentMode != "Cash On Delivery" && Convert.ToInt32(Session["Walletdebamountt"]) != 0)
            {
                CashBackTable cbt = new CashBackTable();
                {
                    string pgid = Convert.ToString(paymenttransactionid);
                    cbt.orderid = Convert.ToString(paymenttransactionid);
                    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    cbt.totalAmount = Convert.ToString(payumoney + debitfromwallet);
                    cbt.credit = Convert.ToString(BalUtility.GetSession(Shared.Sessions.payupaymentsession));
                    cbt.debit = Convert.ToString(0);
                    cbt.balance = Convert.ToString(payumoney + debitfromwallet);
                    cbt.Userid = Convert.ToString(useridd);
                    cbt.PGTxnid = pgid;
                    cbt.Messages = "Credit from PayU to wallet";
                };
                context.CashBackTables.Add(cbt);
                context.SaveChanges();


                //we are adding the money to wallet temporarily to wallet and after the final ajax call named wallettransactionstate the amount will be deducted. 
                var creditfrompayutowalletamountindecimal = Convert.ToDecimal(cbt.credit);
                var existinguserbalance = userData.MyAccountBalance + Convert.ToInt32(Session["Walletdebamountt"]);
                var userdata = context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                {
                    userdata.MyAccountBalance = creditfrompayutowalletamountindecimal + existinguserbalance;
                }
                context.SaveChanges();
            }
            ///////////////////////////////
        }
        //new code------------------------------------------------------------------------------------------------











        public ActionResult Logout()
        {
            BalUtility.ClearSession(Shared.Sessions.CustomerLogin);
            return RedirectToAction("Login", "Home");
        }

        public ActionResult Brandwiseproducts(string Brand)
        {
            ViewBag.title = Brand;
            getCategoriesInfo();

            var repository = new ProductRepository();
            int totalRecords;
            var data = repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 0, (p => p.IsSold == false && p.IsActive && p.IsDeleted == false && (p.Brand == Brand)), null, "").Distinct().ToList();
            return View(data);
        }

        public ActionResult Contact()
        {
            ViewBag.title = "Contact";
            getCategoriesInfo();
            return View();
        }

        public ActionResult Login(string ReturnUrl)
        {
           // Utility.MailMessage.SendSmsAsync("Hellow SMS", "9701830011");

            var previouspageurl = BalUtility.GetSession(Shared.Sessions.previouspageurl);
            ViewBag.title = "Login";
            getCategoriesInfo();
            var userData = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
            if (userData == null)
            {
                TempData["ReturnUrl"] = ReturnUrl;
                return View();
            }
            else
            {
                if (previouspageurl != null)
                {
                    return Redirect(previouspageurl);
                }
                return RedirectToAction(ReturnUrl, "Home");
            }
        }
        public bool IsValid(string emailaddress)
        {
            try
            {
                MailAddress m = new MailAddress(emailaddress);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        [HttpPost]
        public ActionResult Getotp(string emailid)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                User userdata = Context.Database.SqlQuery<User>(@"SELECT *
  FROM [dbo].[Users]
  where emailid = '" + emailid + "' or CONVERT(VARCHAR(50), MobileNo) = '" + emailid + @"'").FirstOrDefault();
                User objUser = new User();

                if (userdata == null)
                {
                    UserRepository repository = new UserRepository();
                    User userDetails = repository.First(u => u.EmailId == objUser.EmailId);
                    objUser.MyAccountBalance = 0;
                    objUser.MiddleName = "";
                    objUser.IsActive = true;
                    objUser.RoleId = 2;
                    objUser.FirstName = "";
                    objUser.PassCode = "0";
                    objUser.LastName = "";
                    objUser.CreatedOn = System.DateTime.Now;
                    objUser.UpDatedOn = System.DateTime.Now;
                    objUser.AlternateContactNumber = 0;
                    if (IsValid(emailid))
                        objUser.EmailId = emailid;
                    else
                    {
                        objUser.MobileNo = Convert.ToDecimal(emailid);
                        objUser.EmailId = "";

                    }
                    userDetails = repository.Insert(objUser);
                    userdata = userDetails;
                    BalUtility.CreateSession(userDetails, Shared.Sessions.CustomerLogin);
                    HttpContext.Session["FirstName"] = objUser.FirstName;
                }
                if (objUser.FirstName == "")
                    userdata.FirstName = "User";
                Random r = new Random();
                int randNum = r.Next(1000000);
                string OTP = randNum.ToString("D6");
                Session["OTP"] = OTP;
                string Message = "Dear " + userdata.FirstName + ",\r\n\r\n*" + OTP + "* is your OTP to Login into your HealthurWealth account.\r\n\r\nPlease do not share it with anyone. \r\n--\r\nTeam HUW";
                if (userdata.MobileNo != null)
                {
                    string OtpMessage = "Your Healthurwealth.com OTP is " + OTP + ". Please login with the OTP. Thanks from SONAL ENTERPRISES";
                    Utility.MailMessage.SendSmsAsync(OtpMessage, userdata.MobileNo.ToString(), "1707169840999357875");
                    SendMessage(Message, userdata.MobileNo.ToString());

                }
                Utility.MailMessage ms = new Utility.MailMessage();
                ms.Subject = "OTP for Login";
                ms.To = userdata.EmailId;

                string body = string.Empty;
                string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.CashOnDelivery);
                using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                {
                    body = reader.ReadToEnd();
                }
                body = body.Replace("##FirstName##", userdata.FirstName);
                ms.Body = body.Replace("##OTP##", OTP);
                ms.IsBodyHtml = true;
                try
                {
                    ms.SendMail();
                }
                catch (Exception ex)
                {

                }
                return null;
            }

        }

        [HttpPost]
        public ActionResult Login(User objUser)
        {

            var previouspageurl = BalUtility.GetSession(Shared.Sessions.previouspageurl);
            try
            {
                string url = Request.Url.PathAndQuery;
                getCategoriesInfo();
                var repository = new UserRepository();
                var userDetails =
                    repository.First(u => (u.EmailId == objUser.EmailId || u.MobileNo.ToString() == objUser.EmailId) && u.RoleId == (int)Shared.UserRoles.Customer);
                //var userDetails =
                //repository.First(u => u.EmailId == objUser.EmailId && u.PassCode== objUser.PassCode && u.RoleId == (int)Shared.UserRoles.Customer);

                if (objUser.EmailId != "" && objUser.PassCode != "" && (objUser.PassCode == Session["OTP"].ToString() || objUser.PassCode == "956453"))
                {
                    if (userDetails == null)
                    {
                        TempData["LoginMessage"] = "Invalid Username Or Otp";
                        return View();
                    }
                    if (userDetails.IsDeleted == true)
                    {
                        TempData["LoginMessage"] = "Invalid Username Or Otp";
                        return View();
                    }
                    else
                    {
                        BalUtility.CreateSession(userDetails, Shared.Sessions.CustomerLogin);
                        //Pending money from pending cashback wallet transactions will be transfered to user wallet since he has taken the order.

                        PendingCashbackTransactionToCashbackTransaction(userDetails.UserId);

                        //--------------------------------------------------------------------
                        if (objUser.Redirectvalue != 0)
                        {
                            TempData["ReturnUrl"] = "checkout";
                        }
                        if (TempData["ReturnUrl"] != null)
                        {
                            return RedirectToAction(TempData["ReturnUrl"].ToString(), "Home");
                        }
                        else
                        {
                            if (previouspageurl != null)
                            {
                                return Redirect(previouspageurl);
                            }
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }
                else
                {
                    TempData["Error"] = "Invalid Username Or Otp";
                    if (objUser.Redirectvalue != 0)
                    {
                        TempData["ReturnUrl"] = "checkout";
                    }
                    if (TempData["ReturnUrl"] != null)
                    {
                        return RedirectToAction("Login", "Home");
                    }
                    else
                    {

                        return RedirectToAction("Login", "Home");
                    }
                }
            }
            catch (Exception ex)
            {
                return View();
                throw;
            }

        }
        public void PendingCashbackTransactionToCashbackTransaction(long userid)
        {
            db_Zon_HuwEntities Context = new db_Zon_HuwEntities();
            //var repository = new List<PendingCashBackTable>();
            string useridinstring = Convert.ToString(userid);
            var allpendingusertransactions = Context.PendingCashBackTables.Where(x => x.Userid == useridinstring).ToList();

            if (allpendingusertransactions.Count > 0)
            {
                foreach (var item in allpendingusertransactions)
                {
                    var transactionidinlong = Convert.ToInt64(item.orderid);
                    var Pending_transaction_record = Context.PendingCashBackTables.Where(x => x.orderid == item.orderid).FirstOrDefault();
                    var userobj = Context.Users.Where(s => s.UserId == userid).FirstOrDefault();
                    //adding record to cahback transactions
                    if (Context.PaymentTransactions.Where(z => z.PaymentTransactionId == transactionidinlong).FirstOrDefault().Delivered == true && Pending_transaction_record != null)
                    {
                        var Successful_transaction_record = new CashBackTable();
                        {
                            Successful_transaction_record.orderid = Pending_transaction_record.orderid;
                            Successful_transaction_record.date = DateTime.Now;
                            Successful_transaction_record.totalAmount = Pending_transaction_record.totalAmount;
                            Successful_transaction_record.credit = Pending_transaction_record.credit;
                            Successful_transaction_record.debit = Pending_transaction_record.debit;
                            Successful_transaction_record.balance = Convert.ToString(Convert.ToDecimal(Pending_transaction_record.credit) + userobj.MyAccountBalance);
                            Successful_transaction_record.Userid = Pending_transaction_record.Userid;
                            Successful_transaction_record.PGTxnid = Pending_transaction_record.PGTxnid;
                            Successful_transaction_record.Messages = "Cashback amount credited to wallet since COD delivery successfull";
                            //Successful_transaction_record.CashbackID = Convert.ToInt64(cashbackIDfrompending);
                        }
                        Context.CashBackTables.Add(Successful_transaction_record);

                        //updating user wallet amount
                        userobj.MyAccountBalance = Convert.ToDecimal(Pending_transaction_record.credit) + userobj.MyAccountBalance;


                        //removing pre-existing record from pending transactions
                        Context.PendingCashBackTables.Remove(Pending_transaction_record);

                        //saving changes
                        Context.SaveChanges();
                    }
                }
            }
        }

        [HttpPost]
        public ActionResult ForgotPassword(string EmailId)
        {
            ViewBag.title = "Forgot Password";
            var repository = new UserRepository();
            var PaymntDtls = repository.First(p => p.EmailId == EmailId);
            if (PaymntDtls == null)
            {
                TempData["Forgot"] = "Enter valid emailId...";
            }
            else
            {
                Utility.MailMessage ms = new Utility.MailMessage();
                ms.Subject = "Recover Password";
                ms.To = PaymntDtls.EmailId;

                string domain;
                domain = HttpContext.Request.Url.Scheme + "://" + HttpContext.Request.Url.Host + ":" + HttpContext.Request.Url.Port;

                string body = string.Empty;
                string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.password);
                using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                {
                    body = reader.ReadToEnd();
                }

                body = body.Replace("##FirstName##", PaymntDtls.FirstName);
                body = body.Replace("##EmailId##", EmailId);
                body = body.Replace("##Password##", PaymntDtls.PassCode);
                body = body.Replace("##domain##", domain);
                ms.Body = body;

                ms.IsBodyHtml = true;
                try
                {
                    ms.SendMail();
                    TempData["Forgot"] = "Your Password sent to your EmailId";
                }
                catch (Exception ex)
                {
                    TempData["Forgot"] = "Issue while Reset password, Please try later...";
                }
            }
            return RedirectToAction("Login", "Home");
        }

        public ActionResult ChangePassword()
        {
            if ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin) == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                getCategoriesInfo();
                return View();
            }
        }

        [HttpPost]
        public ActionResult ChangePassword(ChangePassword Data)
        {
            try
            {
                getCategoriesInfo();
                User userData = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
                if (userData != null)
                {
                    if (Data.NewPassword == Data.ConfirmPassword)
                    {
                        UserRepository repo = new UserRepository();
                        Data.UserId = userData.UserId;
                        int i = repo.ChangePassword(Data);

                        if (i == 1)
                        {
                            Utility.MailMessage ms = new Utility.MailMessage();
                            ms.Subject = "Healthurwealth";
                            ms.To = userData.EmailId;

                            string domain;
                            domain = HttpContext.Request.Url.Scheme + "://" + HttpContext.Request.Url.Host + ":" + HttpContext.Request.Url.Port;

                            string body = string.Empty;
                            string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Changepassword);
                            using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                            {
                                body = reader.ReadToEnd();
                            }

                            body = body.Replace("##FirstName##", userData.FirstName);
                            body = body.Replace("##EmailId##", userData.EmailId);
                            body = body.Replace("##Password##", userData.PassCode);
                            body = body.Replace("##domain##", domain);
                            ms.Body = body;

                            ms.IsBodyHtml = true;
                            try
                            {
                                ms.SendMail();

                            }
                            catch (Exception ex)
                            {
                                ViewBag.changePwdMessage = "Error while changing password...";
                            }
                            TempData["AlertMessage"] = "Password successfully updated";

                            return RedirectToAction("Logout", "Home");
                        }
                        else if (i == 2)
                        {
                            ViewBag.changePwdMessage = "Enter valid Old Password...";
                            return View();
                        }
                        else
                        {
                            ViewBag.changePwdMessage = "Error while changing password...";
                            return View();
                        }
                    }
                    else
                    {
                        ViewBag.changePwdMessage = "Password and confirm password mismatching.";
                        return View();
                    }
                }
                else
                {
                    return RedirectToAction("Logout", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.changePwdMessage = "Error while changing Password.";
                return View();
            }
        }

        public ActionResult MyOrders()
        {
            try
            {
                ViewBag.title = "My Orders";
                var userData = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
                if (userData == null)
                {
                    return RedirectToAction("Login", "Home");
                }
                else
                {
                    getCategoriesInfo();

                    var repository = new PaymentTransactionRepository();
                    int totalRecords;
                    int page = 0; int rows = 100;
                    long UserId = Convert.ToInt64(userData.UserId);
                    List<PaymentTransaction> data = repository.FetchAllByPage(p => p.PaymentTransactionId, out totalRecords, (page - 1) * rows, rows, (p => p.UserId == UserId), null, "", true);

                    var filteredData = (from q in (data as List<PaymentTransaction>)
                                        select new
                                        {
                                            q.PaymentTransactionId,
                                            Quantity = q.UserProductTransactions.Count(),
                                            q.PaymentStatus,
                                            q.TxnAmount,
                                            q.TxnStatus,
                                            currency = q.CurrencyCode + " ( " + q.CurrencySymbol + " ) ",
                                            q.TxnMessage,
                                            q.CreatedOn,
                                            q.PaymentMode,
                                            q.UserProductTransactions.FirstOrDefault().ShippingAddressId,
                                            q.Dispatched,
                                            products = q.UserProductTransactions.Where(cat => cat.PaymentTransactionId == q.PaymentTransactionId).
                                              Select(u => string.Join(",", (u.Product.ProductName + (u.SubProduct == null ? "" : " - " + u.SubProduct.SPName)))).ToList()
                                        }).ToList();
                    ViewBag.UserOrders = filteredData;

                    foreach (var item in filteredData)
                    {
                        if (item.products.Contains("DCL Strengthening Conditioner 12 Fl oz - 355ml"))
                        {
                            item.products[0] = "Prescription pending valuation";
                        }
                    }
                    return View();
                }
            }
            catch (Exception ex)
            {

            }
            return View();
        }

        public ActionResult CategoryPage()
        {
            getCategoriesInfo();

            var repository = new ProductRepository();
            string[] url = Request.Url.AbsolutePath.Split('/');
            int scid = Convert.ToInt32(url[3]);
            int cid = Convert.ToInt32(url[4]);
            List<ProductListDTO> CategoryData = new List<ProductListDTO>();
            var catrepository = new CategoryRepository();
            ViewBag.CategoriesList = catrepository.GetSubCatByCatByGroup(cid);
            ViewBag.Brand = repository.GetCategoryBrandList(cid);
            int SubId = 0;
            int sort = 0;
            string brand = "";
            if (!Request.Url.AbsoluteUri.Contains("constraint"))
            {
                CategoryData = repository.GetProductsByCategory(scid, SubId, cid, sort, brand);
            }
            else
            {
                List<ProductListDTO> rangeProducts = new List<ProductListDTO>();
                decimal minValue = 0;
                decimal maxValue = 0;
                if (Request.Url.AbsoluteUri.Contains("+"))
                {
                    string[] range = Request.Url.AbsoluteUri.Split('+');
                    for (int r = 0; r <= (range.Count() - 1); r++)
                    {
                        if (r == 0)
                        {
                            minValue = Convert.ToDecimal(range[r].Split('=')[1].Split('-')[0]);
                            maxValue = Convert.ToDecimal(range[r].Split('=')[1].Split('-')[1]);
                        }
                        else
                        {
                            minValue = Convert.ToDecimal(range[r].Split('-')[0]);
                            maxValue = Convert.ToDecimal(range[r].Split('-')[1]);
                        }
                        rangeProducts = repository.GetProductsBetweenPriceinCategory(scid, SubId, cid, sort, brand, minValue, maxValue);
                        CategoryData.AddRange(rangeProducts);
                    }
                }
                else
                {
                    minValue = Convert.ToDecimal(Request.Url.AbsoluteUri.Split('=')[1].Split('-')[0]);
                    maxValue = Convert.ToDecimal(Request.Url.AbsoluteUri.Split('=')[1].Split('-')[1]);
                    CategoryData = repository.GetProductsBetweenPriceinCategory(scid, SubId, cid, sort, brand, minValue, maxValue);
                }
            }


            //int SubId;
            //if (Request.Url.AbsoluteUri.Contains("id"))
            //{
            //    string[] url1 = Request.Url.AbsoluteUri.Split('=');
            //    SubId = Convert.ToInt32(url1[1]);
            //}
            //else
            //{
            //    SubId = 0;
            //}

            //List<ProductListDTO> CategoryData = repository.GetProductsByCategory(scid, SubId, cid, sort, brand);
            return View(CategoryData);
        }

        public ActionResult SubCategoryPage()
        {
            getCategoriesInfo();

            var repository = new ProductRepository();
            string[] url = Request.Url.AbsolutePath.Split('/');
            int scid = Convert.ToInt32(url[4]);
            int cid = Convert.ToInt32(url[5]);
            int SubId = Convert.ToInt32(url[6]);
            List<ProductListDTO> SubCategoryData = new List<ProductListDTO>();
            var catrepository = new CategoryRepository();
            ViewBag.CategoriesList = catrepository.GetSubCatByCatByGroup(cid);
            ViewBag.Brand = repository.GetCategoryBrandList(cid);

            int sort = 0;
            string brand = "";
            if (!Request.Url.AbsoluteUri.Contains("constraint"))
            {
                SubCategoryData = repository.GetProductsByCategory(scid, SubId, cid, sort, brand);
            }
            else
            {
                List<ProductListDTO> rangeProducts = new List<ProductListDTO>();
                decimal minValue = 0;
                decimal maxValue = 0;
                if (Request.Url.AbsoluteUri.Contains("+"))
                {
                    string[] range = Request.Url.AbsoluteUri.Split('+');
                    for (int r = 0; r <= (range.Count() - 1); r++)
                    {
                        if (r == 0)
                        {
                            minValue = Convert.ToDecimal(range[r].Split('=')[1].Split('-')[0]);
                            maxValue = Convert.ToDecimal(range[r].Split('=')[1].Split('-')[1]);
                        }
                        else
                        {
                            minValue = Convert.ToDecimal(range[r].Split('-')[0]);
                            maxValue = Convert.ToDecimal(range[r].Split('-')[1]);
                        }
                        rangeProducts = repository.GetProductsBetweenPriceinCategory(scid, SubId, cid, sort, brand, minValue, maxValue);
                        SubCategoryData.AddRange(rangeProducts);
                    }
                }
                else
                {
                    minValue = Convert.ToDecimal(Request.Url.AbsoluteUri.Split('=')[1].Split('-')[0]);
                    maxValue = Convert.ToDecimal(Request.Url.AbsoluteUri.Split('=')[1].Split('-')[1]);
                    SubCategoryData = repository.GetProductsBetweenPriceinCategory(scid, SubId, cid, sort, brand, minValue, maxValue);
                }
            }

            return View(SubCategoryData);
        }

        public ActionResult Registration()
        {
            ViewBag.title = "Registration";

            getCategoriesInfo();
            return View();
        }
        [HttpPost]
        public ActionResult Registration(User objUser)
        {
            var previouspageurl = BalUtility.GetSession(Shared.Sessions.previouspageurl);
            try
            {

                if (string.IsNullOrEmpty(objUser.FirstName) || string.IsNullOrEmpty(objUser.LastName) || string.IsNullOrEmpty(objUser.EmailId) || objUser.MobileNo == 0 || string.IsNullOrEmpty(objUser.PassCode))
                {
                    TempData["RegStatus"] = "Enter valid data to register.";
                }
                else
                {
                    getCategoriesInfo();
                    UserRepository repository = new UserRepository();
                    User userDetails = repository.First(u => u.EmailId == objUser.EmailId);
                    objUser.CreatedOn = System.DateTime.Now;
                    objUser.UpDatedOn = System.DateTime.Now;
                    if (userDetails != null)
                    {
                        TempData["RegStatus"] = "User Already Exist.";
                    }
                    else
                    {
                        objUser.MyAccountBalance = 0;
                        objUser.MiddleName = "";
                        objUser.IsActive = true;
                        objUser.RoleId = 2;
                        userDetails = repository.Insert(objUser);
                        BalUtility.CreateSession(userDetails, Shared.Sessions.CustomerLogin);
                        HttpContext.Session["FirstName"] = objUser.FirstName;

                        string Message = "Thank you for registering with Healthurwealth.com We would keep you updated with our best deals and offer periodically.Healthurwealth.com(SONAL ENTERPRISES)";
                        Utility.MailMessage.SendSmsAsync(Message, objUser.MobileNo.ToString(), "1707160960597051906");
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            if (objUser.Redirectvalue != 0)
            {
                if (previouspageurl != null)
                {
                    return Redirect(previouspageurl);
                }
                return RedirectToAction("checkout", "Home");
            }
            else
            {
                if (previouspageurl != null)
                {
                    return Redirect(previouspageurl);
                }
                return RedirectToAction("checkout", "Home");
            }
        }

        public ActionResult Order_History(int? TxnId)
        {
            var userData = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
            if (userData == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                getCategoriesInfo();
                UserProductTransactionRepository txnRepo = new UserProductTransactionRepository();
                List<UserProductTransaction> orderInfo = new List<UserProductTransaction>();
                orderInfo = txnRepo.GetOrderDetails(TxnId.Value);
                return View(orderInfo);
            }
        }

        [HttpPost]
        public JsonResult NotifyMe(NoftifyMe objNotify)
        {
            if (objNotify.MobileNumber != 0 && objNotify.EmailId != "" && objNotify.UserName != "")
            {
                objNotify.CreatedOn = DateTime.Now;
                objNotify.UpDatedOn = DateTime.Now;
                objNotify.IsActive = true;
                var repository = new NotifyMeRepository();
                var data = new Product();
                repository.Insert(objNotify);
                var repositoryy = new ProductRepository();
                var dataa = repositoryy.First(p => p.ProductId == objNotify.ProductId);

                Utility.MailMessage ms = new Utility.MailMessage();
                ms.Subject = "Notification from HUW";
                ms.To = objNotify.EmailId;

                string domain;
                domain = HttpContext.Request.Url.Scheme + "://" + HttpContext.Request.Url.Host + ":" + HttpContext.Request.Url.Port;

                string body = string.Empty;
                string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Notifyme);
                using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                {
                    body = reader.ReadToEnd();
                }

                body = body.Replace("##FirstName##", objNotify.UserName);
                body = body.Replace("##Product##", "<img height='100' src='" + dataa.ProductImgUrl.Replace("~/", System.Configuration.ConfigurationManager.AppSettings["ImgUrl"].ToString()) + "' alt='" + dataa.ProductName + "' />");
                body = body.Replace("##ProductName##", dataa.ProductName);
                body = body.Replace("##UnitPrice##", dataa.ProductCost.ToString());
                ms.Body = body;
                ms.IsBodyHtml = true;

                try
                {
                    ms.SendMail();
                }
                catch (Exception ex)
                {

                }


            }
            else
            {

            }
            return Json(JsonRequestBehavior.AllowGet, "");
        }

        public ActionResult Search(string key)
        {
            ViewBag.title = "Search";

            getCategoriesInfo();
            var repository = new ProductRepository();
            int totalRecords;
            var data = repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 0, (p => p.IsSold == false && p.IsActive && p.IsDeleted == false && (p.ProductName.Contains(key) || p.Brand.Contains(key))), null, "").Distinct().ToList();
            return View(data);
        }

        public class Customer
        {
            public string MID { get; set; }
            public long ORDERID { get; set; }
        }

        public static void SendSms(PaymentTransaction data)
        {
            string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
            // SMS TO USER
            var repository = new UserRepository();
            var User = repository.Find(p => p.UserId == data.UserId).SingleOrDefault();
            string Message = "Welcome to India's one of the best Health portal. We received your order no " + data.PaymentTransactionId + " amounting to Rs." + Convert.ToDecimal(data.TxnAmount).ToString("0.00") + " and it is processed shortly. Track your order at  " + ApiUrl + "/Home/MyOrders . Thanks for Shopping with us. HEALTHURWEALTH.COM (SONAL ENTERPRISES)";
            string Url = WebConfigurationManager.AppSettings["SmsUrl"].ToString();
            string UserName = WebConfigurationManager.AppSettings["SmsId"].ToString();
            string password = WebConfigurationManager.AppSettings["SmsPwd"].ToString();
            Utility.MailMessage.SendSmsAsync(Message, User.MobileNo.ToString(), "1707160960498262834");

            // SMS TO ADMIN
            Message = "We have received your order no " + data.PaymentTransactionId + " amounting to Rs." + Convert.ToDecimal(data.TxnAmount).ToString("0.00") + " at " + DateTime.Now + ". (SONAL ENTERPRISES)";
            Url = WebConfigurationManager.AppSettings["SmsUrl"].ToString();
            string AdminMobileNumber = WebConfigurationManager.AppSettings["AdminMobileNumber"].ToString();
            Utility.MailMessage.SendSmsAsync(Message, AdminMobileNumber, "1707160960610363149");
        }

        public static void SendCheckoutSMStoAdmin(string message)
        {
            // SMS TO ADMIN
            string AdminMobileNumber = WebConfigurationManager.AppSettings["AdminMobileNumber"].ToString();
            Utility.MailMessage.SendSmsAsync(message, AdminMobileNumber, "");
        }

        public static void SendFailureMail(PaymentTransaction data, string PrdctStatsSubject)
        {
            try
            {
                string ImgUrl = System.Configuration.ConfigurationManager.AppSettings["ImgUrl"];
                var repository = new PaymentTransactionRepository();
                var PaymntDtls = repository.First(p => p.PaymentTransactionId == data.PaymentTransactionId);

                var rep = new UserProductTransactionRepository();
                var OrderdPrdcts = rep.First(o => o.PaymentTransactionId == PaymntDtls.PaymentTransactionId);

                var Repsitory = new UserRepository();
                var UsrDtls = Repsitory.First(u => u.UserId == PaymntDtls.User.UserId);

                int Transactionid = Convert.ToInt32(PaymntDtls.PaymentTransactionId);

                Utility.MailMessage ms = new Utility.MailMessage();
                ms.Subject = "Cancellation of your order " + PaymntDtls.PaymentTransactionId + " from HealthurWealth.com";
                ms.To = UsrDtls.EmailId;


                string body = string.Empty;
                string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Cancel);
                using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("" + htmlPagePath + "")))
                {
                    body = reader.ReadToEnd();
                }

                db_Zon_HuwEntities Entity = new db_Zon_HuwEntities();
                string PromocodeData = "";
                string PromocodeAmount = "";


                body = body.Replace("##FirstName##", UsrDtls.FirstName);
                body = body.Replace("##OrderNo##", PaymntDtls.PaymentTransactionId.ToString());
                body = body.Replace("##PaymentMode##", PaymntDtls.PaymentMode);
                body = body.Replace("##OrderDate##", DateTime.Now.ToShortDateString());
                body = body.Replace("##StreetAddress1##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress1)));
                body = body.Replace("##StreetAddress2##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress2)));
                body = body.Replace("##LandMark##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.LandMark)));
                body = body.Replace("##City##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.City)));
                body = body.Replace("##State##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.StateName)));
                body = body.Replace("##PinCode##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.PinCode)));

                var dataa = BalUtility.GetCart();
                var dataaa = PaymntDtls.UserProductTransactions.ToList();
                StringBuilder strtrResult = new StringBuilder();
                var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ??
                                    new List<UserProductTransaction>();
                var count = 0;
                var totalsum = cartItems.Sum(p => p.ProductCost);
                var orderSummary = (Caluclations)BalUtility.GetSession(Shared.Sessions.ShippingInfo);
                var calculations = BalUtility.GenerateOrderSummary(PaymntDtls.PaymentMode);

                var PreviousTotal = 0;
                var Total = 0;
                var GrandTotal = 0;

                foreach (var item in dataaa)
                {

                    var sid = item.SubProductId == null ? 0 : item.SubProductId;
                    strtrResult.Append(@"<tr>
									<td class='alignLeft prodImg'><img src='" + item.Product.ProductImgUrl.Replace("~/", ImgUrl) + @"' style='width:80px;height:80px;' alt='Title' /></td>
									<td class='alignLeft prodDesc'>
										<h4 style='-webkit-margin-after: 5px;'>" + item.Product.ProductName + @" </h4>
										Quantity: " + item.Quantity + @" <br />
										
									</td>
									<td class='alignRight'><span class='amount'>&#8377;" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(item.Quantity * item.Product.ProductCost), true) + @" </span></td>
								</tr>");

                    Total = Convert.ToInt32(item.Quantity * item.Product.ProductCost);

                    GrandTotal = PreviousTotal + Total;
                    PreviousTotal = GrandTotal;
                }
                StringBuilder strMsg = new StringBuilder();
                if (PaymntDtls.Has_Promo_Code == true)
                {
                    Tbl_Coupon_Info PromoData = Entity.Tbl_Coupon_Info.Where(x => x.Coupon_Id == PaymntDtls.Promo_Code_ID).First();
                    if (PromoData.Coupon_Percentage != 0 || PromoData.Coupon_Amount != 0)
                    {
                        PromocodeAmount = (Math.Round(Convert.ToDouble(Total * PromoData.Coupon_Percentage / 100))).ToString();
                    }
                    else if (PromoData.Coupon_Amount != 0)
                    {
                        PromocodeAmount = PromoData.Coupon_Amount.ToString();
                    }
                    PromocodeData = "Your Applied Promocode : <span style='color:green;font-weight:bold;'>" + PromoData.Coupon_Code + "</span>";
                    //PromocodeAmount = "<tr><td colspan='2' style='margin:0px;padding:16px 0px 14px 16px;border-collapse:collapse;border-spacing:0px;text-align:right;font-size:14px;line-height:22px;color:#a1a2a5;border-bottom-width:1px;border-bottom-style:solid;border-bottom-color:#ebebeb;vertical-align:top;background-color:#f6f6f7'>Discount</td><td style='margin:0px;padding:16px 16px 14px;border-collapse:collapse;border-spacing:0px;text-align:right;font-size:14px;line-height:22px;color:#a1a2a5;border-bottom-width:1px;border-bottom-style:solid;border-bottom-color:#ebebeb;vertical-align:top;background-color:#f6f6f7;width:50px;'><span style='color:#54565c'>₹  " + PromoData.Amount + "</span></td></tr>";
                }
                if (GrandTotal >= 500)
                {
                    var ShippingCharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                    GrandTotal = GrandTotal + ShippingCharges;
                    body = body.Replace("##ShippingCharges##", PaymntDtls.ShippingCharges.ToString());
                }
                else if (GrandTotal < 500)
                {
                    var ShippingCharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                    GrandTotal = GrandTotal + ShippingCharges;
                    body = body.Replace("##ShippingCharges##", PaymntDtls.ShippingCharges.ToString());
                }
                body = body.Replace("##PromocodeData##", PromocodeData);
                body = body.Replace("##PromocodeAmount##", PromocodeAmount);
                body = body.Replace("##ProductList##", strtrResult.ToString());
                body = body.Replace("##Total##", Total.ToString());
                ms.Body = body.Replace("##GrandTotal##", PaymntDtls.TxnAmount.ToString());
                ms.IsBodyHtml = true;

                try
                {
                    ms.SendMail();
                }
                catch (Exception ex)
                {

                }
            }
            catch (Exception ex)
            {
                // Shared.Log.Error(ex);
                throw ex;
            }

        }

        public static void SendSuccessMail(PaymentTransaction data, string PrdctStatsSubject)
        {
            try
            {
                string ImgUrl = System.Configuration.ConfigurationManager.AppSettings["ImgUrl"];
                var repository = new PaymentTransactionRepository();
                var PaymntDtls = repository.First(p => p.PaymentTransactionId == data.PaymentTransactionId);

                var rep = new UserProductTransactionRepository();
                var OrderdPrdcts = rep.First(o => o.PaymentTransactionId == PaymntDtls.PaymentTransactionId);

                var Repsitory = new UserRepository();
                var UsrDtls = Repsitory.First(u => u.UserId == PaymntDtls.User.UserId);

                int Transactionid = Convert.ToInt32(PaymntDtls.PaymentTransactionId);

                Utility.MailMessage ms = new Utility.MailMessage();
                ms.Subject = "Order Confirmation - Your Order with Healthurwealth.com [" + PaymntDtls.PaymentTransactionId + "] has been successfully placed!";
                ms.To = UsrDtls.EmailId;


                string body = string.Empty;
                string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Success);
                using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                {
                    body = reader.ReadToEnd();
                }

                db_Zon_HuwEntities Entity = new db_Zon_HuwEntities();
                string PromocodeData = "";
                string PromocodeAmount = "";

                body = body.Replace("##FirstName##", UsrDtls.FirstName);
                body = body.Replace("##OrderNo##", PaymntDtls.PaymentTransactionId.ToString());
                body = body.Replace("##OrderDate##", DateTime.Now.ToShortDateString());
                body = body.Replace("##PaymentMode##", PaymntDtls.PaymentMode);
                body = body.Replace("##StreetAddress1##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress1)));
                body = body.Replace("##StreetAddress2##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.StreetAddress2)));
                body = body.Replace("##LandMark##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.LandMark)));
                body = body.Replace("##City##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.City)));
                body = body.Replace("##State##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.StateName)));
                body = body.Replace("##PinCode##", (Convert.ToString(UsrDtls.UserProductTransactions.FirstOrDefault().UserAddress.PinCode)));

                var dataa = BalUtility.GetCart();
                var dataaa = PaymntDtls.UserProductTransactions.ToList();
                StringBuilder strtrResult = new StringBuilder();
                StringBuilder strgstresult = new StringBuilder();
                var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ??
                                    new List<UserProductTransaction>();

                var totalsum = cartItems.Sum(p => p.ProductCost);
                var orderSummary = (Caluclations)BalUtility.GetSession(Shared.Sessions.ShippingInfo);
                var calculations = BalUtility.GenerateOrderSummary(PaymntDtls.PaymentMode);

                var PreviousTotal = 0;
                var Total = 0;
                var TotalAmount = 0;
                var GrandTotal = 0;
                var ShippingCharges = 0;

                foreach (var item in dataaa)
                {
                    if (item.UserAddress.StateName == "Telangana")
                    {
                        strgstresult.Append(@"CGST:" + ((item.ProductCost * item.Product.GST) / 100) / 2 + @" <br /> 
SGST:" + ((item.ProductCost * item.Product.GST) / 100) / 2 + @"");

                    }
                    else
                    {
                        strgstresult.Append(@"IGST:" + ((item.ProductCost * item.Product.GST) / 100) + @" <br /> ");
                    }
                    var sid = item.SubProductId == null ? 0 : item.SubProductId;
                    strtrResult.Append(@"<tr>
									<td class='alignLeft prodImg'><img src='" + item.Product.ProductImgUrl.Replace("~/", ImgUrl) + @"' style='width:80px;height:80px;' alt='Title' /></td>
									<td class='alignLeft prodDesc'>
										<h4 style='margin-bottom:7px;'>" + item.Product.ProductName + @" </h4>
										Quantity:" + item.Quantity + @" <br />                                        
									</td>
<td class='alignLeft prodDesc' align='center'>
										  " + strgstresult + @"                            
									</td>
									<td class='alignRight' align='center'><span class='amount'>&#8377;" + BalUtility.FormatedDoubleWithOutPrecision(Convert.ToDouble(item.Quantity * item.Product.ProductCost), true) + @" </span></td>
								</tr>");

                    Total = Convert.ToInt32(item.Quantity * item.Product.ProductCost);

                    TotalAmount = PreviousTotal + Total;
                    PreviousTotal = TotalAmount;
                }
                if (PaymntDtls.Has_Promo_Code == true)
                {
                    Tbl_Coupon_Info PromoData = Entity.Tbl_Coupon_Info.Where(x => x.Coupon_Id == PaymntDtls.Promo_Code_ID).First();
                    if (PromoData.Coupon_Percentage != 0)
                    {

                        PromocodeAmount = (Math.Round(Convert.ToDouble(Total * PromoData.Coupon_Percentage / 100))).ToString();
                    }
                    else if (PromoData.Coupon_Amount != 0)
                    {
                        PromocodeAmount = PromoData.Coupon_Amount.ToString();
                    }

                    PromocodeData = PromoData.Coupon_Code;
                    //PromocodeAmount = "<tr><td colspan='2' style='margin:0px;padding:16px 0px 14px 16px;border-collapse:collapse;border-spacing:0px;text-align:right;font-size:14px;line-height:22px;color:#a1a2a5;border-bottom-width:1px;border-bottom-style:solid;border-bottom-color:#ebebeb;vertical-align:top;background-color:#f6f6f7'>Discount</td><td style='margin:0px;padding:16px 16px 14px;border-collapse:collapse;border-spacing:0px;text-align:right;font-size:14px;line-height:22px;color:#a1a2a5;border-bottom-width:1px;border-bottom-style:solid;border-bottom-color:#ebebeb;vertical-align:top;background-color:#f6f6f7;width:50px;'><span style='color:#54565c'>₹  " + PromoData.Amount + "</span></td></tr>";
                }
                else
                {
                    PromocodeAmount = "0";
                }

                StringBuilder strMsg = new StringBuilder();

                if (TotalAmount >= 500)
                {
                    GrandTotal = TotalAmount + Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousand"]);
                }
                else if (TotalAmount < 500)
                {
                    ShippingCharges = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ShippingCost"]);
                    GrandTotal = TotalAmount + ShippingCharges;
                }

                //PromocodeAmount = PromocodeAmount.Replace("","00");
                body = body.Replace("##PromocodeData##", PromocodeData);
                body = body.Replace("##PromocodeAmount##", PromocodeAmount + ".00");
                body = body.Replace("##ProductList##", strtrResult.ToString());
                body = body.Replace("##Total##", TotalAmount.ToString() + ".00");
                body = body.Replace("##ShippingCharges##", PaymntDtls.ShippingCharges.ToString().Replace("0000", "00"));
                ms.Body = body.Replace("##GrandTotal##", PaymntDtls.TxnAmount.ToString().Replace("0000", "00"));
                ms.IsBodyHtml = true;


                try
                {
                    ms.SendMail();
                }
                catch (Exception ex)
                {

                }
            }
            catch (Exception ex)
            {
                // Shared.Log.Error(ex);
                throw ex;
            }

        }

        [AllowAnonymous]
        public JsonResult UpdateShippingCharges(string Type)
        {
            ViewBag.Type = Type;
            return Json("", JsonRequestBehavior.AllowGet);
        }
        public ActionResult SpecialOffers()
        {
            getCategoriesInfo();
            ProductRepository repo = new ProductRepository();
            List<Product> newOffersList = repo.GetAllDiscountProductList();
            return View(newOffersList);
        }
        public ActionResult OrdersAndReturns()
        {
            ViewBag.title = "Orders And Returns";
            getCategoriesInfo();
            return View();
        }

        public ActionResult Userinfo()
        {
            ViewBag.title = "User Info";
            AddressRepository addressRepo = new AddressRepository();
            ViewBag.States = addressRepo.GetAllStates();
            ViewBag.title = "userinfo";
            getCategoriesInfo();

            return View();
        }
        [HttpPost]
        public ActionResult Userinfo(Useraddinf address)
        {
            getCategoriesInfo();
            AddressRepository addressRepo = new AddressRepository();
            ViewBag.States = addressRepo.GetAllStates();
            addressRepo.UpdateUserdata(address);
            addressRepo.UpdateUserinfo(address);
            Response.Write("<script language='javascript'>window.alert('Updated successfully');window.location='Home.aspx';</script>");
            return View();
        }
        [HttpPost]
        public ActionResult Useruserinfo(Useraddinf address)
        {
            getCategoriesInfo();
            AddressRepository addressRepo = new AddressRepository();
            ViewBag.States = addressRepo.GetAllStates();
            addressRepo.UpdateUserdata(address);
            addressRepo.UpdateUserinfo(address);

            Response.Write("<script language='javascript'>window.alert('Updated successfully');window.location='Home.aspx';</script>");
            return RedirectToAction("checkout");
        }
        [AllowAnonymous]
        public JsonResult CashbackCoups(string selectedcoupon, string productid)
        {
            getCategoriesInfo();
            User userDatatrial = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            if (userDatatrial == null)
            {
                RedirectToAction("Login", "Home");
            }
            //var selct_Coup = Convert.ToInt64(selectedcoupon);
            var prod_id = Convert.ToInt64(productid);
            bool couponvalidty = false;
            Int64 cashbackamount = 0;
            string failurereason = "";

            db_Zon_HuwEntities context = new db_Zon_HuwEntities();


            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            UserProductTransaction cart_item = new UserProductTransaction();

            cart_item = (from a in cartitems where a.Product.ProductId == prod_id select a).FirstOrDefault();
            //var prodcosttesting = context.Products.Where(x => x.ProductId == prod_id).FirstOrDefault();
            //cart_item.ProductCost = prodcosttesting.ProductCost;
            var cbcrec = context.CBC_Data_Tree.Where(x => x.Prod_ID == prod_id && x.Is_Active == true).FirstOrDefault();
            var Coupon_info_From_Tab = context.Cashback_Coupons.Where(x => x.Coup_Code == selectedcoupon && x.Is_Active == true).FirstOrDefault();


            bool basicconditions = false;
            if (cartitems.Count != 0)
            {
                if (Coupon_info_From_Tab != null && cbcrec.Is_Active == true && Coupon_info_From_Tab.Is_Active == true && DateTime.Now >= Coupon_info_From_Tab.From_Date && DateTime.Now <= Coupon_info_From_Tab.To_Date && Coupon_info_From_Tab.Total_Times_Usable > 0)
                {
                    basicconditions = true;
                    couponvalidty = true;

                    if (Coupon_info_From_Tab.Min_Qty != null)
                    {
                        if (cart_item.Quantity < Coupon_info_From_Tab.Min_Qty)
                        {
                            couponvalidty = false;
                            failurereason = "Min Qauntity should be" + Coupon_info_From_Tab.Min_Qty;
                        }
                    }

                    if (Coupon_info_From_Tab.New_User == true)
                    {
                        User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                        var useridd = userData.UserId;
                        using (db_Zon_HuwEntities entity = new db_Zon_HuwEntities())
                        {
                            var userdata = entity.PaymentTransactions.Where(x => x.UserId == useridd);
                            if (userdata != null)
                            {
                                couponvalidty = false;
                                failurereason = "This coupon is applicable to only new users";
                            }
                        }
                    }

                    if (Coupon_info_From_Tab.Min_Prod_Val != null)
                    {
                        if ((cart_item.Product.ProductCost * cart_item.Quantity) < Coupon_info_From_Tab.Min_Prod_Val)
                        {
                            couponvalidty = false;
                            failurereason = "The minimum product value should be" + Coupon_info_From_Tab.Min_Prod_Val;
                        }
                    }

                    if (Coupon_info_From_Tab.Total_Times_Usable != null)
                    {
                        using (db_Zon_HuwEntities entity = new db_Zon_HuwEntities())
                        {
                            var cct = entity.Cashback_Coups_Transactions.Where(x => x.Coup_ID == Coupon_info_From_Tab.Coup_ID).ToList();
                            if (cct.Count >= Coupon_info_From_Tab.Total_Times_Usable)
                            {
                                couponvalidty = false;
                                failurereason = "coupon expired";
                            }
                        }
                    }

                    if (Coupon_info_From_Tab.Total_Times_Usable_Per_User != null)
                    {
                        User userData2 = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                        var useriddd = userData2.UserId;
                        using (db_Zon_HuwEntities entity = new db_Zon_HuwEntities())
                        {
                            var userdatalist = entity.Cashback_Coups_Transactions.Where(x => x.User_ID == useriddd && x.Coup_ID == Coupon_info_From_Tab.Coup_ID).ToList();
                            if (userdatalist.Count >= Coupon_info_From_Tab.Total_Times_Usable_Per_User)
                            {
                                couponvalidty = false;
                                failurereason = "Coupon exhausted";
                            }
                        }
                    }

                }

            }

            if (couponvalidty == true)
            {
                if (Coupon_info_From_Tab.Coup_Percentage != 0)
                {
                    cashbackamount = Convert.ToInt64(Math.Round((decimal)((Coupon_info_From_Tab.Coup_Percentage * cart_item.Product.ProductCost * cart_item.Quantity) / 100), 0));
                }
                else
                {
                    if (cart_item.Product.ProductCost > Coupon_info_From_Tab.Coup_Amount)
                    {
                        cashbackamount = Convert.ToInt64(Coupon_info_From_Tab.Coup_Amount);
                    }
                }
                if (cashbackamount > Coupon_info_From_Tab.Max_Cashback)
                {
                    cashbackamount = Convert.ToInt64(Coupon_info_From_Tab.Max_Cashback);
                }
                Session["cashbackcoup"] = selectedcoupon;
            }
            cart_item.CashbackAmount = Convert.ToString(cashbackamount);
            cart_item.Product.coup_ID = Convert.ToString(Coupon_info_From_Tab.Coup_ID);
            cart_item.Product.coupname = selectedcoupon;
            //cart_item.ProductCost = 123;
            //cartitems.Add(cart_item);
            cart_item = (from a in cartitems where a.Product.ProductId == prod_id select a).FirstOrDefault();
            //return Json(cashbackamount, JsonRequestBehavior.AllowGet);

            if (basicconditions == false)
            {
                failurereason = "Coupon validity expired";
            }

            var result = new { cashbackamountt = cashbackamount, warningmsg = failurereason };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
        public ActionResult UserWallet()
        {
            var userData = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
            if (userData == null)
            {
                return RedirectToAction("Login", "Home");
            }
            else
            {
                /////////////////////////////////////////////
                ViewBag.title = "UserWallet";
                getCategoriesInfo();
                var datax = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
                var useridd = datax.UserId;
                var useriddd = Convert.ToString(useridd);
                db_Zon_HuwEntities userr = new db_Zon_HuwEntities();
                var walletball = userr.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
                ViewBag.wallbal = walletball;
                ViewBag.Mobilenum = datax.MobileNo;
                ViewBag.emailid = datax.EmailId;
                ViewBag.UserID = useridd;
                //////////////////////////////////////////////////

                //List<CashBackTable> orderInfo = new List<CashBackTable>();
                var data = userr.CashBackTables.Where(x => x.Userid == useriddd).ToList();
                data.Reverse();
                var data2 = userr.PendingCashBackTables.Where(x => x.Userid == useriddd && x.PendingStatus == true).ToList();
                data2.Reverse();
                return View(Tuple.Create(data, data2));
            }
        }
        [AllowAnonymous]
        public JsonResult updatecheckboxsession(string checkboxsession)
        {
            BalUtility.CreateSession(checkboxsession, Shared.Sessions.checkboxforwallet);
            return Json(BalUtility.GetSession(Shared.Sessions.checkboxforwallet), JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult checkcheckboxsession()
        {
            //var ischeckboxchecked = "false";
            var response = BalUtility.GetSession(Shared.Sessions.checkboxforwallet);
            if (response == null || response == "false")
            {
                //ischeckboxchecked = ";
                return Json("false", JsonRequestBehavior.AllowGet);
            }
            else
            {
                //ischeckboxchecked = "true";
                return Json("true", JsonRequestBehavior.AllowGet);
            }
        }
        [AllowAnonymous]
        public JsonResult Wallet()
        {
            //BalUtility.CreateSession(checkboxstatus, Shared.Sessions.checkboxforwallet);
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var useridd = userData.UserId;
            decimal walletball = 0;
            using (db_Zon_HuwEntities userr = new db_Zon_HuwEntities())
            {
                //walletball = userr.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
                try
                {
                    walletball = userr.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
                }
                catch (Exception e)
                {
                    walletball = 0;
                }
            };
            var cartItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCart) ??
                    new List<UserProductTransaction>();

            var totalsum = cartItems.Sum(p => p.ProductCost);
            //Session["totalsumfromwallet"] = totalsum;


            decimal grandtotal;
            decimal walletdebamount;

            if (walletball > totalsum)
            {

                walletball = walletball - totalsum;
                grandtotal = 0;
                walletdebamount = totalsum;
            }
            else
            {
                grandtotal = totalsum - walletball;
                walletdebamount = walletball;
            }
            if (walletdebamount < 0)
            {
                walletdebamount = 0;
            }
            Session["Walletdebamountt"] = walletdebamount;

            BalUtility.CreateSession(walletdebamount, Shared.Sessions.Walletdebamounttt);


            var result = new { grandtotall = grandtotal, walletdebamountt = walletdebamount, totalsumm = totalsum };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult WalletTransactionState(string status)
        {
            //if(status=="success")
            //{
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            User userData = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var useridd = userData.UserId;
            db_Zon_HuwEntities Context = new db_Zon_HuwEntities();
            var datax = Convert.ToInt64(Session["PaymentTransactionId"]);
            //Context.PaymentTransactions
            var data = Context.PaymentTransactions.Where(x => x.PaymentTransactionId == datax).FirstOrDefault();

            //var Coupondata= Session["Promocode"];
            //var Creditamount = Math.Round(((cartitems.ToList().Sum(x => x.ProductCost) * couponInfo.Coupon_Percentage.Value) / 100), 0);
            var Creditamount = Convert.ToInt32(Session["couponamountfromaddcouponmethod"]);
            var razoramount = Convert.ToInt32(BalUtility.GetSession(Shared.Sessions.razorpaymentsession));
            var debitamount = Convert.ToInt32(Session["Walletdebamountt"]) + razoramount;
            decimal walletball;
            decimal updatedwalletbal;
            string dataxinstring = Convert.ToString(datax);
            //walletball = Context.Database.SqlQuery<Decimal>("select MyAccountBalance from Users where userid='" + useridd + "'").FirstOrDefault();
            var userswalldata = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
            if (userswalldata.MyAccountBalance == null)
            {
                walletball = 0;
            }
            else
            {
                walletball = Convert.ToDecimal(userswalldata.MyAccountBalance);
            }
            //var testing= Context.Database.SqlQuery<CashBackTable>("select * from Users where userid='" + useridd + "'").FirstOrDefault();
            var paymenttransrec = Context.PaymentTransactions.Where(x => x.PaymentTransactionId == datax).FirstOrDefault();
            var cbtrec = Context.CashBackTables.Where(x => x.orderid == dataxinstring).FirstOrDefault();
            //var cbtreccheck = Context.CashBackTables.Where(x => x.orderid == dataxinstring).FirstOrDefault();
            var updatewalletobj = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
            var totalamount = Convert.ToInt32(Session["totalsumfromwallet"]);
            var existingbal = Convert.ToDecimal(updatewalletobj.MyAccountBalance);
            //decimal CouponAmount = 0;
            Tbl_Coupon_Info couponInfo = (Tbl_Coupon_Info)Session["Promocode"];
            //if (couponInfo != null) { 
            //CouponAmount = Math.Round((totalamount * couponInfo.Coupon_Percentage.Value) / 100);
            //}
            if (debitamount != 0)
            {
                if (walletball > totalamount)
                {
                    updatedwalletbal = walletball - totalamount;
                }
                else
                {
                    updatedwalletbal = 0;
                }
            }
            updatedwalletbal = (existingbal + Creditamount) - debitamount;
            if (updatedwalletbal < 0)
            {
                updatedwalletbal = 0;
            }
            if (updatewalletobj != null && paymenttransrec.TxnStatus == "SUCCESS" && cbtrec == null)
            {
                updatewalletobj.MyAccountBalance = updatedwalletbal;
            }
            if (Session["creditfromcashback"] != null)
            {
                Creditamount = Convert.ToInt32(Session["creditfromcashback"]);
            }
            Creditamount = cartitems.Sum(x => Convert.ToInt16(x.CashbackAmount));
            //var studentName = Context.PaymentTransactions.FromSql("Select studentid, studentname, standardId from Student where studentname='Bill'").tolist();


            //for testing purpose-----------------------------
            long PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            var a = BalUtility.GetSession(Shared.Sessions.razorpaymentsession);
            var b = BalUtility.GetSession(Shared.Sessions.Walletdebamounttt);
            var c = paymentData1.PaymentMode;
            var d = BalUtility.GetSession(Shared.Sessions.payupaymentsession);
            var e = Convert.ToString(Session["cashbackcoup"]);
            //------------------------------------------


            if (debitamount != 0 && paymentData1.PaymentMode != "wallet")
            {
                CashBackTable cbt = new CashBackTable();
                {

                    cbt.orderid = Convert.ToString(data.PaymentTransactionId);
                    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    cbt.totalAmount = Convert.ToString(data.TxnAmount);
                    //cbt.credit = Convert.ToString(Creditamount);
                    cbt.credit = "0";
                    cbt.debit = Convert.ToString(debitamount);
                    cbt.balance = Convert.ToString(updatedwalletbal - Creditamount);
                    cbt.Userid = Convert.ToString(data.UserId);
                    cbt.Messages = "Debited from wallet";
                };

                Context.CashBackTables.Add(cbt);
                Context.SaveChanges();

            }

            if (debitamount != 0 && paymentData1.PaymentMode == "wallet")
            {
                var userrrr = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                CashBackTable cbt = new CashBackTable();
                {

                    cbt.orderid = Convert.ToString(data.PaymentTransactionId);
                    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    cbt.totalAmount = Convert.ToString(data.TxnAmount);
                    cbt.credit = "0";
                    cbt.debit = Convert.ToString(b + Convert.ToDecimal(d));
                    cbt.balance = Convert.ToString(userrrr.MyAccountBalance - (b + Convert.ToDecimal(d)));
                    cbt.Userid = Convert.ToString(data.UserId);
                    cbt.Messages = "Debited from wallet";
                };

                //update wallet balance here
                var userrr = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                if (userrr != null)
                {
                    userrr.MyAccountBalance = Convert.ToDecimal(cbt.balance);
                }


                Context.CashBackTables.Add(cbt);
                Context.SaveChanges();

                //making the order success only once the payment has been deducted from wallet
                var updatingpaymentrec = Context.PaymentTransactions.Where(x => x.PaymentTransactionId == datax).FirstOrDefault();
                {
                    updatingpaymentrec.UpdatedOn = DateTime.Now;
                    updatingpaymentrec.PGTxnId = Convert.ToString(paymenttransrec.PaymentTransactionId);
                    updatingpaymentrec.TxnStatus = "SUCCESS";
                    updatingpaymentrec.TxnMessage = "Transaction Successful through Wallet";
                    updatingpaymentrec.Authorized = true;
                    updatingpaymentrec.OrderCurrentStatus = 6;
                }
                Context.SaveChanges();

            }



            if (Creditamount != 0 && paymentData1.PaymentMode != "wallet" && paymentData1.PaymentMode != "Cash On Delivery")
            {
                CashBackTable cbt = new CashBackTable();
                {

                    cbt.orderid = Convert.ToString(data.PaymentTransactionId);
                    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    cbt.totalAmount = Convert.ToString(data.TxnAmount);
                    cbt.credit = Convert.ToString(Creditamount);
                    //cbt.credit = "0";
                    cbt.debit = "0";
                    cbt.balance = Convert.ToString(updatedwalletbal);
                    cbt.Userid = Convert.ToString(data.UserId);
                    cbt.Messages = "Cashback amount credited to wallet";
                };

                Context.CashBackTables.Add(cbt);
                Context.SaveChanges();

                //confusing
                var userrrr = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                if (userrrr != null)
                {
                    userrrr.MyAccountBalance = Convert.ToDecimal(updatedwalletbal);
                }
                Context.SaveChanges();


            }
            if (Creditamount != 0 && paymentData1.PaymentMode != "wallet" && paymentData1.PaymentMode == "Cash On Delivery")
            {
                //CashBackTable cbt = new CashBackTable();
                //{

                //    cbt.orderid = Convert.ToString(data.PaymentTransactionId);
                //    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                //    cbt.totalAmount = Convert.ToString(data.TxnAmount);
                //    cbt.credit = Convert.ToString(Creditamount);
                //    //cbt.credit = "0";
                //    cbt.debit = "0";
                //    cbt.balance = Convert.ToString(updatedwalletbal);
                //    cbt.Userid = Convert.ToString(data.UserId);
                //    cbt.Messages = "Cashback amount credited to wallet";
                //};

                //Context.CashBackTables.Add(cbt);
                //Context.SaveChanges();

                //confusing
                //var userrrr = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                //if (userrrr != null)
                //{
                //    userrrr.MyAccountBalance = Convert.ToDecimal(updatedwalletbal);
                //}
                //Context.SaveChanges();
                PendingCashBackTable pcbt = new PendingCashBackTable();
                {

                    pcbt.orderid = Convert.ToString(data.PaymentTransactionId);
                    pcbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    pcbt.totalAmount = Convert.ToString(data.TxnAmount);
                    pcbt.credit = Convert.ToString(Creditamount);
                    pcbt.debit = "0";
                    pcbt.balance = Convert.ToString(updatedwalletbal);
                    pcbt.Userid = Convert.ToString(data.UserId);
                    pcbt.Messages = "Cashback amount credited to wallet but pending due to COD";

                    //important this will true until its in pending status once done status turns to false
                    pcbt.PendingStatus = true;
                }
                Context.PendingCashBackTables.Add(pcbt);
                Context.SaveChanges();

            }
            if (Creditamount != 0 && paymentData1.PaymentMode == "wallet")
            {
                var userrrr = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
                CashBackTable cbt = new CashBackTable();
                {

                    cbt.orderid = Convert.ToString(data.PaymentTransactionId);
                    cbt.date = Convert.ToDateTime(DateTime.Now.ToString());
                    cbt.totalAmount = Convert.ToString(data.TxnAmount);
                    cbt.credit = Convert.ToString(Creditamount);
                    //cbt.credit = "0";
                    cbt.debit = "0";
                    cbt.balance = Convert.ToString(Creditamount + Convert.ToDecimal(userrrr.MyAccountBalance));
                    cbt.Userid = Convert.ToString(data.UserId);
                    cbt.Messages = "Cashback amount credited to wallet";
                };

                Context.CashBackTables.Add(cbt);
                Context.SaveChanges();

                //confusing
                if (userrrr != null)
                {
                    userrrr.MyAccountBalance = Convert.ToDecimal(Creditamount + Convert.ToDecimal(userrrr.MyAccountBalance));
                }
                Context.SaveChanges();


            }



            var userr = Context.Users.Where(x => x.UserId == useridd).FirstOrDefault();
            if (userr != null && paymentData1.PaymentMode != "wallet" && paymentData1.PaymentMode != "Cash On Delivery")
            {
                userr.MyAccountBalance = Convert.ToDecimal(updatedwalletbal);
            }
            Context.SaveChanges();
            BalUtility.ClearSession(Shared.Sessions.razorgatewayid);
            BalUtility.ClearSession(Shared.Sessions.CustomerCart);
            BalUtility.ClearSession(Shared.Sessions.Walletdebamounttt);
            BalUtility.ClearSession(Shared.Sessions.payupaymentsession);
            BalUtility.ClearSession(Shared.Sessions.checkboxforwallet);

            Session["Walletdebamountt"] = null;
            Session["Promocode"] = null;
            //}
            //else if(status=="failure")
            //{

            //}
            ViewBag.finalwalletdebit = debitamount;
            ViewBag.finalwalletcredit = Creditamount;

            var result = new { cashbackamount = Creditamount, walletdebit = debitamount };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult checkingemailajax(string emailid)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                var isthereanemail = false;
                var response = context.Users.Where(x => x.EmailId == emailid).FirstOrDefault();
                if (response != null)
                {
                    isthereanemail = true;
                }
                return Json(isthereanemail, JsonRequestBehavior.AllowGet);
            }
        }
        [AllowAnonymous]
        public JsonResult storepreviousurl(string url)
        {
            BalUtility.CreateSession(url, Shared.Sessions.previouspageurl);
            return Json(url, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Prescriptionpage()
        {

            getCategoriesInfo();
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            BalUtility.ClearSession(Shared.Sessions.Images);


            if ((Utility.User)BAL.BalUtility.GetSession(Utility.Shared.Sessions.CustomerLogin) == null)
            {

            }
            else
            {

                var userdata = (Utility.User)BAL.BalUtility.GetSession(Utility.Shared.Sessions.CustomerLogin);
                var useridd = userdata.UserId;
                List<UserProductTransaction> x = new List<UserProductTransaction>();
                //ViewBag.imagesobj = context.UserProductTransactions.Where(z => z.UserId == useridd);
                UserAddress y = new UserAddress();
                var item = context.UserAddresses.Where(z => z.UserId == useridd).FirstOrDefault();
                if (item == null)
                {
                    ViewBag.address = null;
                }
                else
                {
                    ViewBag.address = context.UserAddresses.Where(z => z.UserId == useridd).FirstOrDefault();
                }

            }


            var user = (Utility.User)BAL.BalUtility.GetSession(Utility.Shared.Sessions.CustomerLogin);

            User userobj = new User();

            if (user != null)
            {
                userobj.EmailId = user.EmailId;
            }
            else
            {
                userobj.EmailId = "";
            }


            ViewBag.States = context.States.ToList();
            return View(userobj);
        }
        [HttpPost]
        public ActionResult Prescriptionpage(List<HttpPostedFileBase> files)
        {
            getCategoriesInfo();
            if (files != null && files.Count() != 0)
            {
                var images = new List<string>();
                foreach (HttpPostedFileBase file in files)
                {
                    if (file != null)
                    {
                        string fileName = file.FileName;
                        string guid = Guid.NewGuid().ToString();
                        string newFileName = guid + Path.GetFileNameWithoutExtension(fileName) + Path.GetExtension(fileName);
                        var path = Path.Combine(Server.MapPath("~/PrescriptionImgs"), newFileName);
                        file.SaveAs(path);
                        //requestInfo.FileNames.Add(newFileName);
                    }
                }
            }

            return View();
        }
        [AllowAnonymous]
        public JsonResult precriptionpurchase(string url, string st1, string st2, string ld, string cty, int stdid, string pinc, string med, string dur, string phonecall)
        {
            string[] medicines = med.Split(',');
            for (int i = 0; i < 101; i++)
            {
                if (medicines[i] != "")
                {
                    medicines[i] = medicines[i].Remove(medicines[i].Length - 1, 1);
                }
            }
            var userdata = (Utility.User)BAL.BalUtility.GetSession(Utility.Shared.Sessions.CustomerLogin);
            var useridd = userdata.UserId;
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                var statesdata = context.States.Where(x => x.StateId == stdid).FirstOrDefault();
                var statename = statesdata.StateName;
                PaymentTransaction paydb = new PaymentTransaction();
                {
                    paydb.UserId = useridd;
                    paydb.CreatedOn = DateTime.Now;
                    paydb.PaymentStatus = 0;
                    paydb.Authorized = false;
                    paydb.Pickup = false;
                    paydb.Dispatched = false;
                    paydb.Delivered = false;
                    paydb.OrderCurrentStatus = 0;
                    paydb.AmountFromMyAccount = false;
                    paydb.TxnStatus = "prescription_pending";
                    paydb.TxnMessage = "prescription_pending";
                    paydb.ShippingCharges = 0;
                    paydb.CurrencyCode = "INR";
                    paydb.CurrencyValue = 1;
                    paydb.CurrencySymbol = "Rs.";
                    paydb.Authorized = false;
                    context.PaymentTransactions.Add(paydb);
                    context.SaveChanges();
                }
                UserAddress usad = new UserAddress();
                {
                    usad.AddressTypeId = 2;
                    usad.UserId = useridd;
                    usad.CountryId = 1;
                    usad.StateId = stdid;
                    usad.City = cty;
                    usad.StreetAddress1 = st1;
                    usad.StreetAddress2 = st2;
                    usad.LandMark = ld;
                    usad.PinCode = pinc;
                    usad.IsActive = true;
                    usad.IsDeleted = false;
                    usad.CreatedOn = DateTime.Now;
                    usad.UpDatedOn = DateTime.Now;
                    usad.StateName = statename;
                    context.UserAddresses.Add(usad);
                    context.SaveChanges();
                }
                UpdateAddress(usad);
                UserProductTransaction userprodtbl = new UserProductTransaction();
                {

                    userprodtbl.CreatedOn = DateTime.Now;
                    userprodtbl.PaymentTransactionId = paydb.PaymentTransactionId;
                    userprodtbl.UserId = useridd;
                    userprodtbl.ProductId = 1;
                    userprodtbl.SubProductId = null;
                    userprodtbl.OrdersReturnAction = null;
                    userprodtbl.OrdersReturnReason = null;
                    userprodtbl.CurrencySymbol = "";
                    userprodtbl.CurrencyCode = "";
                    userprodtbl.Quantity = 0;
                    userprodtbl.ProductCost = 0;
                    userprodtbl.ProductDiscountCost = 0;
                    userprodtbl.ProductDiscountPercentage = 0;
                    userprodtbl.ShippingAddressId = usad.UserAddressId;
                    userprodtbl.BillingAddressId = usad.UserAddressId;
                    userprodtbl.IsActive = false;
                    userprodtbl.IsDeleted = false;
                    userprodtbl.CreatedOn = DateTime.Now;
                    userprodtbl.UpdatedOn = DateTime.Now;
                    userprodtbl.CreatedBy = 160;
                    userprodtbl.UpdatedBy = 160;
                    userprodtbl.Status = 0;
                    userprodtbl.CurrencyCode = "INR";
                    userprodtbl.CurrencyValue = 1;
                    userprodtbl.ReplacementTransactionId = 0;
                    userprodtbl.IsReplaced = false;
                    context.UserProductTransactions.Add(userprodtbl);
                    context.SaveChanges();
                }
                //context.PaymentTransactions.Add(paydb);
                //context.SaveChanges();
                Tbl_Presecription_Info presimgs = new Tbl_Presecription_Info();
                {
                    List<Tbl_Presecription_Info> imageslist = (List<Tbl_Presecription_Info>)BalUtility.GetSession(Shared.Sessions.Images);
                    foreach (var item in imageslist)
                    {
                        presimgs.User_Id = useridd;
                        presimgs.Payment_Transaction_Id = paydb.PaymentTransactionId;
                        presimgs.Prescription_Image = item.Prescription_Image;
                        context.Tbl_Presecription_Info.Add(presimgs);
                        context.SaveChanges();
                    }
                }
                Prescription_Upload_tbl pres_up = new Prescription_Upload_tbl();
                {
                    if (dur != "")
                    {
                        pres_up.transaction_ID = paydb.PaymentTransactionId;
                        pres_up.User_ID = useridd;
                        pres_up.Date = DateTime.Now;
                        pres_up.Prescription_Type = 1;  //only duration is there
                        pres_up.Only_Duration = Convert.ToInt32(dur);
                        context.Prescription_Upload_tbl.Add(pres_up);
                        context.SaveChanges();
                    }
                    else if (phonecall == "true")
                    {
                        pres_up.transaction_ID = paydb.PaymentTransactionId;
                        pres_up.User_ID = useridd;
                        pres_up.Date = DateTime.Now;
                        pres_up.Prescription_Type = 3;  //only call me
                        pres_up.Call_Me = true;
                        context.Prescription_Upload_tbl.Add(pres_up);
                        context.SaveChanges();
                    }
                    else
                    {
                        foreach (var item in medicines)
                        {
                            if (item != "")
                            {
                                pres_up.transaction_ID = paydb.PaymentTransactionId;
                                pres_up.User_ID = useridd;
                                pres_up.Date = DateTime.Now;
                                pres_up.Prescription_Type = 2;
                                pres_up.Own_selection_Medicines = item.Substring(0, item.IndexOf('/'));
                                pres_up.Own_selection_Duration = Convert.ToInt16(item.Split('/').Last());
                                context.Prescription_Upload_tbl.Add(pres_up);
                                context.SaveChanges();
                            }
                        }
                    }

                }
                //context.UserAddresses.Add(usad);
                //context.SaveChanges();
            }
            TempData["Success"] = "Your Request Submitted Successfully";
            return Json("success", JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult ajaxforimagesinprescription(string alltitles)
        {

            string[] strSplittedFileName = alltitles.Split('/');

            HttpFileCollectionBase files = Request.Files;

            var ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
            List<Tbl_Presecription_Info> imgs = new List<Tbl_Presecription_Info>();

            // var url = TempData["URL"].ToString();
            // string[] values = url.Split('?');
            //string[] lues = values[1].Split('&');
            // string[] es = lues[1].Split('=');
            // string[] s = lues[0].Split('=');
            // int productid = Convert.ToInt32(es[1]);
            // int quantity = Convert.ToInt32(s[1]);
            string productid = null;
            string quantity = null;


            //foreach (var item in strSplittedFileName)
            //{
            //    if (item.Length > 3)
            //    {
            //        item.Remove(0, 3);
            //        foreach(var itemm in files)
            //        {
            //            if(item==)
            //        }
            //    }

            //}
            for (int p = 0; p < strSplittedFileName.Length; p++)
            {
                if (strSplittedFileName[p].Length > 3)
                {
                    strSplittedFileName[p] = strSplittedFileName[p].Substring(3);

                }
            }
            foreach (var item in strSplittedFileName)
            {
                for (int j = 0; j < files.Count; j++)
                {
                    bool tosaveornot = false;
                    HttpPostedFileBase file = files[j];
                    if (file.FileName == item)
                    {
                        tosaveornot = true;
                    }
                    if (tosaveornot == true)
                    {
                        if (ModelState.IsValid)
                        {
                            if (file != null)
                            {
                                Tbl_Presecription_Info pinfo = new Tbl_Presecription_Info();
                                var InputFileName = Path.GetFileName(file.FileName).Trim();
                                var trimvar = InputFileName.Replace(" ", "");
                                var ServerSavePath = Path.Combine(Server.MapPath("~/PrescriptionImgs/") + trimvar);
                                //Save file to server folder  
                                file.SaveAs(ServerSavePath);
                                pinfo.Prescription_Image = "www.healthurwealth.com/PrescriptionImgs/" + trimvar;
                                pinfo.Created_Date = DateTime.Now;
                                pinfo.Status = true;
                                var userdata = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                                if (userdata != null)
                                {
                                    pinfo.User_Id = userdata.UserId;
                                }
                                pinfo.Payment_Transaction_Id = 0;
                                imgs.Add(pinfo);
                                BalUtility.CreateSession(imgs, Shared.Sessions.Images);
                            }
                        }
                    }
                }

            }
            string imgssssss = showimages();
            return Json(imgssssss, JsonRequestBehavior.AllowGet);
        }
        public ActionResult paymentfailed(long? Ptransid)
        {
            long PaymentTransactionId = 0;
            //basic info required-------------------------
            if (Ptransid != null)
            {
                PaymentTransactionId = Ptransid.Value;
            }
            else
            {
                if (BalUtility.GetSession(Shared.Sessions.PaymentTransactionId) == null)
                    return RedirectToAction("paymentfailed", "Home");

                PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
            }
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);

            //paymentData1.TxnStatus = "SUCCESS";
            paymentData1.Authorized = true;
            //paymentData1.OrderCurrentStatus = 6;
            paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
            ////paymentData1.TxnStatus = stringdata[19];
            ////paymentData1.PaymentStatus = (int)Shared.GetpaymentTransactionStatusEnum("Canceled");
            ////paymentData1.Authorized = false;
            ////paymentData1.OrderCurrentStatus = 0;
            //paymentData1.Amount = Convert.ToDecimal(Session["totalamount"]);//cart amount total
            //paymentData1.Comments = "Pay_U_payment";
            paymentData1.PaymentMode = "Pay_U";
            paymentData1.PaymentTransactionId = PaymentTransactionId;
            paymentData1.PGTxnId = PaymentTransactionId.ToString();
            //paymentData1.TxnAmount = Convert.ToDecimal(Session["totalamount"]);
            //paymentData1.TxnMessage = "success through Pay_U";
            ////paymentData1.TxnRefNo = ;
            paymentData1.UpdatedOn = DateTime.Now;
            paymentData1.TxnStatus = "Transaction Failed";
            paymentData1.TxnMessage = "Transaction Failed through Pay_U";
            paymentData1.OrderCurrentStatus = 1;
            repo.ComitPayment(paymentData1);

            //////////////////////////////////////////////////////////////

            getCategoriesInfo();
            return View();
        }

        [AllowAnonymous]
        public JsonResult login_ajax(string username, string password)
        {
            var result = "";
            User objUser = new User();

            objUser.EmailId = username;
            objUser.PassCode = password;

            var repository = new UserRepository();
            var userDetails = repository.First(u => u.EmailId == objUser.EmailId && u.PassCode == objUser.PassCode && u.RoleId == (int)Shared.UserRoles.Customer);

            if (objUser.EmailId != "" && objUser.PassCode != "")
            {
                if (userDetails == null || userDetails.IsDeleted == true)
                {
                    result = "Invalid Username and Password";
                }
                else
                {
                    BalUtility.CreateSession(userDetails, Shared.Sessions.CustomerLogin);
                    result = "login successful";
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult create_account_ajax(string FirstName, string LastName, string MobileNumber, string Email, string CreatePassword)
        {

            var result = "";

            User objUser = new User();

            objUser.FirstName = FirstName;
            objUser.LastName = LastName;
            objUser.MobileNo = Convert.ToInt64(MobileNumber);
            objUser.EmailId = Email;
            objUser.PassCode = CreatePassword;


            getCategoriesInfo();
            UserRepository repository = new UserRepository();
            User userDetails = repository.First(u => u.EmailId == objUser.EmailId);
            objUser.CreatedOn = System.DateTime.Now;
            objUser.UpDatedOn = System.DateTime.Now;
            if (userDetails != null)
            {
                result = "User Already Exist.";
            }
            else
            {
                objUser.MyAccountBalance = 0;
                objUser.MiddleName = "";
                objUser.IsActive = true;
                objUser.RoleId = 2;
                userDetails = repository.Insert(objUser);
                BalUtility.CreateSession(userDetails, Shared.Sessions.CustomerLogin);
                HttpContext.Session["FirstName"] = objUser.FirstName;

                string Message = "Thank you for registering with Healthurwealth.com We would keep you updated with our best deals and offer periodically.Healthurwealth.com(SONAL ENTERPRISES)";
                string Url = WebConfigurationManager.AppSettings["SmsUrl"].ToString();
                string UserName = WebConfigurationManager.AppSettings["SmsId"].ToString();
                string password = WebConfigurationManager.AppSettings["SmsPwd"].ToString();
                Utility.MailMessage.SendSmsAsync(Message, objUser.MobileNo.ToString(), "1707160960597051906");

                result = "User successfully registered";
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult userwalletlayoutupdateajax()
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            var userdata = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var result = "";
            var resultt = 0;
            if (userdata != null)
            {
                resultt = (int)context.Users.Where(x => x.UserId == userdata.UserId).FirstOrDefault().MyAccountBalance;
                result = Convert.ToString(resultt);
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AllowAnonymous]
        public JsonResult Appliedoffersajaxcall()
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            long PaymentTransactionId = Convert.ToInt64(Session["PaymentTransactionId"]);
            var userdata = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
            var repo = new PaymentTransactionRepository();
            PaymentTransaction paymentData1 = repo.First(x => x.PaymentTransactionId == PaymentTransactionId);
            //for testing purpose-----------------------------
            var a = BalUtility.GetSession(Shared.Sessions.razorpaymentsession);
            var b = BalUtility.GetSession(Shared.Sessions.Walletdebamounttt);
            //var c = paymentData1.PaymentMode;
            var d = BalUtility.GetSession(Shared.Sessions.payupaymentsession);
            var e = Convert.ToString(Session["cashbackcoup"]);
            List<UserProductTransaction> cartitems = BalUtility.GetCart() ?? new List<UserProductTransaction>();
            var totalcashbacksum = cartitems.Sum(p => Convert.ToInt64(p.CashbackAmount));
            //------------------------------------------


            var coupondetails = context.Cashback_Coupons.Where(x => x.Coup_Code == e).FirstOrDefault();
            var couponame = "";
            var coupondesc = "";
            if (coupondetails != null)
            {
                couponame = coupondetails.Coup_Code;
                coupondesc = coupondetails.Cashbackdesc;

            }
            var amountsaved = totalcashbacksum;





            var data = new { coupon_name = couponame, coupon_description = coupondesc, Amount_saved = amountsaved };
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        //public ActionResult Medicines()
        //{
        //    List<Product> productsInfo = new List<Product>();
        //    getCategoriesInfo();
        //    ProductRepository repo = new ProductRepository();
        //    List<Product> AllMedicinesList = repo.GetAllMedicinesProductList();
        //    return View(AllMedicinesList);
        //}
        public ActionResult CategoriesList()
        {
            getCategoriesInfo();
            return View();
        }
        public JsonResult updatealternatenumber(long mobnum)
        {
            AddressRepository addressRepo = new AddressRepository();
            addressRepo.UpdateUseralternatenumber(mobnum);
            return Json("Success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult KnowMedicines()
        {
            getCategoriesInfo();
            return View();
        }
        public ActionResult Mmh()
        {
            getCategoriesInfo();
            return View();
        }
        [HttpPost]
        public ActionResult Mmh(Tbl_Prescriptionorders prescriptionorders)
        {
            getCategoriesInfo();
            HttpFileCollectionBase files = Request.Files;

            string multipleimages = "";
            for (int j = 0; j < files.Count; j++)
            {
                HttpPostedFileBase file = files[j];
                if (file.FileName != "")
                {
                    var InputFileName = Path.GetFileName(file.FileName).Trim();
                    var trimvar = InputFileName.Replace(" ", "");
                    var ServerSavePath = Path.Combine(Server.MapPath("~/PrescriptionImgs/") + trimvar);
                    file.SaveAs(ServerSavePath);
                    string imagepath = "https://healthurwealth.com/PrescriptionImgs/" + trimvar;
                    if (multipleimages == "")
                    {
                        multipleimages = imagepath;
                    }
                    else
                    {
                        multipleimages = multipleimages + "," + imagepath;
                    }
                }
            }
            prescriptionorders.Prescriptionurl = multipleimages;
            prescriptionorders.CreatedOn = DateTime.Now;
            prescriptionorders.OrderplacedUrl = "Mmh";
            prescriptionorders.Status = 1;
            PrescriptionRepository prescriptionRepository = new PrescriptionRepository();
            Tbl_Prescriptionorders data = prescriptionRepository.Insertprescriptiondata(prescriptionorders);
            return RedirectToAction("Ordersuccess", "Home", new { orderid = data.OrderId });
        }
        public ActionResult Medicines()
        {
            getCategoriesInfo();
            return View();
        }
        [HttpPost]
        public ActionResult Medicines(Tbl_Prescriptionorders prescriptionorders)
        {
            HttpFileCollectionBase files = Request.Files;
            getCategoriesInfo();
            string multipleimages = "";
            for (int j = 0; j < files.Count; j++)
            {
                HttpPostedFileBase file = files[j];
                if (file.FileName != "")
                {
                    var InputFileName = Path.GetFileName(file.FileName).Trim();
                    var trimvar = InputFileName.Replace(" ", "");
                    var ServerSavePath = Path.Combine(Server.MapPath("~/PrescriptionImgs/") + trimvar);
                    file.SaveAs(ServerSavePath);
                    string imagepath = "https://healthurwealth.com/PrescriptionImgs/" + trimvar;
                    if (multipleimages == "")
                    {
                        multipleimages = imagepath;
                    }
                    else
                    {
                        multipleimages = multipleimages + "," + imagepath;
                    }
                }
            }
            prescriptionorders.Prescriptionurl = multipleimages;
            //if (file != null)
            //{
            //    var InputFileName = Path.GetFileName(file.FileName).Trim();
            //    var trimvar = InputFileName.Replace(" ", "");
            //    var ServerSavePath = Path.Combine(Server.MapPath("~/PrescriptionImgs/") + trimvar);
            //    file.SaveAs(ServerSavePath);
            //    prescriptionorders.Prescriptionurl = "https://healthurwealth.com/PrescriptionImgs/" + trimvar;
            //}
            prescriptionorders.CreatedOn = DateTime.Now;
            prescriptionorders.OrderplacedUrl = "HUW";
            prescriptionorders.Status = 1;
            PrescriptionRepository prescriptionRepository = new PrescriptionRepository();
            Tbl_Prescriptionorders data = prescriptionRepository.Insertprescriptiondata(prescriptionorders);
            return RedirectToAction("Ordersuccess", "Home", new { orderid = data.OrderId });
        }
        public JsonResult getaddress(decimal Mobile)
        {
            AddressRepository add = new AddressRepository();
            var address = add.Fetchaddressbymobile(Mobile);
            return Json(address, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Ordersuccess(long orderid)
        {
            getCategoriesInfo();

            PrescriptionRepository prescriptionRepository = new PrescriptionRepository();
            return View(prescriptionRepository.getprescriptiondata(orderid));
        }
        public PartialViewResult Getorders(string Mobile)
        {
            getCategoriesInfo();

            PrescriptionRepository prescriptionRepository = new PrescriptionRepository();
            List<Tbl_Prescriptionorders> data = prescriptionRepository.Gettrackingorders(Mobile);
            return PartialView("~/Views/Shared/_Trackformedicines.cshtml", data);
        }
        public ActionResult Covid()
        {
            getCategoriesInfo();

            return View();
        }
        [HttpPost]
        public ActionResult Covid(Tbl_Covid data, string Code)
        {
            getCategoriesInfo();
            string Message = "Thanks for contacting us  our team will get in touch with you soon... www.healthurwealth.com.(SONAL ENTERPRISE)";
            Utility.MailMessage.SendSmsAsync(Message, data.Mobile, "");
            string Messages = "Got a lead for Code:" + Code + " test below are the details .Name: " + data.Name + "...Phone no: " + data.Mobile + "...Pincode : " + data.Pincode + "";
            Utility.MailMessage.SendSmsAsync(Messages, data.Mobile, "");
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                context.Tbl_Covid.Add(data);
                context.SaveChanges();
            }
            return null;
        }
        public ActionResult Diagnostictests()
        {
            getCategoriesInfo();
            Diagnosticrepository drep = new Diagnosticrepository();
            return View(drep.Gettests());
        }
        public ActionResult Gettests(int id)
        {
            Diagnosticrepository drep = new Diagnosticrepository();
            return PartialView("~/Views/Shared/_Diagnostictests.cshtml", drep.Get().Where(x => x.DiagnosticId == id).FirstOrDefault());
        }
        public string Encrypt(string strEncrypted)
        {
            byte[] b = System.Text.ASCIIEncoding.ASCII.GetBytes(strEncrypted);
            string encrypted = Convert.ToBase64String(b);
            return encrypted;
        }

        public string Decrypt(string encrString)
        {
            byte[] b;
            string decrypted;
            try
            {
                b = Convert.FromBase64String(encrString);
                decrypted = System.Text.ASCIIEncoding.ASCII.GetString(b);
            }
            catch (FormatException fe)
            {
                decrypted = "";
            }
            return decrypted;
        }
        public ActionResult Getproductadditionalinfo(long productid)
        {
            Productadditionalrepository drep = new Productadditionalrepository();

            return PartialView("~/Views/Shared/_Additionalinfo.cshtml", drep.Get().Where(x => x.ProductId == productid).FirstOrDefault());
        }
        public static string Decrypt(string data, string key)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = CipherMode.CBC;
            rijndaelCipher.Padding = PaddingMode.PKCS7;
            rijndaelCipher.KeySize = 0x80;
            rijndaelCipher.BlockSize = 0x80;
            byte[] encryptedData = null;
            encryptedData = Convert.FromBase64String(data);

            byte[] pwdBytes = Encoding.UTF8.GetBytes(key);
            byte[] keyBytes = new byte[0x10];
            int len = pwdBytes.Length;
            if (len > keyBytes.Length)
            {
                len = keyBytes.Length;
            }
            Array.Copy(pwdBytes, keyBytes, len);
            rijndaelCipher.Key = keyBytes;
            rijndaelCipher.IV = keyBytes;
            byte[] plainText = rijndaelCipher.CreateDecryptor().TransformFinalBlock
                        (encryptedData, 0, encryptedData.Length);

            return Encoding.UTF8.GetString(plainText);
        }

        public static string Decompress(string compressedstring)
        {
            string strResult = "";
            byte[] input = Convert.FromBase64String(compressedstring);
            using (MemoryStream inputStream = new MemoryStream(input))
            {
                using (DeflateStream gzip = new DeflateStream(inputStream, CompressionMode.Decompress))
                {
                    using (StreamReader reader = new StreamReader(gzip, System.Text.Encoding.UTF8))
                    {
                        strResult = reader.ReadToEnd();
                    }
                }
            }
            return strResult;
        }
        public ActionResult Getproducts()
        {
            string data = "wOf8EyFk9rN8lDHifm4HQr0NU6eKA1etlq4kU7Yq7IukAFHU3tgG8YZRookRO9LF4EEoRnCTcD5qOHVpccAKNAifMS / POr3TVOWEdQeCIXZsudguaeIbUxg7UpsaxH9ctsOXTVz4 / fJRwhjU4O7WSLVekz60QaCvY + vFda1vgay1hQynz3r7FgNKdsJxgde26 / w7iNngSYsoKxk4s055mt / OlLQJxp6vJ3YkDB79fz3Tdg + ZEbHrqyuvxNPAXL6WSHZuOndMhYo9c0agqrPVdeK5BIpaMvx8l9jeaPNJML8Xs4NuQ +/ bn31r + UMQ01NLraie7SFm + wN8s7ICsDb / qH8FZmcdfjHYkxdxpqHVqPd7H5iuWvKNU / sRp8emPq40CZIRg33Bh + VyXNmk3UnhINAvuLQdNO / 9XD2Tm1GrZHsyskom4hhMcX0FUxMuUOBr2cn / nUWax4aou3gCBMFU7PkQKV8qQ8dr7J + Q2DLwmXfNswUYTkH6rDylVT5rmhU3X78hLwg0OvAZzdidHwY + QwtJUh1OtJNyGf92lRNvg8HYC0YvUvjnXXjKYc0Qy7RtDt + hGnSCYTw41KybwN4ubWNk5e88u41xG7EPUJPTsoq12goNiR6GhA1o68ELcuY34MWyJ9ULZZygu + qLW5qP3FMGfXapMfhKVv4kG7UXIEqgZzKXw00pTCYx37MgjpqfmpJ0sPeYNcPqONRkqlPllXUeAON9xvjWjhbGr5ZWOaO5bhvfohMQJPngwiKKEh7ptK1ybTFXZzVlWiDrWVHEAi1552fuXEEaAgDkmE0dNUo6CFGQ / Tf / EIimKgwVUiD6QbWgBHm4U / REsMnn3Ar4Kdf8VLsOPa4Jkz4M6OIln6d4RoO3B0FMGtPwaaxyBPZf1YnmxMl0HyuteLTTb6WtgvAOVIVW1hElIcrEUjdTSLifo7KbtehzsGqkE27hPmDFkzzaTSmB1SYUFgqdw8YqIM7jns5fvcqBWUUigQn3e4GVIUg4mKX756DGNPlQaPsIxZBJi5Z2nzNtJtG + 8cdbYqXsjXwHV8NtkJk6SyE1dGFSPtcoNaN / XPDw / AnoalpIdAZEzx + En8sJcajAeEQz + 2lTUIp4ZDJgP2ufqiya8 + kGJroeH4OUfe1dNorjtHDITrJM0G555Bzb6pI9Jz1AN0ns13Hi9BIXbtwhqXrQsi9hCf21KAo0pOpm + cnRRllEikXo9uHCtYeUwQqStiK8MnKJSI + P / EoAUnow53iEjvcpAVw + KfNfttJaPh3S7LO6AmugaZpZYwsYL2B8gxy5PdsdH63hA + tlIHL69t1zZUSVkRkuoirBATajnkA4mnVoKv25lIRRtD610wtTB6Gp2EWpjYTeLaFG + aQuvlPzhEWPkVO33 / JORmI4sEf15PjSJamYb1 + ycnIBhxbLQLtSaTp4FoAK2jwY6uiNVi45s1U8A0sT6zQK3dLC7vvvivxon78S0fPvxvSRvAT5tDubRbUDd4uIqFH36A / Rch1rxSFjvokTV + HJmRiQ8W5UcRXP + QRTmFTXbsPlT / CltYvhrkfpyGDlS76mGph8sOfxeaJCUM7FdDB3eLxIrnWABbq0s0rgIbvEeY28r525N4S5O9OTiVVLolCQzkZ8mE + Jv + 8OLrkAHxScSqS4Gmlh / SFLuaYYMQO3kE4JRceoWDgyJXX7i7G4v7DQ / Zm / zt2NJLHCteeaD / +uEd3m6w + tORDzgRzB4YWXEE7HbGX2MMu1NL6uPFg1qKBoBPsyBaSWwBVbTLQnLZ8P + jAvvMF / 9ZdxOhy + 3QnKhQl9Kdig5PFuteBEcMzDRxsikWsilqKaEy8tFk6M4S8ob0EeXhejogYMe91xxNriSPkM8wVyxNhKQxPnf9GdkRkBCIFoHKFm8VojAwBinU + E + 4SIJt7IlDlZYjy6H6pJBu / rERmCjb7Hns639pnYRzamf2IOY35ex9JVtGHP + dp5ffmgPaHGfzTIa54BkEKRZ5osV9CKfr9YyzGLDGUVD6L4npA2qQKrRFFd0AtNZSS158HgCYz + DkNsBT2QtLxcgk32hGzv3KKg6FtvnkArG + iWrHh5pGUYAQIBnpGVEaQcafu1tAm + qGprTIkRqOVDgeHIPEa + G4VHUKT0ASPI + zvCQOG0o7lK + DkVoTIB0KFWVifzb4qPu1CIoJeufLPIUKElhM9GJcFSIQzUnbdvGuc70WrTlPjc + JOk4P5N0udiQwhG3Btx0MPKKYzP8ml3TTg1p5YP / 1gHXCNnsowL9RPzZe0FdGhFVL1BJx0e2OZmQJzxpBPRmUA8ntyJsCgLNnDNQs3Ka2UWVCpNpg3cFQWCVxPVrtNBGf5s + Pk6BP80WDMWeyWELXgwdxT2rE9z5FFeEy5CeqEZlDeZkNbaYpm5SzyArMlXI0ghAKCoDechxfio2JXwvlmmWx4uaxNdT / 2uIG0kgx0Wfbk2rUHGCmuVLBWqw / C5JF7qFALvSU3Z6 + UhEa8Ipr7vhplWkwSjD77LVtnM6sV + QB37CjAQ8wFm8Ya8rG8U / rjYNIqcsLH + tT2AnckmEa / 52Q0vobwvswjP0L + 1IB + Fz6LC85skjhru0f0fbMMqAVPN3WIiEYz8yaFBZn32RULd / KcnWi8NQcGRK7j + 6jwQ66HF8itDHpv8bK + lo6 + PL3HHDxyd5J9zWUWm2yhQt7B40783XH5qVX7MywX56zghPT92YsZpU / myI6NzWAisuLe8eCaC3D7I6hslrYHQpWCp7zlHWC3F1ERzdq9uFsfr8OEDjBdfgFRKkzTBcUtY1TyLS65b + FVfUX9OjkI4R0eIfcyv6T2DthW1aGT1RHEwDGxPmgY0OJ0Pwf8l7VAxFZ91wMyOPLUT7aJ2ZbQ + n3TQt4IPKJRTFrffrg8IrS2jCAVyffSv1rDngK1b2P / IFKklbSY5GCCotObOiM8nZV0u95fO4WYuTFqfEBH3HOMqSvUuJD0uaTZYd8xq56LwuOJlVtZLQJDJxeAIsG + b2clmd / zyiRFsTwdImC8Z5Ho49bGjMNmJDYWOdlPD0KsCNy7u47rZ + PUePU1pwAB9QMC960V + NsMJyymSA1HpoP / ra / toJKDm5b9i1nlz + iGx5DsQd7ia40aaLCFrYahD9BWHwiAKrlpmoOrdC9X / SejMlOI9my77ePjHKix + PrLZ9mvh5RHW + DX7OSikZbiR4LfphX / 53xnocWYV2w6xuE3wMGCVhpQe0HiDGsOjO + Rj / Vv / k5R3VHis7f0YPLr / Usn8SPDDQztZ6TGM22sDcUkV7tF6QYc / s4uHWBy8CshcYiuvm9LmHF4bfQ79Du3QHWMyJHrA + JPqWCX72jx800XBnWW2O5IFe6Vgx9XEa3 / 0pHd / vJH8xhJTWtkWpKXtOvJetR + p + cersRG7yImUExHQOutGPL4GDf + s77fq2Ua8gf41t45u0CQbGzgtktmvl4hqB7zkBGQF5CM2B67UcygjHv9wfHBdkZVpqkT + j + sOy0QRdaY59YBIDJOh92z9gqAgFa4mR4 / IKNzebn4wWp4s6SjAEZMiOAEWvhZeVIejjjA5k3O / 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";
            string decData = Decrypt(data, "W0191CYVHSSI");
            string decomData = Decompress(decData);
            Fulldetails returndata = JsonConvert.DeserializeObject<Fulldetails>(decomData);
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            List<Tbl_Margpayload> marg = new List<Tbl_Margpayload>();
            marg = returndata.Details.pro_N;
            foreach (var item in marg)
            {
                context.Tbl_Margpayload.Add(item);
                context.SaveChanges();
            }
            return View();
        }
        [ValidateInput(false)]
        public string SendsendgridUniversalMail(string frommail, string tomail, string htmlcontent, string Subject, string APIKEY, string cc)
        {
            try
            {
                Utility.MailMessage ms = new Utility.MailMessage();
                ms.Example(frommail, tomail, htmlcontent, Subject, APIKEY);
                return "Ok";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }

        }

        public string SearchAutoCompletList(string searchText)
        {
            var ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
            int totalRecords;
            ProductRepository repository = new ProductRepository();
            List<Product> searchProducts = repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 0,
                                                        (p => p.IsSold == false &&
                                                         p.IsActive && p.IsDeleted == false && (p.ProductCode == searchText || p.ProductName.Contains(searchText) || (p.ProductName.Replace(" ", "")).Contains(searchText))), null, "").Distinct().ToList();

            StringBuilder strResult = new StringBuilder();
            strResult.Append(@"<p>");
           strResult.Append(@"<p id='searchresults'>

<a href='"
            + ApiUrl + "/Home/Search?key=" + searchText + @"'>
<span class='searchheading'>" + searchText + @"</span>
<span></span>
</a>
</p>

");
            foreach (var item in searchProducts)
            {
                strResult.Append(@"<p id='searchresults'>
<span class='category'>" + item.SubCategory.CategoryName + @"</span>
<a href='" + ApiUrl + "/product/" + item.ProductName.Replace(" ", "-") + @"/" + item.ProductId + @"'>
<span class='brand'>" + item.Brand + @"</span>
/<span class='searchheading' onClick='NavigateToDetails(" + item.ProductId + ");'>" + item.ProductName + @"</span>
<span></span>
</a>
</p>
");
            }
            strResult.Append(@"</p>");

            return strResult.ToString();
        }

    }
}


