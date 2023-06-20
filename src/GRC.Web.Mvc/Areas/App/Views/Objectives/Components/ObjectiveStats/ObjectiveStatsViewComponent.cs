using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using Newtonsoft.Json;
using System.Data;
using GRC.ObjectiveManagement;

namespace GRC.Web.Areas.App.Views.Objectives.Components.ObjectiveStats
{
    public class ObjectiveStatsViewComponent : GRCViewComponent
    {
        private readonly IObjectivesAppService _objectivesAppService;
        

        public ObjectiveStatsViewComponent(IObjectivesAppService objectivesAppService)
        {
            _objectivesAppService = objectivesAppService;


        }
        public async Task<IViewComponentResult> InvokeAsync(DateTime? startDate, DateTime? endDate)
        {



            IEnumerable<dynamic> ByObjectiveDepartmentCount = await _objectivesAppService.ByObjectiveDepartmentCount();

            if (ByObjectiveDepartmentCount.Count() != 0)
            {
                ViewBag.ByObjectiveDepartmentCountField = JsonConvert.SerializeObject(ByObjectiveDepartmentCount.Select(c => c.DisplayName).ToArray());
                ViewBag.ByObjectiveDepartmentCount = JsonConvert.SerializeObject(ByObjectiveDepartmentCount.Select(c => c.Series).ToArray());
               

			}

			IEnumerable<dynamic> ByObjectiveLevelCount = await _objectivesAppService.ByObjectiveLevelCount();

            if (ByObjectiveLevelCount.Count() != 0)
            {
                ViewBag.ByObjectiveLevelCountField = JsonConvert.SerializeObject(ByObjectiveLevelCount.Select(c => c.LevelName).ToArray());
                ViewBag.ByObjectiveLevelCount = JsonConvert.SerializeObject(ByObjectiveLevelCount.Select(c => c.Series).ToArray());

               

			}

			// var Quarter = DateTime.Now.


			return await Task.FromResult((IViewComponentResult)View());
        }
        public static object[] ApexDataYTD(dynamic chartdata, string Key)
        {

            object[] array = new object[chartdata.Count];
            int k = 0;
            foreach (var item in chartdata)
            {
                foreach (var itm in item)
                {
                    if (itm.Key == Key)
                    {
                        array[k] = itm.Value;
                        k++;
                    }

                }
            }

            return array;
        }

        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count+1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count-1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count-1];

                int k = -1;
                foreach(var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }
                   
                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
        }


        public static object[] ChartData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count+1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {
                    
                        array1[k] = item.Key ;
                   
                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {
                   
                        array1[k] = item.Value;
                    
                    k++;

                }
                array[j] =(array1);
                j++;

            }



            return array;
        }

		public static object[] ConvertYTD(dynamic data)
		{

			IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
			object[] array = new object[anonymousDictionary.Count - 1];
			int k = -1;

			foreach (var item in anonymousDictionary)
			{
				if (k != -1)
				{
					array[k] = item.Key;
				}
				// array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

				k++;
			}
			return array;
		}

		public static object[] Convert(dynamic data)
		{

			IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
			object[] array = new object[anonymousDictionary.Count];
			int k = 0;

			foreach (var item in anonymousDictionary)
			{
				array[k] = item.Key;

				k++;
			}
			return array;
		}
		//public static DataTable Convert(dynamic data)
		//{
		//    IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
		//    DataTable dt = new DataTable();
		//    foreach (var item in anonymousDictionary)
		//    { 
		//      dt.Columns.Add(item.Key=="1"? "Internal Audit" : item.Key == "2" ? "Operational Audit" : item.Key == "3" ? "Financial Audit" : item.Key == "4" ? "Supply Chain Audit" : item.Key == "5" ? "Customer Audit" : item.Key == "6"? "External Audit":item.Key, typeof(string));

		//    }

		//    for (int i = 0; i < data.Count; i++)
		//    {
		//        object[] array = new object[dt.Columns.Count];

		//        int j = 0;
		//        foreach (var item in data[i])
		//        {
		//            array[j] = item;
		//            j++;
		//        }
		//        dt.Rows.Add(array);

		//    }

		//    return dt;
		//}

	}
}


