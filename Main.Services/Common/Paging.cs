using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Main.Services.Common
{
    public class Paging
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public Paging(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

        }
        public class MainAppSettings
        {
            public string IsTest { get; set; }
            public string MobileTest { get; set; }
            public string ApiUrl { get; set; }

            public string UpdateHRVacation { get; set; }
            public string ByUser { get; set; }
        }
        public string Pagination(int total, int page, int Take, int offset, string area, string Controler, string View, string Params)
        {
            if (total > 0)
            {
                string c_url = _httpContextAccessor.HttpContext?.Request?.GetDisplayUrl().ToLower();
                //string s_url = c_url.IndexOf(area.ToLower()).ToString();
                string URL = c_url.Substring(0, c_url.IndexOf(Controler.ToLower()));
                double rowPerPage = Take;
                if (Convert.ToDouble(total) < Take)
                {
                    rowPerPage = Convert.ToDouble(total);
                }

                int totalPage = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(total) / rowPerPage));
                int current = page;
                int record = offset;
                int pageStart = Convert.ToInt32(Convert.ToDouble(current) - Convert.ToDouble(offset));
                int pageEnd = Convert.ToInt32(Convert.ToDouble(current) + Convert.ToDouble(offset));
                string numPage = "";
                if (totalPage < 1) return "";
                numPage += "<div class='d-flex justify-content-between align-items-centerflex-wrap'>";
                numPage += "<div class='d-flex flex-wrap py-2 mr-3'>";
                if (current < totalPage) numPage += "<a href='" + URL + Controler + View + "?Page=" + (page + 1) + Params + "'class='btn btn-icon btn-sm btn-light mr-2 my-1'><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>";
                //else numPage += "<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1'><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>";
                if (current > (offset + 1)) numPage += "<a href='#'  onclick='GetpagingData(" + (page - 1) + ");' class='btn btn-icon btn-sm border-0 btn-light mr-2 my-1'>...</a>";
                for (int i = 1; i <= totalPage; i++)
                {
                    if (pageStart <= i && pageEnd >= i)
                    {
                        if (i == current) numPage += "<a href='#' class='btn btn-icon btn-sm border-0 btn-light btn-hover-primary active mr-2 my-1'>" + i + "</a>";
                        else numPage += "<a href='#' onclick='GetpagingData(" + i + ");' class='btn btn-icon btn-sm border-0 btn-light mr-2 my-1'>" + i + "</a>";
                    }
                }
                if (totalPage > pageEnd)
                {
                    record = offset;
                    numPage += "<a href='#' onclick='GetpagingData(" + totalPage + ");' class='btn btn-icon btn-sm border-0 btn-light mr-2 my-1'>" + totalPage + "</a>";
                }
                if (current > 1) numPage += "<a href='#' onclick='GetpagingData(" + (page + 1) + ");' class='btn btn-icon btn-sm btn-light mr-2 my-1'><i class='ki ki-bold-double-arrow-next icon-xs'></i></a>";
                //else numPage += "<a class='btn btn-icon btn-sm btn-light mr-2 my-1'><i class='ki ki-bold-double-arrow-next icon-xs'></i></a>";
                numPage += "</div>";
                numPage += "</div>";
                return numPage;
            }
            else
            {
                return "لايوجد بيانات";
            }
        }
    }
}
