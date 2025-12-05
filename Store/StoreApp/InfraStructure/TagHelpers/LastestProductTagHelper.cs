using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Services.Concrete;

namespace StoreApp.InfraStructure.TagHelpers
{
    [HtmlTargetElement("div", Attributes = "products")]
    public class LastestProductTagHelper : TagHelper
    {
        private readonly IServiceManager _servicManager;

        [HtmlAttributeName("number")]
        public int Number { get; set; }

        public LastestProductTagHelper(IServiceManager servicManager)
        {
            _servicManager = servicManager;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // ORİJİNAL <div> KORUNUYOR
            output.TagName = "div";

            // "products" attribute remove (yoksa HTML invalid)
            output.Attributes.RemoveAll("products");

            TagBuilder div = new TagBuilder("div");
            div.Attributes.Add("class", "my-3");

            // BAŞLIK
            TagBuilder h6 = new TagBuilder("h6");
            h6.Attributes.Add("class", "lead d-flex align-items-center gap-2");

            TagBuilder icon = new TagBuilder("i");
            icon.Attributes.Add("class", "fa fa-box text-secondary");

            h6.InnerHtml.AppendHtml(icon);
            h6.InnerHtml.AppendHtml(" Latest Products");

            // UL -> Bootstrap list-group
            TagBuilder ul = new TagBuilder("ul");
            ul.AddCssClass("list-group list-group-flush");

            var products = _servicManager.ProductService.GetLastestProduct(Number, false);

            foreach (var prd in products)
            {
                // LI -> list-group-item
                TagBuilder li = new TagBuilder("li");
                li.AddCssClass("list-group-item p-2 bg-light");

                // A etiketi -> tam Bootstrap uyumlu
                TagBuilder a = new TagBuilder("a");
                a.AddCssClass("text-decoration-none text-primary");
                a.Attributes.Add("href", $"/product/get/{prd.ProductId}");
                a.InnerHtml.AppendHtml(prd.ProductName);

                li.InnerHtml.AppendHtml(a);
                ul.InnerHtml.AppendHtml(li);
            }

            div.InnerHtml.AppendHtml(h6);
            div.InnerHtml.AppendHtml(ul);

            output.Content.AppendHtml(div);
        }


    }
}
