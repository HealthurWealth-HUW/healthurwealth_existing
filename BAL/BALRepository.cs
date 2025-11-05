using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Text;
using DAL;
using Utility;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Reflection;
using System.Net.Http;
using Newtonsoft.Json;
using System.IO;
using System.Web.Configuration;
//using Dapper;

namespace BAL
{

    //public class OfflineSalesRepository : RepositoryBase<OfflineSale>
    //{
    //}
    public class SuperCategoryRepository : RepositoryBase<SuperCategory>
    {
        public IEnumerable<Object> GetSuperCatByGroup()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {

                IEnumerable<Object> data = (from a in Context.SuperCategories
                                            select new
                                            {
                                                Categories = (from c in Context.Categories
                                                              where c.SuperCategoryId == a.SuperCategoryId
                                                              select new
                                                              {
                                                                  CategoryId = c.CategoryId,
                                                                  CategoryName = c.CategoryName,

                                                                  SubCategories = (from sc in Context.SubCategories
                                                                                   where sc.CategoryId == c.CategoryId
                                                                                   select new
                                                                                   {
                                                                                       SubCategoryId = sc.SubCategoryId,
                                                                                       SubCategoryName = sc.SubCategoryName,
                                                                                       Product = (from p in Context.Products
                                                                                                  where sc.SubCategoryId == p.SubCategoryId
                                                                                                  && p.IsActive == true && p.IsDeleted == false && p.Quantity > 0
                                                                                                  select new
                                                                                                  {
                                                                                                      ProductId = p.ProductId,
                                                                                                      ProductName = p.ProductName,
                                                                                                  }),
                                                                                       Count = Context.Products.Where(p => p.SubCategoryId == sc.SubCategoryId && p.IsDeleted == false).Count()
                                                                                   }),

                                                              }),
                                                SuperCategoryId = a.SuperCategoryId,
                                                SuperCategoryName = a.SuperCategoryName,
                                            }).ToList();
                return data;
            }
        }

        public IEnumerable<Object> GetSubCatByCatByGroup(int id)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> data = (from a in Context.Categories
                                            where a.SuperCategoryId == id
                                            select new
                                            {
                                                SubCategories = (from sc in Context.SubCategories
                                                                 where sc.CategoryId == a.CategoryId
                                                                 select new
                                                                 {
                                                                     SubCategoryId = sc.SubCategoryId,
                                                                     SubCategoryName = sc.SubCategoryName,
                                                                     Count = (from p in Context.Products where p.IsSold == false && p.Quantity > 0 && p.SubCategoryId == sc.SubCategoryId select p.SubCategoryId).Count(),
                                                                 }),
                                                CategoryId = a.CategoryId,
                                                CategoryName = a.CategoryName,
                                            }).ToList();
                return data;
            }
        }

    }

    public class NeedHelpRepository : RepositoryBase<Tbl_Need_Help>
    {
        public int NeedHelp(string personName, string personNumber, string personEmail)
        {
            db_Zon_HuwEntities Context = new db_Zon_HuwEntities();
            int i = 0;
            Tbl_Need_Help needHelp = new Tbl_Need_Help()
            {
                Help_Date = DateTime.Now,
                Person_Contact = personNumber,
                Person_Email_Id = personEmail,
                Person_Name = personName,
                Status = 1
            };
            Context.Tbl_Need_Help.Add(needHelp);
            return Context.SaveChanges();
        }
    }

    public class OfflineSalesRepository : RepositoryBase<OfflineSale>
    {
    }

    public class NotifyMeRepository : RepositoryBase<NoftifyMe>
    {
        public int NotifyMeProduct(long productId, string name, string number, string email)
        {
            int i = 0;
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            try
            {
                NoftifyMe notify = new NoftifyMe()
                {
                    CreatedOn = DateTime.Now,
                    EmailId = email,
                    IsActive = true,
                    MobileNumber = Convert.ToInt64(number),
                    ProductId = productId,
                    UpDatedOn = DateTime.Now,
                    UserName = name
                };
                context.NoftifyMes.Add(notify);
                i = context.SaveChanges();
            }
            catch (Exception ex)
            {

            }
            return i;
        }
    }

    public class CategoryRepository : RepositoryBase<Category>
    {
        public IEnumerable<Object> GetCatByGroup()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> data = (from a in Context.Categories
                                            select new
                                            {
                                                SubCategories = (from sc in Context.SubCategories
                                                                 where sc.CategoryId == a.CategoryId
                                                                 select new
                                                                 {
                                                                     SubCategoryId = sc.SubCategoryId,
                                                                     SubCategoryName = sc.SubCategoryName,
                                                                     Product = (from p in Context.Products
                                                                                where sc.SubCategoryId == p.SubCategoryId
                                                                                 && p.IsActive == true && p.IsDeleted == false
                                                                                select new
                                                                                {
                                                                                    ProductId = p.ProductId,
                                                                                    ProductName = p.ProductName,
                                                                                }),
                                                                     Count = (from p in Context.Products where p.IsSold == false && p.Quantity > 0 && p.SubCategoryId == sc.SubCategoryId select p.SubCategoryId).Count(),
                                                                 }),
                                                CategoryId = a.CategoryId,
                                                CategoryName = a.CategoryName,
                                            }).ToList();
                return data;
            }
        }

        public IEnumerable<Object> GetProductsByCatGroup()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> data = (from a in Context.Categories
                                            join b in Context.SuperCategories
                                            on a.SuperCategoryId equals b.SuperCategoryId
                                            where (from q in Context.Products
                                                   where q.SubCategory.CategoryId == a.CategoryId
                                                   select q.ProductId).Count() > 0
                                            select new
                                            {
                                                CategoryId = a.CategoryId,
                                                CategoryName = a.CategoryName,
                                                SuperCategoryId = a.SuperCategoryId,
                                                SuperCategoryName = b.SuperCategoryName,
                                                products = (from p in Context.Products
                                                            where p.SubCategory.CategoryId == a.CategoryId
                                                             && p.IsActive == true && p.IsDeleted == false && p.Quantity > 0
                                                            select p
                                                ).Take(8)
                                            }).ToList();
                return data.Take(8);
            }
        }

        public IEnumerable<Object> GetSubCatByCatByGroup(int id)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> data = (from a in Context.Categories
                                            where a.CategoryId == id
                                            select new
                                            {
                                                SubCategories = (from sc in Context.SubCategories
                                                                 where sc.CategoryId == a.CategoryId
                                                                 select new
                                                                 {
                                                                     SubCategoryId = sc.SubCategoryId,
                                                                     SubCategoryName = sc.SubCategoryName,
                                                                     Product = (from p in Context.Products
                                                                                where sc.SubCategoryId == p.SubCategoryId
                                                                                 && p.IsActive == true && p.IsDeleted == false && p.Quantity > 0
                                                                                select new
                                                                                {
                                                                                    ProductId = p.ProductId,
                                                                                    ProductName = p.ProductName,
                                                                                }),
                                                                     Count = Context.Products.Where(p => p.SubCategoryId == sc.SubCategoryId && p.IsDeleted == false).Count()

                                                                     //Count = (from p in Context.Products where p.IsSold && p.IsDeleted == false && p.SubCategoryId == sc.SubCategoryId select p.SubCategoryId).Count(),
                                                                 }),
                                                CategoryId = a.CategoryId,
                                                CategoryName = a.CategoryName,
                                            }).ToList();
                return data;
            }
        }

        public IEnumerable<Object> GetProductsBySuperCatGroup(int SuperCategoryID)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                List<Category> categories = Context.Categories.Where(x => x.SuperCategoryId == SuperCategoryID && x.IsActive == true).ToList();

                IEnumerable<Object> data = (from a in categories
                                            join b in Context.SuperCategories
                                            on a.SuperCategoryId equals b.SuperCategoryId
                                            where (from q in Context.Products
                                                   where q.SubCategory.CategoryId == a.CategoryId
                                                   select q.ProductId).Count() > 0
                                            select new
                                            {
                                                CategoryId = a.CategoryId,
                                                CategoryName = a.CategoryName,
                                                SuperCategoryId = a.SuperCategoryId,
                                                SuperCategoryName = b.SuperCategoryName,
                                                products = (from p in Context.Products
                                                            where p.SubCategory.CategoryId == a.CategoryId
                                                            && p.IsActive == true && p.IsDeleted == false && p.Quantity > 0
                                                            select p
                                                ).Take(4).ToList()
                                            }).ToList();
                return data;
            }
        }
    }
    public class ReviewRepository : RepositoryBase<ProductReview>
    {
    }
    public class SubCategoryRepository : RepositoryBase<SubCategory>
    {

    }
    public class StatesRepository : RepositoryBase<State>
    {
    }
    public class AddressRepository : RepositoryBase<UserAddress>
    {
        //public decimal Getapishippingcharges(int weight, int? pincode,string type)
        //{
        //    if (type == "payu"|| type == "Payment")
        //    {
        //        type = "Pre-paid";
        //    }
        //    if (type == "Cod")
        //    {
        //        type = "COD";
        //    }
        //    HttpClient client = new HttpClient();
        //    client.DefaultRequestHeaders.Add("Authorization", "Token d6ce66f9ff7dd9870364a226cea294052f7bf2f0");
        //    //client.DefaultRequestHeaders.Add("content-type", "application/json");
        //    //client.DefaultRequestHeaders.Add("accept", "application/json");

        //    //client.DefaultRequestHeaders.TryAddWithoutValidation("content-type", "application/json");

        //    //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
        //    HttpResponseMessage response = client.GetAsync("https://track.delhivery.com/api/kinko/v1/invoice/charges/.json?wbn=&pt="+type+"&cl=SONLENTSURFACE-B2C&md=S&ss=Delivered&oc=SONLENTSURFACE-B2C&o_pin=500016&d_pin=" + pincode + "&cgm=" + weight + "&cod=0").Result;
        //    if ((int)response.StatusCode == 200) { 
        //    string resdata = response.Content.ReadAsStringAsync().Result.ToString();
        //    var data = JsonConvert.DeserializeObject<List<Delhiveryresponse>>(resdata);
        //    return data[0].total_amount;
        //    }
        //    else
        //    {
        //        return 70;
        //    }
        //}
        public Tuple<string, string> Fetchaddressbymobile(decimal Mobile)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                User userid = context.Users.Where(x => x.MobileNo == Mobile).FirstOrDefault();
                if (userid != null)
                {
                    UserAddress address = context.UserAddresses.Where(x => x.UserId == userid.UserId).FirstOrDefault();
                    var text = address.StreetAddress1 + "," + address.StreetAddress2 + "," + address.LandMark + "," + address.City + "," + address.StateName;
                    return Tuple.Create(text, address.PinCode);

                }
                else
                {
                    return Tuple.Create("", "");
                }
            }
        }
        public UserAddress UserAddress(long userId)
        {
            UserAddress address = new UserAddress();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                address = context.UserAddresses.Where(x => x.UserId == userId).OrderByDescending(q => q.UserAddressId).FirstOrDefault();
            }
            return address;
        }
        public UserAddress UserAddressId(long AddressId)
        {
            UserAddress address = new UserAddress();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                address = context.UserAddresses.Where(x => x.UserAddressId == AddressId).OrderByDescending(q => q.UserAddressId).FirstOrDefault();
            }
            return address;
        }
        public User User(long userId)
        {
            User userinf = new User();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                userinf = context.Users.Where(x => x.UserId == userId).FirstOrDefault();
            }
            return userinf;
        }
        public List<State> GetAllStates()
        {
            List<State> states = new List<State>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                states = context.States.Where(x => x.IsActive == true && x.IsDeleted == false).ToList();
            }
            return states;
        }

        public int UpdateUserAddress(UserAddress address)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                //UserAddress data = context.UserAddresses.FirstOrDefault(x => x.UserId == address.UserId);
                //if (data == null)
                //{
                    UserAddress userAddress = new UserAddress();
                    userAddress.AddressTypeId = 2;
                    userAddress.CountryId = 1;
                    userAddress.City = address.City;

                    userAddress.LandMark = address.LandMark;
                    if (address.LandMark == null)
                    {
                        userAddress.LandMark = "";
                    }
                    userAddress.PinCode = address.PinCode;
                    userAddress.IsActive = false;
                    userAddress.IsDeleted = false;
                    userAddress.CreatedOn = DateTime.Now;
                    userAddress.StateId = address.StateId;
                    userAddress.StateName = context.States.Where(x => x.StateId == address.StateId).FirstOrDefault().StateName;
                    userAddress.StreetAddress1 = address.StreetAddress1;
                    userAddress.StreetAddress2 = address.StreetAddress2;
                    userAddress.UpDatedOn = DateTime.Now;
                    userAddress.UserId = address.UserId;
                    context.UserAddresses.Add(userAddress);
                    return context.SaveChanges();

                //}
                //else
                //{
                //    data.City = address.City;
                //    data.LandMark = address.LandMark;
                //    if (data.LandMark == null)
                //    {
                //        data.LandMark = "";
                //    }
                //    data.UserId = address.UserId;
                //    data.PinCode = address.PinCode;
                //    data.StateId = address.StateId;
                //    data.StateName = context.States.Where(x => x.StateId == address.StateId).FirstOrDefault().StateName;
                //    data.StreetAddress1 = address.StreetAddress1;
                //    data.StreetAddress2 = address.StreetAddress2;
                //    data.UpDatedOn = DateTime.Now;
                //}
                //return context.SaveChanges();
            }
        }
        public int UpdateUserdata(Useraddinf address)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                UserAddress data = context.UserAddresses.FirstOrDefault(x => x.UserAddressId == address.UserAddressId);
                if(data==null)
                {
                    UserAddress adddata = new UserAddress();
                    adddata.City = address.City;
                    adddata.LandMark = address.LandMark;
                    adddata.UserId = address.UserId;
                    adddata.PinCode = address.PinCode;
                    adddata.StateId = address.StateId;
                    adddata.StateName = context.States.Where(x => x.StateId == address.StateId).FirstOrDefault().StateName;
                    adddata.StreetAddress1 = address.StreetAddress1;
                    adddata.StreetAddress2 = address.StreetAddress2;
                    adddata.UpDatedOn = DateTime.Now;
                  return  AddUserAddress(adddata);

                }
                else { 
                data.City = address.City;
                data.LandMark = address.LandMark;
                data.UserId = address.UserId;
                data.PinCode = address.PinCode;
                data.StateId = address.StateId;
                data.StateName = context.States.Where(x => x.StateId == address.StateId).FirstOrDefault().StateName;
                data.StreetAddress1 = address.StreetAddress1;
                data.StreetAddress2 = address.StreetAddress2;
                data.UpDatedOn = DateTime.Now;
                return context.SaveChanges();
                }
            }
        }
        public int UpdateUserinfo(Useraddinf address)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                User data = context.Users.FirstOrDefault(x => x.UserId == address.UserId);


                data.FirstName = address.FirstName;
                data.LastName = address.LastName;
                data.UserId = address.UserId;
                data.EmailId = address.EmailId;
                data.MobileNo = address.MobileNo;
                //data.StateName = context.States.Where(x => x.StateId == address.StateId).FirstOrDefault().StateName;
                //data.StreetAddress1 = address.StreetAddress1;
                //data.StreetAddress2 = address.StreetAddress2;
                data.UpDatedOn = DateTime.Now;
                BalUtility.CreateSession(data, Shared.Sessions.CustomerLogin);

                return context.SaveChanges();
            }
        }
        public int AddUserAddress(UserAddress address)
        {
            int i = 0;
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                UserAddress data = new UserAddress();
                data.AddressTypeId = 2;
                data.CountryId = 1;
                data.City = address.City;
                data.LandMark = address.LandMark;
                data.PinCode = address.PinCode;
                data.IsActive = false;
                data.IsDeleted = false;
                data.CreatedOn = DateTime.Now;
                data.StateId = address.StateId;
                data.StateName = context.States.Where(x => x.StateId == address.StateId).FirstOrDefault().StateName;
                data.StreetAddress1 = address.StreetAddress1;
                data.StreetAddress2 = address.StreetAddress2;
                data.UpDatedOn = DateTime.Now;
                data.UserId = address.UserId;

                context.UserAddresses.Add(data);
                i = context.SaveChanges();
            }
            return i;
        }
        public int UpdateUseralternatenumber(long mobnum)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                var userdata = (User)BalUtility.GetSession(Shared.Sessions.CustomerLogin);
                User data = context.Users.FirstOrDefault(x => x.UserId == userdata.UserId);


                data.AlternateContactNumber = mobnum;

                return context.SaveChanges();
            }
        }

    }
    public class UserRepository : RepositoryBase<User>
    {
        public int UserDetails(DateTime frmdt, DateTime todt)
        {
            //using (IDbConnection context = new SqlConnection(ConfigurationManager.ConnectionStrings["db_Zon_HuwEntities1"].ConnectionString))
            //{
            //    int usercount = context.Query<User>("select * from Users where CreatedOn<'" + frmdt.ToShortDateString() + "' and CreatedOn > '" + todt.ToShortDateString() + "'").Count();
            //    return usercount;
            //}

            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {

                int usercount = (from user in context.Users
                                 where user.CreatedOn < frmdt && user.CreatedOn > todt
                                 select new
                                 {
                                 }).ToList().Count();
                return usercount;

            }
        }

        public int ChangePassword(ChangePassword passwordInfo)
        {
            int i = 0;
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                User data = context.Users.Where(x => x.UserId == passwordInfo.UserId).FirstOrDefault();
                if (data != null)
                {
                    if (data.PassCode == passwordInfo.OldPassword)
                    {
                        data.PassCode = passwordInfo.NewPassword;
                        i = context.SaveChanges();
                    }
                    else
                    {
                        i = 2;
                    }
                }
            }
            return i;
        }
    }
    public class RoleRepository : RepositoryBase<Role>
    {
    }
    public class CountryRepository : RepositoryBase<Country>
    {
    }
    public class userproducttransactionRepository : RepositoryBase<UserProductTransaction>
    {

        public decimal productcost(DateTime frmdt, DateTime todt)
        {
            //using (IDbConnection context = new SqlConnection(ConfigurationManager.ConnectionStrings["db_Zon_HuwEntities1"].ConnectionString))
            //{
            //    decimal total = 0;
            //    if (frmdt != todt)
            //    {
            //        var productcst = context.Query<PaymentTransaction>("select TxnAmount from PaymentTransactions where CreatedOn <'" + frmdt + "' and CreatedOn>'" + todt + "' and TxnStatus='SUCCESS'").ToList();
            //        foreach (var item in productcst)
            //        {
            //            total = total + Convert.ToDecimal(item.TxnAmount);
            //        }
            //    }
            //    else
            //    {
            //        var productcst = context.Query<PaymentTransaction>("select TxnAmount from PaymentTransactions where TxnStatus='SUCCESS'").ToList();
            //        foreach (var item in productcst)
            //        {
            //            total = total + Convert.ToDecimal(item.TxnAmount);
            //        }
            //    }
            //    return total;
            //}

            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                decimal total = 0;
                if (frmdt != todt)
                {
                    var productcst = (from UserProductTransactions in context.PaymentTransactions
                                      where UserProductTransactions.CreatedOn < frmdt && UserProductTransactions.CreatedOn > todt
                                      && UserProductTransactions.TxnStatus == "SUCCESS"
                                      select new
                                      {
                                          UserProductTransactions.TxnAmount
                                      }).ToList();

                    foreach (var item in productcst)
                    {
                        total = total + Convert.ToDecimal(item.TxnAmount);
                    }
                }
                else
                {
                    var productcst = (from UserProductTransactions in context.PaymentTransactions
                                      where UserProductTransactions.TxnStatus == "SUCCESS"
                                      select new
                                      {
                                          UserProductTransactions.TxnAmount
                                      }).ToList();

                    foreach (var item in productcst)
                    {
                        total = total + Convert.ToDecimal(item.TxnAmount);
                    }
                }
                return total;
            }
        }


        public decimal Productcost()
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                decimal total = 0;

                var productcst = (from UserProductTransactions in context.PaymentTransactions
                                  where UserProductTransactions.TxnStatus == "SUCCESS"
                                  select new
                                  {
                                      UserProductTransactions.TxnAmount
                                  }).ToList();

                foreach (var item in productcst)
                {
                    total = total + Convert.ToDecimal(item.TxnAmount);
                }

                return total;
            }
        }
    }

    public class ProductRepository : RepositoryBase<Product>
    {

        public int ProductDetails(DateTime frmdt, DateTime todt)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                int productcount = (from UserProductTransactions in context.UserProductTransactions
                                    where UserProductTransactions.CreatedOn < frmdt && UserProductTransactions.CreatedOn > todt
                                    select new
                                    {
                                    }).ToList().Count();
                return productcount;

            }
        }

        public dynamic GetProductDetails(int ProductId)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                //  Context.Database.Connection.Open();
                var data = (from p in Context.Products
                            where p.ProductId == ProductId
                            select new
                            {
                                ProductId = p.ProductId,

                                subcategory =
                                             (from sc in Context.SubCategories
                                              where sc.SubCategoryId == p.SubCategoryId
                                              select new
                                              {
                                                  subcategoryId = sc.SubCategoryId,
                                                  subcategoryName = sc.SubCategoryName,

                                                  categoryId =
                                                      (from c in Context.Categories
                                                       where c.CategoryId == sc.CategoryId
                                                       select new
                                                       {
                                                           categoryId = c.CategoryId,
                                                           categoryName = c.CategoryName,

                                                           supercategory =
                                                                     (from suprc in Context.SuperCategories
                                                                      where suprc.SuperCategoryId == c.SuperCategoryId
                                                                      select new
                                                                      {
                                                                          supercategoryId = suprc.SuperCategoryId,
                                                                          supercategoryName = suprc.SuperCategoryName
                                                                      })
                                                       })

                                              }),

                                isfeaturedproduct = p.IsFeaturedProduct,
                                ProductName = p.ProductName,
                                productdescription = p.ProductDescription,
                                quantity = p.Quantity,
                                productoriginalcost = p.ProductOriginalCost,
                                ProductCost = p.ProductCost,
                                productdiscountpercentage = p.ProductDiscountPercentage,
                                productdiscountcost = p.ProductDiscountCost,
                                productimageurl = p.ProductImgUrl,
                                productfeaturescontent = p.ProductFeaturesContent,
                                isactive = p.IsActive,
                                isdeleted = p.IsDeleted,
                                createdon = p.CreatedOn,
                                updatedon = p.UpdatedOn,
                                createdby = p.CreatedBy,
                                updatedby = p.UpdatedBy,
                                issold = p.IsSold,
                                cancompare = p.CanCompare,
                                hasreviews = p.HasReviews,
                                canreviewsneedpermissions = p.CanReviewsNeedPermission,

                                subproduct = (from q in Context.SubProducts
                                              where q.ProductId == p.ProductId
                                              select new
                                              {
                                                  productId = q.ProductId,
                                                  subproductId = q.SubProductId,
                                                  spName = q.SPName,
                                                  subproductoriginalcost = q.ProductOriginalCost,
                                                  subproductdiscountpercentage = q.ProductDiscountPercentage,
                                                  subproductdiscountcost = q.ProductDiscountCost,
                                                  subproductcost = q.ProductCost,
                                                  subproductquantity = q.Quantity
                                              }),

                                relatedproduct = (from rp in Context.RelatedProducts
                                                  where rp.ProductId == p.ProductId
                                                  select new
                                                  {
                                                      productId = rp.ProductId,
                                                      id = rp.Id,
                                                      relatedproductId = rp.RelatedProductId
                                                  }),

                                ProductSpecifications = p.ProductSpecifications,
                                // ProductFeatures = p.ProductFeatures,
                                // ProductsGalleries = p.ProductsGalleries



                            }).ToList();

                return data.ToList();
            }
        }

        public void Save(Product product)
        {
            try
            {
                product.ProductImgUrl = product.ProductImgs.Upload(Shared.ProductImageTypes.ProductImg);

                Insert(product);
            }
            catch (System.Data.SqlTypes.SqlTypeException sdex)
            {
                throw sdex;
            }


            catch (Exception ex)
            {
                // // Shared.Log.Error(ex);
                throw;
            }
        }

        public void UpdateProduct(Product product)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                Product dbProduct = (from a in Context.Products where a.ProductId == product.ProductId select a).FirstOrDefault();

                dbProduct.ProductId = product.ProductId;
                dbProduct.IsFeaturedProduct = product.IsFeaturedProduct;
                dbProduct.CanCompare = product.CanCompare;
                dbProduct.HasReviews = product.HasReviews;
                dbProduct.CanReviewsNeedPermission = product.CanReviewsNeedPermission;
                dbProduct.Occasion = product.Occasion;
                dbProduct.ProductCode = product.ProductCode;
                dbProduct.ProductColor = product.ProductColor;
                dbProduct.ProductDescription = product.ProductDescription;
                dbProduct.ShortDescription = product.ShortDescription;
                dbProduct.ProductOriginalCost = product.ProductOriginalCost;
                dbProduct.ProductCost = product.ProductCost;
                dbProduct.ProductDiscountPercentage = product.ProductDiscountPercentage;
                dbProduct.ProductDiscountCost = product.ProductDiscountCost;
                dbProduct.Quantity = product.Quantity;
                dbProduct.ProductName = product.ProductName;
                dbProduct.Brand = product.Brand;
                dbProduct.ProductFeaturesContent = product.ProductFeaturesContent;
                dbProduct.Free_Product_ID = product.Free_Product_ID;
                dbProduct.Is_Free_Product_Active = product.Is_Free_Product_Active;
                dbProduct.SubCategoryId = product.SubCategoryId;
                if (product.ProductImgs != null && product.ProductImgUrl != null)
                {
                    dbProduct.ProductImgs = product.ProductImgs;
                    dbProduct.ProductImgUrl = product.ProductImgUrl;
                }

                foreach (var item in product.ProductFeatures)
                {
                    ProductFeature dbProductFeature = new ProductFeature();
                    if (item.ProductFeatureId != 0)
                    {
                        dbProductFeature = (from a in Context.ProductFeatures where a.ProductFeatureId == item.ProductFeatureId select a).FirstOrDefault();
                    }
                    if (dbProductFeature == null)
                    {
                        dbProductFeature = new ProductFeature();
                    }

                    dbProductFeature.ProductId = item.ProductId;
                    dbProductFeature.FeatureInfo = item.FeatureInfo;
                    dbProductFeature.FeaturesSubCategoryId = item.FeaturesSubCategoryId;
                    if (item.ProductFeatureId == 0)
                    {
                        Context.ProductFeatures.Add(dbProductFeature);
                    }
                }

                foreach (var item in product.ProductSpecifications)
                {
                    ProductSpecification dbProductSpecification = new ProductSpecification();
                    if (item.ProductSpecificationId != 0)
                    {
                        dbProductSpecification = (from a in Context.ProductSpecifications where a.ProductSpecificationId == item.ProductSpecificationId select a).FirstOrDefault();
                    }
                    if (dbProductSpecification == null)
                    {
                        dbProductSpecification = new ProductSpecification();
                    }
                    dbProductSpecification.ProductId = item.ProductId;
                    dbProductSpecification.ProductSpecificationName = item.ProductSpecificationName;
                    dbProductSpecification.ProductSpecificationNameValues = item.ProductSpecificationNameValues;
                    dbProductSpecification.SpecificationTypeId = item.SpecificationTypeId;

                    if (item.ProductSpecificationId == 0)
                    {
                        Context.ProductSpecifications.Add(dbProductSpecification);
                    }
                }

                foreach (var item in product.SubProducts)
                {
                    SubProduct dbSubProduct = new SubProduct();
                    if (item.SubProductId != 0)
                    {
                        dbSubProduct = (from a in Context.SubProducts where a.SubProductId == item.SubProductId select a).FirstOrDefault();
                    }
                    if (dbSubProduct == null)
                    {
                        dbSubProduct = new SubProduct();
                    }
                    dbSubProduct.ProductId = item.ProductId;
                    dbSubProduct.SPName = item.SPName;
                    dbSubProduct.Quantity = item.Quantity;
                    dbSubProduct.ProductOriginalCost = item.ProductOriginalCost;
                    dbSubProduct.ProductDiscountPercentage = item.ProductDiscountPercentage;
                    dbSubProduct.ProductDiscountCost = item.ProductDiscountCost;
                    dbSubProduct.ProductCost = item.ProductCost;

                    if (item.SubProductId == 0)
                    {
                        Context.SubProducts.Add(dbSubProduct);
                    }
                }

                foreach (var item in product.RelatedProducts)
                {
                    RelatedProduct dbRelatedProduct = new RelatedProduct();
                    if (item.Id != 0)
                    {
                        dbRelatedProduct = (from a in Context.RelatedProducts where a.Id == item.Id select a).FirstOrDefault();
                    }
                    if (dbRelatedProduct == null)
                    {
                        dbRelatedProduct = new RelatedProduct();
                    }
                    dbRelatedProduct.ProductId = item.ProductId;
                    dbRelatedProduct.RelatedProductId = item.RelatedProductId;

                    if (item.Id == 0)
                    {
                        Context.RelatedProducts.Add(dbRelatedProduct);
                    }
                }

                Context.SaveChanges();

            }
        }

        public void UpdateProductQtyAndInsert(Product product)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                Product dbProduct = (from a in Context.Products where a.ProductId == product.ProductId select a).FirstOrDefault();
                dbProduct.Quantity = product.Quantity;

                foreach (var item in product.SubProducts)
                {
                    SubProduct dbSubProduct = new SubProduct();
                    if (item.SubProductId != 0)
                    {
                        dbSubProduct = (from a in Context.SubProducts where a.SubProductId == item.SubProductId select a).FirstOrDefault();
                    }

                    dbSubProduct.ProductId = item.ProductId;
                    dbSubProduct.SPName = item.SPName;
                    dbSubProduct.Quantity = item.Quantity;

                }
                Context.SaveChanges();
            }
        }

        public bool OrderProducts(ICollection<UserProductTransaction> data)
        {
            try
            {
                foreach (var userProductTransaction in data)
                {
                    userProductTransaction.Product = null;

                    foreach (var item in userProductTransaction.UserProductTransactionSpecifications)
                        item.UserProductTransaction = null;
                }

                var repository = new UserProductTransactionRepository();
                repository.Insert(data);
                return true;
            }
            catch (Exception ex)
            {
                //// Shared.Log.Error(ex);
                throw;
            }
        }

        public List<Product> GetLatestProductList()
        {
            var repository = new ProductRepository();
            int totalRecords;
            return repository.FetchAllByPage(p => p.CreatedOn, out totalRecords, 0, 52, (c => c.IsSold == false && c.IsActive && c.IsDeleted == false && c.Quantity > 0), null, "", true);
        }

        public List<Product> GetAllLatestProductList()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                List<Product> data = new List<Product>();
                var dta = Context.Products.Where(f => f.IsSold == false && f.IsActive == true && f.IsDeleted == false && f.Quantity > 0).OrderByDescending(f => f.CreatedOn).Take(4);
                data = dta.ToList();
                return data;
            }
        }

        public dynamic GetDiscountProductList()
        {
            var repository = new ProductRepository();

            //using (IDbConnection context = new SqlConnection(ConfigurationManager.ConnectionStrings["db_Zon_HuwEntities1"].ConnectionString))
            //{
            //    var datas = context.Query<Product>("select Top 3 ProductDiscountCost,ProductId,ProductImgUrl from Products where IsSold='false' order by ProductDiscountCost desc").ToList();
            //    return datas;
            //}

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                //List<Product> data = new List<Product>();
                //var dta = Context.Products.Where(f => f.IsSold == false).OrderByDescending(f => f.CreatedOn).ToList();
                //var dta = Context.Products.Where(f => f.IsSold && f.IsDeleted == false).OrderBy(f => f.ProductDiscountCost).Take(3);
                var datas = (from dis in Context.Products
                             where dis.IsSold == false
                             orderby dis.ProductDiscountCost descending
                             select new
                             {
                                 dis.ProductDiscountCost,
                                 dis.ProductId,
                                 dis.ProductImgUrl
                             }).Take(3);
                return datas.ToList();
            }
        }

        public dynamic GetProducts(int rows, long ProductId, string ProductName, int SuperCategory, int Category, int SubCategory, string ProductStatus, string Brand, int Quantity)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                List<Product> data = new List<Product>();

                bool status = true;
                if (ProductStatus == "1")
                {
                    status = true;
                }
                else if (ProductStatus == "-1")
                {
                    ProductStatus = null;
                }
                else
                {
                    status = false;
                }


                var datas = (from p in Context.Products
                             join subc in Context.SubCategories on p.SubCategoryId equals subc.SubCategoryId
                             join c in Context.Categories on subc.CategoryId equals c.CategoryId
                             join sup in Context.SuperCategories on c.SuperCategoryId equals sup.SuperCategoryId
                             where (ProductId == 0 ? true : (p.ProductId == ProductId))
                             && (ProductName == null ? true : (p.ProductName.Contains(ProductName)))
                             && (SuperCategory == 0 ? true : (p.SubCategoryId == SuperCategory))
                             && (Category == 0 ? true : (subc.CategoryId == Category))
                             && (SubCategory == 0 ? true : (c.SuperCategoryId == SubCategory))
                             && (Brand == null ? true : (p.Brand == Brand))
                             && (Quantity == 0 ? true : ((Quantity == 1 ? p.Quantity <= 0 : (Quantity == 2 ? (p.Quantity >= 1 && p.Quantity < 5) : (p.Quantity >= 5)))))
                             && (ProductStatus == null ? true : (p.IsDeleted == status))
                             select new
                             {
                                 ProductId = p.ProductId,
                                 IsActive = p.IsActive,
                                 IsDeleted = p.IsDeleted,
                                 IsSold = p.IsSold,
                                 ProductCost = p.ProductCost,
                                 ProductDiscountPercentage = p.ProductDiscountPercentage,
                                 ProductOriginalCost = p.ProductOriginalCost,
                                 ProductImgUrl = p.ProductImgUrl,
                                 ProductName = p.ProductName,
                                 Quantity = p.Quantity,
                                 UpdatedOn = p.UpdatedOn,
                                 Brand = p.Brand,
                                 CreatedOn = p.CreatedOn,
                                 SubCategoryName = p.SubCategory.SubCategoryName,
                                 SoldQty = p.UserProductTransactions.Where(x => x.ProductId == p.ProductId).Count()
                             }).OrderByDescending(x => x.SoldQty).ToList();


                return datas;
            }
        }

        public List<Product> GetFeatureProductList()
        {
            var repository = new ProductRepository();

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                //int totalRecords;
                //return repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 4,
                //    (c => c.IsSold == false && c.IsFeaturedProduct == true), null, "", false);

                List<Product> data = new List<Product>();
                var dta = Context.Products.Where(f => f.IsFeaturedProduct == true && f.IsActive == true && f.Quantity > 0 && f.IsDeleted == false).OrderByDescending(f => f.CreatedOn).Take(4);
                data = dta.ToList();
                return data;
            }

        }

        public List<Product> GetAllFeatureProductList()
        {
            var repository = new ProductRepository();

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                //int totalRecords;
                //return repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 4,
                //    (c => c.IsSold == false && c.IsFeaturedProduct == true), null, "", false);

                List<Product> data = new List<Product>();
                var dta = Context.Products.Where(f => f.IsFeaturedProduct == true && f.IsDeleted == false && f.Quantity > 0 && f.IsActive == true).OrderByDescending(f => f.CreatedOn).ToList().Take(8);
                data = dta.ToList();
                return data;
            }

        }

        public Product GetProduct(int productId)
        {
            var repository = new ProductRepository();
            int totalRecords;
            return repository.Single(p => p.ProductId == productId);

        }

        public dynamic GetBrandNames()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> brands = (from s in Context.Products
                                              select new
                                              {
                                                  Brand = s.Brand
                                              }).Distinct().ToList();

                return brands;
            }

        }

        public dynamic GetProductsBySuperCategory(int SuperCatId, int sort, int value)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                if (SuperCatId == 8)
                {
                    list = (from p in context.Products
                            where p.IsActive == true && p.ProductDiscountPercentage != 0
                            && p.Quantity > 0 && p.IsDeleted == false
                            select new ProductListDTO
                            {
                                Brand = p.Brand,
                                CategoryId = p.SubCategory.CategoryId,
                                CategoryName = p.SubCategory.Category.CategoryName,
                                IsActive = p.IsActive,
                                IsDeleted = p.IsDeleted,
                                IsFeaturedProduct = p.IsFeaturedProduct,
                                IsSold = p.IsSold,
                                ProductCost = p.ProductCost,
                                ProductDiscountPercentage = p.ProductDiscountPercentage,
                                ProductId = p.ProductId,
                                ProductImgUrl = p.ProductImgUrl,
                                ProductName = p.ProductName,
                                ProductOriginalCost = p.ProductOriginalCost,
                                Quantity = p.Quantity,
                                SubCategoryId = p.SubCategoryId,
                                SubCategoryName = p.SubCategory.SubCategoryName,
                                UpdatedOn = p.UpdatedOn
                            }).OrderByDescending(x => x.UpdatedOn).ToList();
                }
                else
                {
                    list = (from p in context.Products
                            where p.SubCategory.Category.SuperCategoryId == SuperCatId && p.IsActive == true
                            && p.Quantity > 0 && p.IsDeleted == false
                            select new ProductListDTO
                            {
                                Brand = p.Brand,
                                CategoryId = p.SubCategory.CategoryId,
                                CategoryName = p.SubCategory.Category.CategoryName,
                                IsActive = p.IsActive,
                                IsDeleted = p.IsDeleted,
                                IsFeaturedProduct = p.IsFeaturedProduct,
                                IsSold = p.IsSold,
                                ProductCost = p.ProductCost,
                                ProductDiscountPercentage = p.ProductDiscountPercentage,
                                ProductId = p.ProductId,
                                ProductImgUrl = p.ProductImgUrl,
                                ProductName = p.ProductName,
                                ProductOriginalCost = p.ProductOriginalCost,
                                Quantity = p.Quantity,
                                SubCategoryId = p.SubCategoryId,
                                SubCategoryName = p.SubCategory.SubCategoryName,
                                UpdatedOn = p.UpdatedOn
                            }).ToList();
                }

                if (sort == 1)
                {
                    list = list.OrderBy(x => x.ProductCost).ToList();
                }
                else if (sort == 2)
                {
                    list = list.OrderByDescending(x => x.ProductCost).ToList();
                }

                //if (value == 0)
                //{
                //    list = list.ToList();
                //}
                //else
                //{
                //    int skip = 0;
                //    if (value > 15)
                //    {
                //        skip = value - 15;
                //    }
                //    list = list.Skip(skip).Take(value - skip).ToList();
                //}
                return list;
            }
        }

        public dynamic GetProductsBetweenPriceinSuperCategory(int SuperCatId, int sort, decimal MinPrice, decimal MaxPrice)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                if (SuperCatId == 8)
                {
                    list = (from p in context.Products
                            where p.IsActive == true
                            && p.Quantity > 0 && p.IsDeleted == false
                            && p.ProductCost >= MinPrice && p.ProductCost <= MaxPrice
                            select new ProductListDTO
                            {
                                Brand = p.Brand,
                                CategoryId = p.SubCategory.CategoryId,
                                CategoryName = p.SubCategory.Category.CategoryName,
                                IsActive = p.IsActive,
                                IsDeleted = p.IsDeleted,
                                IsFeaturedProduct = p.IsFeaturedProduct,
                                IsSold = p.IsSold,
                                ProductCost = p.ProductCost,
                                ProductDiscountPercentage = p.ProductDiscountPercentage,
                                ProductId = p.ProductId,
                                ProductImgUrl = p.ProductImgUrl,
                                ProductName = p.ProductName,
                                ProductOriginalCost = p.ProductOriginalCost,
                                Quantity = p.Quantity,
                                SubCategoryId = p.SubCategoryId,
                                SubCategoryName = p.SubCategory.SubCategoryName,
                                UpdatedOn = p.UpdatedOn
                            }).OrderByDescending(x => x.ProductDiscountPercentage).ToList();
                }
                else
                {
                    list = (from p in context.Products
                            where p.SubCategory.Category.SuperCategoryId == SuperCatId && p.IsActive == true
                            && p.Quantity > 0 && p.IsDeleted == false
                           && p.ProductCost >= MinPrice && p.ProductCost <= MaxPrice
                            select new ProductListDTO
                            {
                                Brand = p.Brand,
                                CategoryId = p.SubCategory.CategoryId,
                                CategoryName = p.SubCategory.Category.CategoryName,
                                IsActive = p.IsActive,
                                IsDeleted = p.IsDeleted,
                                IsFeaturedProduct = p.IsFeaturedProduct,
                                IsSold = p.IsSold,
                                ProductCost = p.ProductCost,
                                ProductDiscountPercentage = p.ProductDiscountPercentage,
                                ProductId = p.ProductId,
                                ProductImgUrl = p.ProductImgUrl,
                                ProductName = p.ProductName,
                                ProductOriginalCost = p.ProductOriginalCost,
                                Quantity = p.Quantity,
                                SubCategoryId = p.SubCategoryId,
                                SubCategoryName = p.SubCategory.SubCategoryName,
                                UpdatedOn = p.UpdatedOn
                            }).OrderByDescending(x => x.ProductDiscountPercentage).ToList();
                }

            }
            return list;
        }

        public IEnumerable<Object> Getbrnds()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> brands = (from s in Context.Products
                                              where s.IsActive == true && s.IsDeleted == false
                                              select new
                                              {
                                                  Brand = s.Brand

                                              }).Distinct().ToList();

                // orderby s.Brand ascending
                // select s.Brand).Distinct();
                return brands;
            }
        }

        //public IEnumerable<Object> GetbrndsByCatId(long pcategoryId)
        //{
        //    using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
        //    {
        //        // 
        //        var SubCatgries = (from s in Context.Categories //var SubCat
        //                                           select new
        //                                           {
        //                                               Categories = (from c in Context.SubCategories
        //                                                             where c.Category.CategoryId == pcategoryId
        //                                                             select new
        //                                                             {
        //                                                                 SubCategoryId = c.SubCategoryId,
        //                                                                 // SubCategoryName = c.SubCategoryName
        //                                                             }).Distinct()
        //                                           }).ToList();
        //        //IEnumerable<Object> totlbrands;
        //        //IEnumerable<Object> brands;
        //        // StringBuilder obj = new StringBuilder();
        //        //List<long> subcatlst = new List<long>();
        //        // int totalRecords;
        //        //foreach (var item in SubCatgries)
        //        //{
        //        //    subcatlst.Add(Convert.ToInt64(item));

        //            //long id = Convert.ToInt64(item.GetType().GetProperty("Brand").GetValue(item, null));
        //            //brands = (from s in Context.Products
        //            //          where s.SubCategoryId == id
        //            //                              select new
        //            //                              {
        //            //                                  Brand = s.Brand

        //            //                              }).Distinct().ToList();

        //            //obj.Append(brands);
        //            //totlbrands = totlbrands + brands;
        //       // }
        //        //ProductRepository repository = new ProductRepository();
        //        //var data = pcategoryId != 0 ? (repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 0,
        //        //    (p => p.IsSold == false && p.IsActive && p.IsDeleted == false && p.SubCategory.CategoryId == pcategoryId && (subcatlst.Count == 0 ? true : subcatlst.Contains(p.SubCategoryId))), null, "").Distinct()) : null;

        //        //var h = obj;
        //        // IEnumerable<Object> brands ;
        //        //foreach (var item in SubCat)
        //        //{
        //        //    var bds = 
        //        //    brands = brands + 
        //        //}
        //        //List<long> SCat = new List<long>();
        //        //SCat.Add(SubCat);
        //        //return brands;
        //    }
        //}

        public dynamic GetProductsByCategory(int SuperCatId, int SubId, int CatId, int sort, string brand)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                List<ProductListDTO> subProductlist = new List<ProductListDTO>();
                if (SubId == 0)
                {
                    subProductlist = (from p in context.Products
                                      where p.SubCategory.CategoryId == CatId && p.IsActive == true
                                      && p.Quantity > 0 && p.IsDeleted == false
                                      select new ProductListDTO
                                      {
                                          Brand = p.Brand,
                                          CategoryId = p.SubCategory.CategoryId,
                                          CategoryName = p.SubCategory.Category.CategoryName,
                                          IsActive = p.IsActive,
                                          IsDeleted = p.IsDeleted,
                                          IsFeaturedProduct = p.IsFeaturedProduct,
                                          IsSold = p.IsSold,
                                          ProductCost = p.ProductCost,
                                          ProductDiscountPercentage = p.ProductDiscountPercentage,
                                          ProductId = p.ProductId,
                                          ProductImgUrl = p.ProductImgUrl,
                                          ProductName = p.ProductName,
                                          ProductOriginalCost = p.ProductOriginalCost,
                                          Quantity = p.Quantity,
                                          SubCategoryId = p.SubCategoryId,
                                          SubCategoryName = p.SubCategory.SubCategoryName,
                                          UpdatedOn = p.UpdatedOn,
                                          SuperCategoryId = SuperCatId
                                      }).ToList();
                }
                else
                {
                    subProductlist = (from p in context.Products
                                      where p.SubCategory.SubCategoryId == SubId && p.IsActive == true
                                      && p.Quantity > 0 && p.IsDeleted == false
                                      select new ProductListDTO
                                      {
                                          Brand = p.Brand,
                                          CategoryId = p.SubCategory.CategoryId,
                                          CategoryName = p.SubCategory.Category.CategoryName,
                                          IsActive = p.IsActive,
                                          IsDeleted = p.IsDeleted,
                                          IsFeaturedProduct = p.IsFeaturedProduct,
                                          IsSold = p.IsSold,
                                          ProductCost = p.ProductCost,
                                          ProductDiscountPercentage = p.ProductDiscountPercentage,
                                          ProductId = p.ProductId,
                                          ProductImgUrl = p.ProductImgUrl,
                                          ProductName = p.ProductName,
                                          ProductOriginalCost = p.ProductOriginalCost,
                                          Quantity = p.Quantity,
                                          SubCategoryId = p.SubCategoryId,
                                          SubCategoryName = p.SubCategory.SubCategoryName,
                                          UpdatedOn = p.UpdatedOn
                                      }).ToList();
                }

                if (sort == 1)
                {
                    subProductlist = subProductlist.OrderBy(x => x.ProductCost).ToList();
                }
                else if (sort == 2)
                {
                    subProductlist = subProductlist.OrderByDescending(x => x.ProductCost).ToList();
                }

                list.AddRange(subProductlist);
            }
            return list.ToList();
        }

        public dynamic GetSubCategoryList(int CatId)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {

                List<ProductListDTO> subCatlist = (from p in context.SubCategories
                                                   where p.CategoryId == CatId && p.IsActive == true
                                                   select new ProductListDTO
                                                   {
                                                       CategoryId = p.CategoryId,
                                                       CategoryName = p.Category.CategoryName,
                                                       SubCategoryId = p.SubCategoryId,
                                                       SubCategoryName = p.SubCategoryName,
                                                       SuperCategoryId = p.Category.SuperCategoryId.Value
                                                   }).ToList();

                list.AddRange(subCatlist);
            }
            return list.ToList();
        }

        public dynamic GetProductsBetweenPriceinCategory(int SuperCatId, int SubId, int CatId, int sort, string brand, decimal MinPrice, decimal MaxPrice)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {

                list = (from p in context.Products
                        where p.SubCategory.CategoryId == CatId && p.IsActive == true
                        && p.Quantity > 0 && p.IsDeleted == false
                       && p.ProductCost >= MinPrice && p.ProductCost <= MaxPrice
                        select new ProductListDTO
                        {
                            Brand = p.Brand,
                            CategoryId = p.SubCategory.CategoryId,
                            CategoryName = p.SubCategory.Category.CategoryName,
                            IsActive = p.IsActive,
                            IsDeleted = p.IsDeleted,
                            IsFeaturedProduct = p.IsFeaturedProduct,
                            IsSold = p.IsSold,
                            ProductCost = p.ProductCost,
                            ProductDiscountPercentage = p.ProductDiscountPercentage,
                            ProductId = p.ProductId,
                            ProductImgUrl = p.ProductImgUrl,
                            ProductName = p.ProductName,
                            ProductOriginalCost = p.ProductOriginalCost,
                            Quantity = p.Quantity,
                            SubCategoryId = p.SubCategoryId,
                            SubCategoryName = p.SubCategory.SubCategoryName,
                            UpdatedOn = p.UpdatedOn
                        }).ToList();

            }
            return list;
        }

        public dynamic GetBrandList(int SubId)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {

                List<ProductListDTO> subCatlist = (from p in context.Products
                                                   where p.SubCategoryId == SubId && p.IsActive == true
                                                   && p.IsDeleted == false && p.Quantity > 0
                                                   select new ProductListDTO
                                                   {
                                                       Brand = p.Brand
                                                   }).ToList();

                list.AddRange(subCatlist);
            }
            return list.ToList();
        }

        public dynamic GetCategoryBrandList(int CatId)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                list = (from p in context.Products
                        where p.SubCategory.CategoryId == CatId && p.IsActive == true
                        && p.IsDeleted == false && p.Quantity > 0
                        select new ProductListDTO
                        {
                            Brand = p.Brand
                        }).ToList();
            }
            return list;
        }

        public dynamic GetSuperCatBrandList(int SuperCatId)
        {
            List<ProductListDTO> list = new List<ProductListDTO>();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {

                list = (from p in context.Products
                        where p.SubCategory.Category.SuperCategoryId == SuperCatId && p.IsActive == true
                        && p.Quantity > 0 && p.IsDeleted == false
                        select new ProductListDTO
                        {
                            Brand = p.Brand
                        }).ToList();

            }
            return list;
        }

        public List<Product> GetAllLatestProducts()
        {
            var repository = new ProductRepository();

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                List<Product> data = new List<Product>();
                var dta = Context.Products.Where(f => f.IsDeleted == false && f.IsActive == true && f.Quantity > 0).OrderByDescending(f => f.CreatedOn).ToList();
                data = dta.ToList();
                return data;
            }

        }
        public dynamic getBestSoldProductsList()
        {
            List<Product> bestSoldOut = new List<Product>();
            try
            {
                using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
                {
                    var productsList = (from upt in context.UserProductTransactions
                                        group upt by upt.ProductId into g
                                        orderby g.Key descending
                                        select g
                                        ).ToList();

                    foreach (var list in productsList)
                    {
                        if (list.Count() > 50 && list.Key != 1367 && list.Key != 1811)
                        {
                            Product productData = context.Products.Where(x => x.IsSold == false && x.Quantity > 0 && x.IsActive == true && x.IsDeleted == false && x.ProductId == list.Key).FirstOrDefault();
                            if (productData != null)
                            {
                                bestSoldOut.Add(productData);
                            }
                        }
                    }
                    return bestSoldOut.Take(6).ToList();
                }
            }
            catch (Exception ex)
            {
                return bestSoldOut;
            }
        }
        public dynamic getCaronaProductsList()
        {
            try
            {
                using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
                {

                    List<Product> productData = context.Products.Where(x => x.IsSold == false && x.Quantity > 0 && x.IsActive == true && x.IsDeleted == false && (x.SubCategoryId == 7 || x.SubCategoryId == 8 || x.SubCategoryId == 9 || x.SubCategoryId == 23 || x.SubCategoryId == 25||x.SubCategoryId==212)).OrderByDescending(x=>x.ProductId).ToList();
                    return productData.Take(12).ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<Product> GetAllDiscountProductList()
        {

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                List<Product> data = Context.Products.Where(f => f.ProductDiscountPercentage > 0 && f.IsDeleted == false && f.Quantity > 0 && f.IsActive == true).OrderByDescending(f => f.CreatedOn).ToList();
                return data;
            }
        }
        public List<Product> GetAllMedicinesProductList()
        {

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                List<Product> data = Context.Products.Where(f => f.SubCategoryId == 203 && f.IsDeleted == false && f.Quantity > 0 && f.IsActive == true).OrderByDescending(f => f.CreatedOn).ToList();
                return data;
            }
        }
    }
    public class RelatedProductRepository : RepositoryBase<RelatedProduct>
    {
        public dynamic GetProdctDetailsByRelatedprodct(long RelatedPrdctId)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                var data = (from r in Context.RelatedProducts
                            where r.RelatedProductId == RelatedPrdctId
                            select new
                            {
                                Id = r.Id,
                                RelatedPrdctId = r.RelatedProductId,
                                Product = (from p in Context.Products
                                           where p.ProductId == r.ProductId
                                           select new
                                           {
                                               ProductId = p.ProductId,
                                               ProductName = p.ProductName
                                           })
                            }).ToList();
                return data.ToList();
            }
        }

        public IEnumerable<Object> GetImagesbyProductId(int ProductId)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> GetImg = (from img in Context.Products
                                              where img.ProductId == ProductId
                                              select new
                                              {
                                                  img,
                                                  Galleries = (from g in Context.ProductsGalleries
                                                               where g.ProductId == img.ProductId
                                                               select new
                                                               {
                                                                   g.LargeImgUrl,
                                                                   g.ImgUrl,
                                                               }),
                                              }).ToList();
                //var GetImg = Context.Products.Where(p => p.ProductId == ProductId);
                return GetImg.ToList();
            }
        }

    }

    public class SubProductRepository : RepositoryBase<SubProduct>
    {
    }

    public class ProductFeatureRepository : RepositoryBase<ProductFeature>
    {
        public List<ProductFeature> GetProductFeaturesToCompare()
        {
            var CompareItems = (List<UserProductTransaction>)BalUtility.GetSession(Shared.Sessions.CustomerCompareList) ??
                  new List<UserProductTransaction>();

            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                var items = (from a in Context.ProductFeatures
                             join b in CompareItems
                                 on a.ProductId equals b.ProductId
                             select new ProductFeature
                             {
                                 FeatureInfo = a.FeatureInfo,
                                 ProductFeatureId = a.ProductFeatureId,

                             }
                       ).ToList();
                return items;
            }
        }
    }

    public class ProductSpecificationRepository : RepositoryBase<ProductSpecification>
    {
    }
    public class ProductsGalleryRepository : RepositoryBase<ProductsGallery>
    {
    }

    public class UserProductTransactionRepository : RepositoryBase<UserProductTransaction>
    {
        public dynamic GetOrderDetls(int TransactionId)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                //  Context.Database.Connection.Open();
                var data = (
                from a in Context.UserProductTransactions
                where a.PaymentTransactionId == TransactionId
                select new
                {
                    Quantity = a.Quantity,
                    TransactionId = a.TransactionId,
                    User = (from ur in Context.Users
                            where ur.UserId == a.UserAddress.UserId
                            select new
                            {
                                UserId = ur.UserId,
                                Role = ur.Role,
                                FirstName = ur.FirstName,
                                LastName = ur.LastName,
                                MobileNo = ur.MobileNo,
                                RoleName = ur.Role.RoleName,
                                EmailId = ur.EmailId,
                                RoleDescription = ur.Role.RoleDescription
                            }),
                    Products = (from p in Context.Products
                                where p.ProductId == a.ProductId
                                select new
                                {
                                    ProductFeatures = p.ProductFeatures,
                                    ProductId = p.ProductId,
                                    ProductName = p.ProductName,
                                    ProductCost = p.ProductCost,
                                    ProductSpecifications = p.ProductSpecifications,
                                    ProductColor = a.Product.ProductColor,
                                    Occasion = a.Product.Occasion,
                                    ProductCode = a.Product.ProductCode,
                                    ProductsGalleries = p.ProductsGalleries,
                                }),
                    userProductTransactionSpecifications = (from c in Context.UserProductTransactionSpecifications
                                                            where c.TransactionId == a.TransactionId
                                                            select new
                                                            {
                                                                BillingAddressId = c.UserProductTransaction.BillingAddressId,
                                                                CurrencyCode = c.UserProductTransaction.PaymentTransaction.CurrencyCode,
                                                                CurrencySymbol = c.UserProductTransaction.PaymentTransaction.CurrencySymbol,
                                                                ProductSpecificationName = c.ProductSpecification.ProductSpecificationName,
                                                                ProductSpecificationId = c.ProductSpecificationId,
                                                                SpecificationValue = c.SpecificationValue
                                                            }),
                    ShipingAddress = (from ad in Context.UserAddresses
                                      where ad.UserAddressId == a.ShippingAddressId
                                      select new
                                      {
                                          StreetAddress1 = ad.StreetAddress1,
                                          StreetAddress2 = ad.StreetAddress2,
                                          StateName = ad.StateName,
                                          PinCode = ad.PinCode,
                                          LandMark = ad.LandMark,
                                          City = ad.City,
                                      }),
                    Country = (from c in Context.Countries
                               where c.CountryId == a.UserAddress1.CountryId
                               select new
                               {
                                   Country = c.CountryName
                               }),
                    BillingAddress = (from ad in Context.UserAddresses
                                      where ad.UserAddressId == a.BillingAddressId
                                      select new
                                      {
                                          StreetAddress1 = ad.StreetAddress1,
                                          StreetAddress2 = ad.StreetAddress2,
                                          StateName = ad.StateName,
                                          PinCode = ad.PinCode,
                                          LandMark = ad.LandMark,
                                          City = ad.City,
                                      }),
                    PaymentTransactionDetails = (from pt in Context.PaymentTransactions
                                                 where pt.PaymentTransactionId == a.PaymentTransactionId
                                                 select new
                                                 {
                                                     CurrencySymbol = pt.CurrencySymbol,
                                                     CreatedOn = pt.CreatedOn,
                                                     UpdatedOn = pt.UpdatedOn,
                                                     PaymentStatus = pt.PaymentStatus,
                                                     PaymentTransactionId = pt.PaymentTransactionId,
                                                     TxnAmount = pt.TxnAmount,
                                                     TxnRefNo = pt.TxnRefNo,
                                                     TxnStatus = pt.TxnStatus,
                                                     PGTxnId = pt.PGTxnId,
                                                     ServiceTax = pt.ServiceTax == null ? 0 : pt.ServiceTax,
                                                     ShippingCharges = pt.ServiceTax == null ? 0 : pt.ShippingCharges,
                                                     OtherCharges = pt.OtherCharges == null ? 0 : pt.ShippingCharges,
                                                     VAT = pt.VAT == null ? 0 : pt.VAT,
                                                     CurrencyValue = pt.CurrencyValue
                                                 })
                }).ToList();

                return data.ToList();
            }
        }

        public dynamic GetOrderDetails(int TransactionId)
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            List<UserProductTransaction> orderData = context.UserProductTransactions.Where(x => x.PaymentTransactionId == TransactionId).ToList();
            return orderData;
        }
    }

    public class TaxesConfigurationRepository : RepositoryBase<TaxesConfiguration>
    {

    }

    public class PaymentTransactionRepository : RepositoryBase<PaymentTransaction>
    {
        public PaymentTransaction MakePayment(ICollection<UserProductTransaction> data)
        {
            try
            {
                int? OfferProductId = null;
                if (HttpContext.Current.Session["OfferedProductID"] != null)
                {
                    OfferProductId = Convert.ToInt32(HttpContext.Current.Session["OfferedProductID"]);
                }

                long? freeProductId = null;
                foreach (var userProductTransaction in data)
                {
                    freeProductId = userProductTransaction.Product.Free_Product_ID;
                    userProductTransaction.Product = null;
                    if (userProductTransaction.UserProductTransactionSpecifications != null)
                        foreach (var item in userProductTransaction.UserProductTransactionSpecifications)
                            item.UserProductTransaction = null;
                }
                var calculations = BalUtility.GenerateOrderSummary("Pre-paid");
                var orderSummary = (Caluclations)BalUtility.GetSession(Shared.Sessions.ShippingInfo);

                PaymentTransaction payment = new PaymentTransaction()
                {
                    UserId = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin)).UserId,
                    PaymentStatus = (int)Utility.Shared.DelivarytStatus.Pending,
                    CurrencyCode = ((CustomCurrency)BalUtility.GetSession(Shared.Sessions.Currency)).ToCurrency,
                    CurrencySymbol = ((CustomCurrency)BalUtility.GetSession(Shared.Sessions.Currency)).Symbol,
                    CurrencyValue = ((CustomCurrency)BalUtility.GetSession(Shared.Sessions.Currency)).Value,
                    CreatedOn = DateTime.Now,
                    UserProductTransactions = data,
                    Free_Product_ID = freeProductId,
                    Offer_Product_ID = OfferProductId,
                    OtherCharges = calculations.OtherCharges,
                    ServiceTax = calculations.ServiceTax,
                    ShippingCharges = calculations.ShippingCharges,
                    VAT = calculations.VAT,
                    TxnAmount = calculations.TotalPriceAfterDeductions,
                    PaymentMode = "Net Banking/Debit/Credit Card"
                };
                var repository = new PaymentTransactionRepository();
                repository.Insert(payment);
                return payment;
            }
            catch (Exception ex)
            {
                // // Shared.Log.Error(ex);
                throw;
            }
        }

        public PaymentTransaction MakePayment(ICollection<UserProductTransaction> data, string PaymentMode, Tbl_Coupon_Info couponInfo)
        {
            try
            {
                long? freeProductId = null;

                int? OfferProductId = null;
                //if(HttpContext.Current.Session["PaymentTransId"] != null)
                //{

                //}
                if (HttpContext.Current.Session["OfferedProductID"] != null)
                {
                    OfferProductId = Convert.ToInt32(HttpContext.Current.Session["OfferedProductID"]);
                }
                foreach (var userProductTransaction in data)
                {

                    freeProductId = userProductTransaction.Product.Free_Product_ID;
                    userProductTransaction.User = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
                    //userProductTransaction.Product = null;
                    if (userProductTransaction.UserProductTransactionSpecifications != null)
                        foreach (var item in userProductTransaction.UserProductTransactionSpecifications)
                            item.UserProductTransaction = null;
                }
                var calculations = BalUtility.GenerateOrderSummary(PaymentMode);
                var orderSummary = (Caluclations)BalUtility.GetSession(Shared.Sessions.ShippingInfo);
                AddressRepository repo = new AddressRepository();
                UserAddress address = repo.UserAddress(((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin)).UserId);
                //if (data.All(i => i.Weight == null))
                //{
                    if (PaymentMode == "Cash On Delivery")
                    {

                        BalUtility.ClearSession(Shared.Sessions.Walletdebamounttt);
                        calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions - calculations.ShippingCharges;
                        if (calculations.TotalPriceAfterDeductions <= 2000 && calculations.TotalPriceAfterDeductions >= 1000)
                        {

                            calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousandcod"]);
                            calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions + calculations.ShippingCharges;
                        }
                        else if (calculations.TotalPriceAfterDeductions < 1000)
                        {

                            calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostbelowthousandcod"]);
                            calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions + calculations.ShippingCharges;
                        }
                        else if (calculations.TotalPriceAfterDeductions > 2000)
                        {

                            calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovetwothousandcod"]);
                            calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions + calculations.ShippingCharges;
                        }
                        else
                        {
                            calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostbelowthousandcod"]);
                            calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions + calculations.ShippingCharges;

                        }
                    }
                //}
                CustomCurrency currency = ((CustomCurrency)BalUtility.GetSession(Shared.Sessions.Currency));

                //PaymentTransaction payment = new PaymentTransaction()
                //{
                //    UserId = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin)).UserId,
                //    PaymentStatus = (int)Utility.Shared.DelivarytStatus.Pending,
                //    CurrencyCode = currency.ToCurrency,
                //    CurrencySymbol = currency.Symbol,
                //    CurrencyValue = currency.Value,
                //    CreatedOn = DateTime.Now,
                //    UserProductTransactions = data,
                //    Free_Product_ID = freeProductId,
                //    Offer_Product_ID = OfferProductId,
                //    OtherCharges = calculations.OtherCharges,
                //    ServiceTax = calculations.ServiceTax,
                //    ShippingCharges = calculations.ShippingCharges,
                //    VAT = calculations.VAT,
                //    TxnAmount = calculations.TotalPriceAfterDeductions,
                //    PaymentMode = PaymentMode
                //};


                PaymentTransaction paymentTxn = new PaymentTransaction();
                long userId = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin)).UserId;
                paymentTxn.AmountFromMyAccount = false;
                paymentTxn.Authorized = false;
                paymentTxn.Comments = null;
                paymentTxn.CourierName = null;
                paymentTxn.CreatedOn = DateTime.Now;
                paymentTxn.CurrencyCode = currency.ToCurrency;
                paymentTxn.CurrencySymbol = currency.Symbol;
                paymentTxn.CurrencyValue = currency.Value;
                paymentTxn.Delivered = false;
                paymentTxn.Dispatched = false;
                paymentTxn.Offer_Product_ID = OfferProductId;
                paymentTxn.Free_Product_ID = freeProductId;
                paymentTxn.OrderCurrentStatus = 0;
                paymentTxn.PaymentMode = PaymentMode;
                paymentTxn.PaymentStatus = (int)Utility.Shared.DelivarytStatus.Pending;
                paymentTxn.ShippingCharges = calculations.ShippingCharges;
                paymentTxn.ServiceTax = calculations.ServiceTax;
                paymentTxn.OtherCharges = calculations.OtherCharges;
                paymentTxn.TxnMessage = "Pending";
                paymentTxn.TxnStatus = "Pending";
                paymentTxn.UserId = userId;
                paymentTxn.VAT = calculations.VAT;
                if (BalUtility.GetSession(Shared.Sessions.Walletdebamounttt) != null)
                {
                    paymentTxn.PaymentMode = "wallet";
                }
                decimal? couponAmount = 0;
                if (couponInfo != null)
                {

                    paymentTxn.Has_Promo_Code = true;
                    paymentTxn.Promo_Code_ID = Convert.ToInt32(couponInfo.Coupon_Id);
                    if (couponInfo.Coupon_Percentage == 0 || string.IsNullOrEmpty(couponInfo.Coupon_Percentage.ToString()))
                    {
                        couponAmount = couponInfo.Coupon_Amount;
                    }
                    else
                    {
                        couponAmount = Math.Round((decimal)((couponInfo.Coupon_Percentage * (calculations.TotalPriceAfterDeductions - calculations.ShippingCharges)) / 100), 0);
                    }
                    paymentTxn.TxnAmount = calculations.TotalPriceAfterDeductions - couponAmount;
                    paymentTxn.Promo_Code_Amount = couponAmount;
                }
                else
                {
                    paymentTxn.TxnAmount = calculations.TotalPriceAfterDeductions;
                }

                using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
                {
                    context.PaymentTransactions.Add(paymentTxn);
                    int i = context.SaveChanges();

                    if (i == 1)
                    {
                        foreach (var userProductTransaction in data)
                        {
                            UserProductTransaction userproductTxn = new UserProductTransaction();
                            userproductTxn.ShippingAddressId = context.UserAddresses.Where(x => x.UserId == userId).OrderByDescending(q => q.UserAddressId).FirstOrDefault().UserAddressId;
                            userproductTxn.BillingAddressId = context.UserAddresses.Where(x => x.UserId == userId).OrderByDescending(q => q.UserAddressId).FirstOrDefault().UserAddressId;
                            userproductTxn.CreatedBy = userId;
                            userproductTxn.CreatedOn = DateTime.Now;
                            userproductTxn.CurrencyCode = currency.ToCurrency;
                            userproductTxn.CurrencySymbol = currency.Symbol;
                            userproductTxn.CurrencyValue = currency.Value;
                            userproductTxn.IsActive = true;
                            userproductTxn.IsDeleted = false;
                            userproductTxn.IsReplaced = false;
                            userproductTxn.OrdersReturnAction = null;
                            userproductTxn.OrdersReturnReason = null;
                            userproductTxn.PaymentTransactionId = paymentTxn.PaymentTransactionId;
                            userproductTxn.ProductCost = userProductTransaction.Product.ProductCost * userProductTransaction.Quantity;
                            userproductTxn.ProductDiscountCost = userProductTransaction.Product.ProductDiscountCost;
                            userproductTxn.ProductDiscountPercentage = userProductTransaction.Product.ProductDiscountPercentage;
                            userproductTxn.ProductId = userProductTransaction.Product.ProductId;
                            userproductTxn.Quantity = userProductTransaction.Quantity;
                            userproductTxn.ReplacementTransactionId = 0;
                            userproductTxn.Status = 0;
                            userproductTxn.SubProductId = null;
                            userproductTxn.UpdatedBy = userId;
                            userproductTxn.UpdatedOn = DateTime.Now;
                            userproductTxn.UserId = userId;

                            context.UserProductTransactions.Add(userproductTxn);
                            context.SaveChanges();
                        }
                    }
                }


                //var repository = new PaymentTransactionRepository();
                //repository.Insert(payment);
                return paymentTxn;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public PaymentTransaction MakePaymentFromAdmin(ICollection<UserProductTransaction> data)
        {
            try
            {
                long? freeProductId = null;

                int? OfferProductId = null;
                if (HttpContext.Current.Session["OfferedProductID"] != null)
                {
                    OfferProductId = Convert.ToInt32(HttpContext.Current.Session["OfferedProductID"]);
                }
                foreach (var userProductTransaction in data)
                {
                    freeProductId = userProductTransaction.Product.Free_Product_ID;
                    userProductTransaction.Product = null;
                    if (userProductTransaction.UserProductTransactionSpecifications != null)
                        foreach (var item in userProductTransaction.UserProductTransactionSpecifications)
                            item.UserProductTransaction = null;
                }


                PaymentTransaction payment = new PaymentTransaction()
                {
                    UserId = data.FirstOrDefault().UserId,
                    PaymentStatus = (int)Utility.Shared.DelivarytStatus.Pending,
                    CurrencyCode = data.FirstOrDefault().CurrencyCode,
                    CurrencySymbol = data.FirstOrDefault().CurrencySymbol,
                    CurrencyValue = data.FirstOrDefault().CurrencyValue,
                    CreatedOn = System.DateTime.Now,
                    Free_Product_ID = freeProductId,
                    Offer_Product_ID = OfferProductId,
                    UserProductTransactions = data,

                    TxnAmount = data.FirstOrDefault().ProductCost
                };
                var repository = new PaymentTransactionRepository();
                repository.Insert(payment);

                return payment;
            }
            catch (Exception ex)
            {
                // // Shared.Log.Error(ex);
                throw;
            }
        }

        public void ComitPayment(PaymentTransaction trans)
        {
            //int status = (int)Utility.Shared.DelivarytStatus.Success;
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                PaymentTransaction paymentData = (from a in Context.PaymentTransactions where a.PaymentTransactionId == trans.PaymentTransactionId select a).FirstOrDefault();
                paymentData.PaymentStatus = trans.PaymentStatus;//(int)Utility.Shared.DelivarytStatus.Success;
                paymentData.TxnRefNo = trans.TxnRefNo;
                paymentData.PGTxnId = trans.PGTxnId;
                paymentData.TxnAmount = trans.TxnAmount;
                paymentData.TxnMessage = trans.TxnMessage;
                paymentData.TxnStatus = trans.TxnStatus;
                paymentData.OrderCurrentStatus = trans.OrderCurrentStatus;
                paymentData.Authorized = trans.Authorized;
                paymentData.PGTxnId = trans.PGTxnId;
                paymentData.UpdatedOn = DateTime.Now;

                var repository2 = new UserProductTransactionRepository();
                int totalRecords;

                (from a in Context.PaymentTransactions
                 where a.PaymentTransactionId == trans.PaymentTransactionId
                 select a).ToList().ForEach(u => u.PaymentStatus = paymentData.PaymentStatus);


                var cartItems = repository2.FetchAllByPage(p => p.PaymentTransactionId, out totalRecords, 0, 0, (p => p.PaymentTransactionId == trans.PaymentTransactionId));
                var repository = new ProductRepository();
                Product product = null;

                foreach (var item in cartItems)
                {
                    if (item.ProductId != 0)
                    {
                        var data = repository2.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 0, (p => p.ProductId == item.ProductId && p.PaymentTransaction.PaymentStatus == 0));
                        var soldoutQty = data.Sum(p => p.Quantity);

                        product = repository.Single(p => p.ProductId == item.ProductId);

                        var availableQuantity = product.Quantity - soldoutQty;

                        if (availableQuantity == 0)
                        {

                            product.IsSold = true;
                            product.Quantity = 0;
                            repository.Update(product);
                            //Utility.MailMessage ms = new Utility.MailMessage();
                            //ms.Subject = "Product out of stock";
                            //ms.To = "Mukesh@healthurwealth.com";
                            //ms.Cc = "Orders@healthurwealth.com";
                            //string body = string.Empty;
                            //string htmlPagePath = Shared.GethtmlPage(Shared.ProductStatusForSendMail.Outofstock);
                            //using (StreamReader reader = new StreamReader(System.Web.HttpContext.Current.Server.MapPath(htmlPagePath)))
                            //{
                            //    body = reader.ReadToEnd();
                            //}

                            //body = body.Replace("##Pid##", product.ProductId.ToString());
                            //body = body.Replace("##Pname##", product.ProductName);
                            //body= body.Replace("##UnitPrice##", product.ProductCost.ToString());
                            //ms.Body = body;

                            //ms.IsBodyHtml = true;
                            //try
                            //{
                            //    ms.SendMail();
                            //    string Message = "Product with name "+product.ProductName+" and PID "+product.ProductId+" is Outofstock Please update as soon as the product is available.";
                            //    string Url = WebConfigurationManager.AppSettings["SmsUrl"].ToString();
                            //    string UserName = WebConfigurationManager.AppSettings["SmsId"].ToString();
                            //    string password = WebConfigurationManager.AppSettings["SmsPwd"].ToString();
                            //    string Status = Utility.MailMessage.SendSms(Url, UserName, password, +919246544001, Message, "N");
                            //    //TempData["Forgot"] = "Your Password sent to your EmailId";
                            //    using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
                            //    {
                            //        Tbl_Outofstock oos = new Tbl_Outofstock();
                            //        oos.Soldoutdate = DateTime.Now;
                            //        oos.Productid = product.ProductId;
                            //        context.Tbl_Outofstock.Add(oos);
                            //        context.SaveChanges();
                            //    }
                            //}
                            //catch (Exception ex)
                            //{
                            //    //TempData["Forgot"] = "Issue while Reset password, Please try later...";
                            //}
                        }

                    }
                }
                Context.SaveChanges();

            }
        }

        public string CourierName(long OrderID)
        {
            string courier = "";
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                courier = context.PaymentTransactions.Where(x => x.PaymentTransactionId == OrderID).First().CourierName;
            }
            return courier;
        }

        public dynamic Manifest(long OrderID)
        {
            PaymentTransaction payment = new PaymentTransaction();
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                payment = context.PaymentTransactions.Where(x => x.PaymentTransactionId == OrderID).First();
            }
            return payment;
        }

        public string MakeOrderStatusChange(int OrderId, string PgTxnId)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                PaymentTransaction txn = context.PaymentTransactions.Where(x => x.PaymentTransactionId == OrderId).FirstOrDefault();
                txn.TxnStatus = "SUCCESS";
                txn.TxnMessage = "Transaction Successful";
                txn.UpdatedOn = DateTime.Now;
                txn.Authorized = true;
                txn.OrderCurrentStatus = 6;
                txn.PGTxnId = PgTxnId;
                txn.TxnRefNo = PgTxnId;
                context.SaveChanges();
            }

            return "";
        }

        public CheckOutPaymentTransaction CheckPayment(List<UserProductTransaction> cartitems, string paymentMethod, Tbl_Coupon_Info couponInfo)
        {
            try
            {
                long? freeProductId = null;

                int? OfferProductId = null;
                if (HttpContext.Current.Session["OfferedProductID"] != null)
                {
                    OfferProductId = Convert.ToInt32(HttpContext.Current.Session["OfferedProductID"]);
                }
                foreach (var userProductTransaction in cartitems)
                {
                    freeProductId = userProductTransaction.Product.Free_Product_ID;
                    userProductTransaction.User = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin));
                    ////userProductTransaction.Product = null;
                    //if (userProductTransaction.UserProductTransactionSpecifications != null)
                    //    foreach (var item in userProductTransaction.UserProductTransactionSpecifications)
                    //  item.UserProductTransaction = null;
                }
                var calculations = BalUtility.GenerateOrderSummary(paymentMethod);
                var orderSummary = (Caluclations)BalUtility.GetSession(Shared.Sessions.ShippingInfo);

                if (paymentMethod == "Cash On Delivery")
                {
                    calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions - calculations.ShippingCharges;
                    if (calculations.TotalPriceAfterDeductions <= 2000 && calculations.TotalPriceAfterDeductions >= 1000)
                    {
                        calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovethousandcod"]);
                        calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions + calculations.ShippingCharges;
                    }
                    else if (calculations.TotalPriceAfterDeductions < 1000)
                    {
                        calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostbelowthousandcod"]);
                        calculations.TotalPriceAfterDeductions = calculations.TotalPriceAfterDeductions + calculations.ShippingCharges;
                    }
                    else
                    {
                        calculations.ShippingCharges = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ShippingCostabovetwothousandcod"]);
                    }
                }

                CustomCurrency currency = ((CustomCurrency)BalUtility.GetSession(Shared.Sessions.Currency));

                //PaymentTransaction payment = new PaymentTransaction()
                //{
                //    UserId = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin)).UserId,
                //    PaymentStatus = (int)Utility.Shared.DelivarytStatus.Pending,
                //    CurrencyCode = currency.ToCurrency,
                //    CurrencySymbol = currency.Symbol,
                //    CurrencyValue = currency.Value,
                //    CreatedOn = DateTime.Now,
                //    UserProductTransactions = data,
                //    Free_Product_ID = freeProductId,
                //    Offer_Product_ID = OfferProductId,
                //    OtherCharges = calculations.OtherCharges,
                //    ServiceTax = calculations.ServiceTax,
                //    ShippingCharges = calculations.ShippingCharges,
                //    VAT = calculations.VAT,
                //    TxnAmount = calculations.TotalPriceAfterDeductions,
                //    PaymentMode = PaymentMode
                //};


                CheckOutPaymentTransaction paymentTxn = new CheckOutPaymentTransaction();
                long userId = ((User)BalUtility.GetSession(Shared.Sessions.CustomerLogin)).UserId;
                paymentTxn.AmountFromMyAccount = false;
                paymentTxn.Authorized = false;
                paymentTxn.Comments = null;
                paymentTxn.CourierName = null;
                paymentTxn.CreatedOn = DateTime.Now;
                paymentTxn.CurrencyCode = currency.ToCurrency;
                paymentTxn.CurrencySymbol = currency.Symbol;
                paymentTxn.CurrencyValue = currency.Value;
                paymentTxn.Delivered = false;
                paymentTxn.Dispatched = false;
                paymentTxn.Offer_Product_ID = OfferProductId;
                paymentTxn.Free_Product_ID = freeProductId;
                paymentTxn.OrderCurrentStatus = (int)Utility.Shared.OrderStatus.Checkout;
                paymentTxn.PaymentMode = paymentMethod;
                paymentTxn.PaymentStatus = (int)Utility.Shared.DelivarytStatus.Checkout;
                paymentTxn.ShippingCharges = calculations.ShippingCharges;
                paymentTxn.ServiceTax = calculations.ServiceTax;
                paymentTxn.OtherCharges = calculations.OtherCharges;
                paymentTxn.TxnMessage = "Checkout";
                paymentTxn.TxnStatus = "Checkout";
                paymentTxn.UserId = userId;
                paymentTxn.VAT = calculations.VAT;

                decimal? couponAmount = 0;
                if (couponInfo != null)
                {

                    paymentTxn.Has_Promo_Code = true;
                    paymentTxn.Promo_Code_ID = Convert.ToInt32(couponInfo.Coupon_Id);
                    if (couponInfo.Coupon_Percentage == 0 || string.IsNullOrEmpty(couponInfo.Coupon_Percentage.ToString()))
                    {
                        couponAmount = couponInfo.Coupon_Amount;
                    }
                    else
                    {
                        couponAmount = Math.Round((decimal)((couponInfo.Coupon_Percentage * (calculations.TotalPriceAfterDeductions - calculations.ShippingCharges)) / 100), 0);
                    }
                    paymentTxn.TxnAmount = calculations.TotalPriceAfterDeductions - couponAmount;
                    paymentTxn.Promo_Code_Amount = couponAmount;
                }
                else
                {
                    paymentTxn.TxnAmount = calculations.TotalPriceAfterDeductions;
                }

                db_Zon_HuwEntities context = new db_Zon_HuwEntities();
                var address = context.UserAddresses.Where(x => x.UserId == userId).FirstOrDefault();
                if (address == null)
                {
                    UserAddress userAddress = new UserAddress();
                    userAddress.AddressTypeId = 2;
                    userAddress.CountryId = 1;
                    userAddress.City = string.Empty;
                    userAddress.LandMark = string.Empty;
                    userAddress.PinCode = string.Empty;
                    userAddress.IsActive = false;
                    userAddress.IsDeleted = false;
                    userAddress.CreatedOn = DateTime.Now;
                    userAddress.StateId = 8;
                    userAddress.StateName = context.States.Where(x => x.StateId == 8).FirstOrDefault().StateName;
                    userAddress.StreetAddress1 = string.Empty;
                    userAddress.StreetAddress2 = string.Empty;
                    userAddress.UpDatedOn = DateTime.Now;
                    userAddress.UserId = userId;
                    context.UserAddresses.Add(userAddress);
                }
                context.CheckOutPaymentTransactions.Add(paymentTxn);
                int i = context.SaveChanges();
                if (i != 0)
                {
                    foreach (var userProductTransaction in cartitems)
                    {
                        CheckOutUserProductTransaction userproductTxn = new CheckOutUserProductTransaction();
                        userproductTxn.ShippingAddressId = context.UserAddresses.Where(x => x.UserId == userId).FirstOrDefault().UserAddressId;
                        userproductTxn.BillingAddressId = context.UserAddresses.Where(x => x.UserId == userId).FirstOrDefault().UserAddressId;
                        userproductTxn.CreatedBy = userId;
                        userproductTxn.CreatedOn = DateTime.Now;
                        userproductTxn.CurrencyCode = currency.ToCurrency;
                        userproductTxn.CurrencySymbol = currency.Symbol;
                        userproductTxn.CurrencyValue = currency.Value;
                        userproductTxn.IsActive = true;
                        userproductTxn.IsDeleted = false;
                        userproductTxn.IsReplaced = false;
                        userproductTxn.OrdersReturnAction = null;
                        userproductTxn.OrdersReturnReason = null;
                        userproductTxn.PaymentTransactionId = paymentTxn.PaymentTransactionId;
                        userproductTxn.ProductCost = userProductTransaction.Product.ProductCost * userProductTransaction.Quantity;
                        userproductTxn.ProductDiscountCost = userProductTransaction.Product.ProductDiscountCost;
                        userproductTxn.ProductDiscountPercentage = userProductTransaction.Product.ProductDiscountPercentage;
                        userproductTxn.ProductId = userProductTransaction.Product.ProductId;
                        userproductTxn.Quantity = userProductTransaction.Quantity;
                        userproductTxn.ReplacementTransactionId = 0;
                        userproductTxn.Status = 0;
                        userproductTxn.SubProductId = null;
                        userproductTxn.UpdatedBy = userId;
                        userproductTxn.UpdatedOn = DateTime.Now;
                        userproductTxn.UserId = userId;

                        context.CheckOutUserProductTransactions.Add(userproductTxn);
                        context.SaveChanges();
                    }
                }


                //var repository = new PaymentTransactionRepository();
                //repository.Insert(payment);
                return paymentTxn;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public CheckOutPaymentTransaction updateCheckPayment(List<UserProductTransaction> cartitems, string paymentMethod, Tbl_Coupon_Info couponInfo, CheckOutPaymentTransaction checkOutPaymentTransaction)
        {
            //try
            //{
            var repository = new PaymentTransactionRepository();
            //List<CheckOutUserProductTransaction> checkOutUserProductTransactions = (List<CheckOutUserProductTransaction>)checkOutPaymentTransaction.CheckOutUserProductTransactions;
            int i = clearCheckPayment(checkOutPaymentTransaction);
            return repository.CheckPayment(cartitems, paymentMethod, couponInfo);
            //}
            //catch (Exception ex)
            //{
            //    throw;
            //}
        }
        public int clearCheckPayment(CheckOutPaymentTransaction checkOutPaymentTransaction)
        {
            db_Zon_HuwEntities context = new db_Zon_HuwEntities();
            List<CheckOutUserProductTransaction> checkOutUserProductTransactions = context.CheckOutUserProductTransactions.Where(x => x.PaymentTransactionId == checkOutPaymentTransaction.PaymentTransactionId).ToList();
            context.CheckOutUserProductTransactions.RemoveRange(checkOutUserProductTransactions);
            CheckOutPaymentTransaction checkOutPayment = context.CheckOutPaymentTransactions.Where(x => x.PaymentTransactionId == checkOutPaymentTransaction.PaymentTransactionId).FirstOrDefault();
            if (checkOutPayment != null) { 
            context.CheckOutPaymentTransactions.Remove(checkOutPayment);
            }
            return context.SaveChanges();
        }
    }

    public class BusinessTypeRepository : RepositoryBase<BusinessType>
    {
        public IEnumerable<Object> GetBusinessCatByGroup()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {

                IEnumerable<Object> data = (from a in Context.BusinessTypes
                                            select new
                                            {
                                                FeaturesCategories = (from c in Context.FeaturesCategories
                                                                      where c.BusinessId == a.BusinessId
                                                                      select new
                                                                      {
                                                                          FeaturesCategoryId = c.FeaturesCategoryId,
                                                                          FeaturesCategoryName = c.FeaturesCategoryName,

                                                                          FeaturesSubCategories = (from sc in Context.FeaturesSubCategories
                                                                                                   where sc.FeaturesCategoryId == c.FeaturesCategoryId
                                                                                                   select new
                                                                                                   {
                                                                                                       FeaturesSubCategoryId = sc.FeaturesSubCategoryId,
                                                                                                       FeaturesSubCategoryName = sc.FeaturesSubCategoryName,
                                                                                                       Count = (from p in Context.Products where p.IsSold == false && p.ProductFeatures.FirstOrDefault().FeaturesSubCategoryId == sc.FeaturesSubCategoryId select p.ProductFeatures.FirstOrDefault().FeaturesSubCategoryId).Count(),
                                                                                                   }),

                                                                      }),
                                                BusinessId = a.BusinessId,
                                                BusinessName = a.BusinessName,
                                            }).ToList();
                return data;
            }
        }
    }

    public class FeaturesCategoryRepository : RepositoryBase<FeaturesCategory>
    {
        public IEnumerable<Object> GetFeaturesCatByGroup()
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> data = (from a in Context.FeaturesCategories
                                            select new
                                            {
                                                FeaturesSubCategories = (from sc in Context.FeaturesSubCategories
                                                                         where sc.FeaturesCategoryId == a.FeaturesCategoryId
                                                                         select new
                                                                         {
                                                                             FeaturesSubCategoryId = sc.FeaturesSubCategoryId,
                                                                             SubCategoryName = sc.FeaturesSubCategoryName,
                                                                             Count = (from p in Context.Products where p.IsSold == false && p.SubCategoryId == sc.FeaturesSubCategoryId select p.SubCategoryId).Count(),
                                                                         }),
                                                FeaturesCategoryId = a.FeaturesCategoryId,
                                                FeaturesCategoryName = a.FeaturesCategoryName,
                                            }).ToList();
                return data;
            }
        }


        public IEnumerable<Object> GetFeaturesSubCatByFeaturesCatByGroup(int id)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {
                IEnumerable<Object> data = (from a in Context.FeaturesCategories
                                            where a.FeaturesCategoryId == id
                                            select new
                                            {
                                                FeaturesSubCategories = (from sc in Context.FeaturesSubCategories
                                                                         where sc.FeaturesCategoryId == a.FeaturesCategoryId
                                                                         select new
                                                                         {
                                                                             FeaturesSubCategoryId = sc.FeaturesSubCategoryId,
                                                                             FeaturesSubCategoryName = sc.FeaturesSubCategoryName,
                                                                             Count = (from p in Context.Products where p.IsSold == false && p.ProductFeatures.FirstOrDefault().FeaturesSubCategoryId == sc.FeaturesSubCategoryId select p.ProductFeatures.FirstOrDefault().FeaturesSubCategoryId).Count(),
                                                                         }),
                                                FeaturesCategoryId = a.FeaturesCategoryId,
                                                FeaturesCategoryName = a.FeaturesCategoryName,
                                            }).ToList();
                return data;
            }
        }

    }
    public class FeaturesSubCategoryRepository : RepositoryBase<FeaturesSubCategory>
    {
    }

    public class ProductInventoryRepository : RepositoryBase<ProductInventory>
    {
        public void InsertPrdctInventory(List<ProductInventory> ProductInventoryList)
        {
            using (db_Zon_HuwEntities Context = new db_Zon_HuwEntities())
            {

                foreach (var item in ProductInventoryList)
                {
                    SubProduct dbSubProduct = new SubProduct();
                    if (item.SubProductId != 0)
                    {
                        dbSubProduct = (from a in Context.SubProducts where a.SubProductId == item.SubProductId select a).FirstOrDefault();
                    }

                    if (dbSubProduct.Quantity != item.SubProduct.Quantity)
                    {
                        var InvntryRepostry = new ProductInventoryRepository();
                        InvntryRepostry.Insert(ProductInventoryList);
                    }
                }
            }
        }
    }

    public class PinCodesInformationRepository : RepositoryBase<PinCodesInformation>
    {

    }
    public class ProductReviewsRepository : RepositoryBase<ProductReview>
    {

    }

    public class PinCodeInfoRepository : RepositoryBase<PincodeInfo>
    {

    }

    public class CommentRepository : RepositoryBase<Tbl_OrderComments>
    {

        public long OrderComment(int OrderID, string Comment, int p)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                try
                {
                    Tbl_OrderComments commentData = new Tbl_OrderComments();
                    commentData.Comment = Comment;
                    commentData.Comment_Date = DateTime.Now;
                    commentData.Order_Id = OrderID;
                    commentData.Status = true;
                    commentData.Commented_By = p;

                    context.Tbl_OrderComments.Add(commentData);
                    context.SaveChanges();
                    return commentData.Comment_ID;
                }
                catch (Exception ex)
                {
                    return 0;
                }
            }
        }

        public List<Tbl_OrderComments> GetOrderComments(int trnsId)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                List<Tbl_OrderComments> commentsList = context.Tbl_OrderComments.Where(x => x.Order_Id == trnsId).ToList();
                return commentsList;
            }
        }

    }
    public class PrescriptionRepository : RepositoryBase<Tbl_Prescriptionorders>
    {
        public Tbl_Prescriptionorders Insertprescriptiondata(Tbl_Prescriptionorders prescriptionorders)
        {
            return Insert(prescriptionorders);
        }
        public Tbl_Prescriptionorders getprescriptiondata(long orderid)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                return context.Tbl_Prescriptionorders.Where(x => x.OrderId == orderid).FirstOrDefault();
            }
        }
        public List<Tbl_Prescriptionorders> Gettrackingorders(string Mobile)
        {
            using (db_Zon_HuwEntities context = new db_Zon_HuwEntities())
            {
                return context.Tbl_Prescriptionorders.Where(x => x.Mobile == Mobile).ToList();
            }
        }
    }
    public class Diagnosticrepository:RepositoryBase<Tbl_Diagnostictests>
    {
        public List<Tbl_Diagnostictests> Gettests()
        {
            return Get().Where(x => x.IsActive == true).ToList();
        }
    }
    public class Productadditionalrepository : RepositoryBase<Tbl_AdditionalInfo>
    {
        
    }


}




