using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ClassSchedule.TagHelpers
{
    [HtmlTargetElement("my-link-button")]
    public class MyLinkButtonTagHelper : TagHelper
    {
        public string? Action { get; set; }
        public string? Controller { get; set; }
        public string? Id { get; set; }
        
        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; }

        private LinkGenerator _linkGenerator;

        public MyLinkButtonTagHelper(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            string action = Action ??
                ViewContext.RouteData.Values["action"]?.ToString() ?? "";

            string controller = Controller ??
                ViewContext.RouteData.Values["controller"]?.ToString() ?? "";

            var id = new { id = Id };

            string url = _linkGenerator.GetPathByAction(action, controller, id) ?? "";

            string css;
            if (ViewContext.RouteData.Values["id"] != null &&
                ViewContext.RouteData.Values["id"]?.ToString() == Id &&
                action == "Index")
            {
                css = "btn btn-dark";
            } else
            {
                css = "btn btn-outline-dark";
            }

            output.BuildLink(url, css);
        }
    }
}
