using AspMvcFlightsWebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AspMvcFlightsWebApp.TagHelpers
{
    public class PageLinkTagHelper : TagHelper
    {
        //public 
        public PageViewModel ViewModel { get; set; }

        public string Action { get; set; }
        public SortState Current { get; set; }
        public int Airline { get; set; }
        public int Airport { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; } = null!;
        IUrlHelperFactory urlHelperFactory;
        public PageLinkTagHelper(IUrlHelperFactory urlHelperFactory)
        {
            this.urlHelperFactory = urlHelperFactory;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            IUrlHelper urlHelper = urlHelperFactory.GetUrlHelper(ViewContext);

            output.TagName = "nav";

            TagBuilder ulBuilder = new("ul");
            ulBuilder.AddCssClass("pagination");

            var prev = ItemCreate(ViewModel.ActivePage - 1, "Previous", urlHelper);
            prev.AddCssClass(ViewModel.HasPrev ? "" : "disabled");

            ulBuilder.InnerHtml.AppendHtml(prev);

            for (int p = 1; p <= ViewModel.PagesCount; p++)
                ulBuilder.InnerHtml.AppendHtml(ItemCreate(p, p.ToString(), urlHelper));

            var next = ItemCreate(ViewModel.ActivePage + 1, "Next", urlHelper);
            next.AddCssClass(ViewModel.HasNext ? "" : "disabled");

            ulBuilder.InnerHtml.AppendHtml(next);

            output.Content.AppendHtml(ulBuilder);
        }

        TagBuilder ItemCreate(int number, string title, IUrlHelper helper)
        {
            TagBuilder liBuilder = new("li");
            liBuilder.AddCssClass("page-item");
            liBuilder.AddCssClass(ViewModel.ActivePage == number ? "active" : "");

            TagBuilder aBuilder = new("a");
            aBuilder.InnerHtml.Append(title);
            aBuilder.AddCssClass("page-link");

            aBuilder.Attributes.Add("href", helper.Action(Action,
                                    new
                                    {
                                        property = Current,
                                        airline = Airline,
                                        airport = Airport,
                                        page = number,
                                        pageSize = ViewModel.PageSize
                                    }));
            
            liBuilder.InnerHtml.AppendHtml(aBuilder);
            return liBuilder;

        }

    }
}
