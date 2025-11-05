using BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Mvc;
using Utility;

namespace HealthUrWealth.APIController
{
    public class HomeAPIController : ApiController
    {
        string ApiUrl = System.Configuration.ConfigurationManager.AppSettings["ApiUrl"];
        string ImgUrl = System.Configuration.ConfigurationManager.AppSettings["ImgUrl"];
        ProductRepository repository = new ProductRepository();
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SearchAutoCompletList")]
        public HttpResponseMessage SearchAutoCompletList(string searchText)
        {
            int totalRecords;
            List<Product> searchProducts = repository.FetchAllByPage(p => p.ProductId, out totalRecords, 0, 0,
                                                        (p => p.IsSold == false &&
                                                         p.IsActive && p.IsDeleted == false && (p.ProductCode == searchText || p.ProductName.Contains(searchText) || (p.ProductName.Replace(" ", "")).Contains(searchText))), null, "").Distinct().ToList();

            StringBuilder strResult = new StringBuilder();
            strResult.Append(@"<p>");
            foreach (var item in searchProducts)
            {
                strResult.Append(@"<p id='searchresults'>
<span class='category'>" + item.SubCategory.CategoryName + @"</span>
<a href='" + ApiUrl + "/product/" + item.ProductName.Replace(" ","-") + @"/" + item.ProductId + @"'>
<span class='brand'>" + item.Brand + @"</span>
<img style='height:30px;width:40px;' alt=" + item.ProductName + " src=" + item.ProductImgUrl.Replace("~", ImgUrl) + @">
<span class='searchheading' onClick='NavigateToDetails(" + item.ProductId + ");'>" + item.SubCategory.SubCategoryName + " / " + item.ProductName + @"</span>
<span></span>
</a>
");
            }
            strResult.Append(@"</p>");

            return Request.CreateResponse(HttpStatusCode.OK, strResult);
        }
    }
}
