using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using StoreApp.Models;
using System.Text;

namespace StoreApp.InfraStructure.TagHelpers
{
    [HtmlTargetElement("div", Attributes = "page-model")]
    public class PageLinkTagHelper : TagHelper
    {
        private readonly IUrlHelperFactory _urlHelperFactory;

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; }

        public Pagination PageModel { get; set; }
        public string PageAction { get; set; }

        public bool PageClassEnabled { get; set; }
        public string PageClass { get; set; }
        public string PageClassNormal { get; set; }
        public string PageClassSelected { get; set; }

        public PageLinkTagHelper(IUrlHelperFactory urlHelperFactory)
        {
            _urlHelperFactory = urlHelperFactory;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            if (PageModel == null)
                return;

            IUrlHelper urlHelper = _urlHelperFactory.GetUrlHelper(ViewContext);

            // Dış div’i koru — mevcut class'ları silme
            output.TagName = "div";
            string existingClasses = output.Attributes["class"]?.Value?.ToString() ?? "";
            output.Attributes.SetAttribute("class", existingClasses);

            StringBuilder sb = new StringBuilder();

            for (int page = 1; page <= PageModel.TotalPages; page++)
            {
                TagBuilder tag = new TagBuilder("a");
                tag.Attributes["href"] = urlHelper.Action(PageAction, new { pageNumber = page });
                tag.InnerHtml.Append(page.ToString());

                if (PageClassEnabled)
                {
                    tag.AddCssClass(PageClass); // btn
                    tag.AddCssClass(page == PageModel.CurrentPage ? PageClassSelected : PageClassNormal);
                }

                sb.AppendLine(tag.ToHtmlString());
            }

            output.Content.SetHtmlContent(sb.ToString());
        }
    }

    public static class TagBuilderExtensions
    {
        public static string ToHtmlString(this TagBuilder tag)
        {
            using var writer = new System.IO.StringWriter();
            tag.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);
            return writer.ToString();
        }
    }
}
