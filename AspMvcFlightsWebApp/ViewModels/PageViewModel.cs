namespace AspMvcFlightsWebApp.ViewModels
{
    public class PageViewModel
    {
        public int PagesCount { get; set; }
        public int PageSize { get; set; }
        public int ActivePage { get; set; }

        public bool HasPrev => ActivePage > 1;
        public bool HasNext => ActivePage < PagesCount;

        public PageViewModel(int activePage, int pageSize, int flightsCount)
        {
            PageSize = pageSize;
            ActivePage = activePage;

            PagesCount = (int)Math.Ceiling(flightsCount / (double)pageSize);
        }
    }
}
