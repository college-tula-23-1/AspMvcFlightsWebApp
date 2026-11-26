using AspMvcFlightsWebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AspMvcFlightsWebApp.TagHelpers
{
    public class SortTagHelper : TagHelper
    {
        public string? Action { get; set; }
        public SortState Current { get; set; }
        public SortState Property { get; set; }

        public int Airline { get; set; }
        public int Airport { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; } = null!;

        IUrlHelperFactory urlHelperFactory;

        public SortTagHelper(IUrlHelperFactory urlHelperFactory)
        {
            this.urlHelperFactory = urlHelperFactory;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            IUrlHelper urlHelper = urlHelperFactory.GetUrlHelper(ViewContext);

            output.TagName = "a";

            string? url = urlHelper.Action(Action,
                new
                {
                    property = Property,
                    airline = Airline,
                    airport = Airport
                });

            output.Attributes.SetAttribute("href", url);
        }
    }
}

