using IronXL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data
{
    public class ExcelService
    {
        public static List<string> GetRange(string range, string filename)
        {
            var list = new List<string>();
            try
            {
                //var workBook = WorkBook.Load($"{Environment.CurrentDirectory}\\{filename}");

                var lines = File.ReadAllLines(filename);
                foreach (var line in lines)
                {
                    //var value = line.Trim()
                    //          .Replace('\t', ',')
                    //          .Replace(' ', ',')
                    //          .Split(',')[1].Trim();


                    list.Add(line);
                }

                //var workBook = WorkBook.Load($"{filename}");
                //var workSheet = workBook.WorkSheets.First();
                //foreach (var cell in workSheet[range])
                //{
                //    if (string.IsNullOrEmpty(cell.StringValue))
                //        break;

                //    list.Add(cell.StringValue);
                //}

                //workBook.Close();
            }
            catch(Exception e)
            {

            }
             
            return list;
        }
    }
}
