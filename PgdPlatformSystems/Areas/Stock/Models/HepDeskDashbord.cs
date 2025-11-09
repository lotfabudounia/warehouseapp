using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace PgdPlatformSystems.Areas.Stock.Models
{
    public class HepDeskDashbord
    {


        public HepDeskDashbord()
        {
            PiechartOptions = new PiechartOptions();
            ColumnChartOptions = new ColumnChartOptions();
        }
        public PiechartOptions PiechartOptions { get; set; }
        public ColumnChartOptions ColumnChartOptions { get; set; }
    }
    public class PiechartOption
    {
        public int series { get; set; }
        public string labels { get; set; }
        public string colors { get; set; }
    }
    public class PiechartOptions
    {
        public PiechartOptions()
        {
            series = new List<int>();
            labels = new List<string>();
            chart = new chart() { width = 380, type = "pie", height = 380 };
            responsive = new List<responsive>();
            colors = new List<string>();
        }
        public List<int> series { get; set; }
        public List<string> labels { get; set; }
        public chart chart { get; set; }
        public List<responsive> responsive { get; set; }
        public List<string> colors { get; set; }
    }
    public class chart
    {
        public int height { get; set; }
        public int width { get; set; }
        public string type { get; set; }
    }
    public class responsive
    {
        public responsive()
        {
            breakpoint = 480;
            options = new options()
            {
                chart = new chart() { width = 200, type = "pie", height = 200 },
                legend = new legend() { position = "bottom" }

            };
        }

        public int breakpoint { get; set; }
        public options options { get; set; }
    }
    public class options
    {
        public chart chart { get; set; }
        public legend legend { get; set; }
    }
    public class legend
    {
        public string position { get; set; }
    }


    public class ColumnChartOption
    {

        public string seriesName { get; set; }
        public int seriesData { get; set; }

        public string Colorcode { get; set; }
        public string xaxiscategories { get; set; }

        public int PrisonId { get; set; }
        public int isfinished { get; set; }
    }
    public class ColumnChartOptions
    {
        public ColumnChartOptions()
        {
            series = new List<series>();
            //series.Add(new series { name = "Net Profit", data = new List<int> { 44, 55, 57, 56, 61, 58, 63, 60, 66 } });
            //series.Add(new series { name = "Revenue", data = new List<int> { 76, 85, 101, 98, 87, 105, 91, 114, 94 } });
            //series.Add(new series { name = "Free Cash Flow", data = new List<int> { 35, 41, 36, 26, 45, 48, 52, 53, 41 } });


            chart = new chart() { type = "bar", height = 350, width = 700 };

            plotOptions = new plotOptions();
            dataLabels = new dataLabels();
            dataLabels.enabled = true;

            stroke = new stroke();
            stroke.show = true;
            stroke.width = 2;
            stroke.colors.Add("transparent");


            xaxis = new xaxis();
            xaxis.categories = new List<string>();// { "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct" };
            yaxis = new yaxis();
            // yaxis.title.text = @"$ (thousands)";

            fill = new fill();
            fill.opacity = 1;
            colors = new List<string>();// { "#6993FF", "#1BC5BD" , "#FFA800" };

        }

        public List<series> series { get; set; }
        public chart chart { get; set; }
        public plotOptions plotOptions { get; set; }
        public dataLabels dataLabels { get; set; }
        public stroke stroke { get; set; }
        public xaxis xaxis { get; set; }
        public yaxis yaxis { get; set; }
        public fill fill { get; set; }
        public List<string> colors { get; set; }
    }

    public class series
    {
        public string name { get; set; }
        public List<int> data { get; set; }
    }

    public class plotOptions
    {
        public plotOptions()
        {
            bar = new bar();
            bar.columnWidth = "55%";
            bar.endingShape = "rounded";
            bar.horizontal = false;
        }
        public bar bar { get; set; }
    }


    public class bar
    {
        public bool horizontal { get; set; }
        public string columnWidth { get; set; }
        public string endingShape { get; set; }
    }
    public class dataLabels
    {
        public bool enabled { get; set; }
    }
    public class stroke
    {
        public stroke()
        {
            colors = new List<string>();
        }
        public bool show { get; set; }
        public int width { get; set; }
        public List<string> colors { get; set; }
    }
    public class xaxis
    {
        public List<string> categories { get; set; }


    }
    public class title
    {
        public string text { get; set; }
    }
    public class yaxis
    {
        public yaxis()
        {
            title = new title();

        }
        public title title { get; set; }
    }

    public class fill
    {
        public int opacity { get; set; }
    }
    public class y
    {
        delegate string formatter(string val);

        formatter _formatter = delegate (string val)
        {
            return "$ " + val + " thousands";
        };


    }
    public class tooltip
    {
        public y y { get; set; }
    }

}