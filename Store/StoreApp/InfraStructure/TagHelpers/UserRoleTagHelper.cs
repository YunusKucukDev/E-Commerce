using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Threading.Tasks;

namespace StoreApp.InfraStructure.TagHelpers
{
    [HtmlTargetElement("td", Attributes = "user-role")]
    public class UserRoleTagHelper : TagHelper
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        [HtmlAttributeName("user-name")]
        public string? UserName { get; set; }

        public UserRoleTagHelper(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            if (string.IsNullOrEmpty(UserName))
            {
                output.Content.SetHtmlContent("<span class='text-danger'>UserName empty</span>");
                return;
            }

            var user = await _userManager.FindByNameAsync(UserName);
            if (user == null)
            {
                output.Content.SetHtmlContent("<span class='text-danger'>User not found</span>");
                return;
            }

            // Kullanıcının rollerini tek seferde al (performanslı!)
            var userRoles = await _userManager.GetRolesAsync(user);

            TagBuilder ul = new TagBuilder("ul");

            foreach (var role in userRoles)
            {
                TagBuilder li = new TagBuilder("li");
                li.InnerHtml.Append(role);
                ul.InnerHtml.AppendHtml(li);
            }

            output.Content.SetHtmlContent(ul);
        }
    }
}
