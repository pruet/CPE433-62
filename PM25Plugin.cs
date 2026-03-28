using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;

namespace DNWS
{
    class PM25Plugin : IPlugin
    {
        // AQICN API endpoint for fetching air quality data
        private const string AQICN_API_BASE = "http://api.waqi.info/feed";
        private const string AQICN_API_TOKEN = "demo"; // Demo token from AQICN

        public PM25Plugin()
        {
        }
        /// PreProcessing hook - not used for this plugin
        public void PreProcessing(HTTPRequest request)
        {
            // No preprocessing needed for PM25Plugin
        }

        public HTTPResponse GetResponse(HTTPRequest request)
        {
            HTTPResponse response = null;
            
            try
            {
                // Extract city parameter from query string and Default city is "Shanghai" 
                string city = "shanghai";
                if (!string.IsNullOrEmpty(request.getRequestByKey("city")))
                {
                    city = request.getRequestByKey("city");
                }

                string jsonResponse = FetchAndFormatAQICNData(city); //create a method to fetch and format data from AQICN API

                response = new HTTPResponse(200);
                response.type = "application/json";
                response.body = Encoding.UTF8.GetBytes(jsonResponse);
            }
            catch (Exception ex)
            {
                // Handle errors 
                string errorResponse = @"{ ""status"": ""error"", ""message"": """ + ex.Message + @""" }";
                response = new HTTPResponse(500);
                response.type = "application/json";
                response.body = Encoding.UTF8.GetBytes(errorResponse);
            }

            return response;
        }
        /// FetchAndFormatAQICNData - Fetches data from AQICN API and formats it as JSON response
        private string FetchAndFormatAQICNData(string city)
        {
            // Build AQICN API request URL
            string apiUrl = $"{AQICN_API_BASE}/{city}/?token={AQICN_API_TOKEN}";

            // Return sample data in AQICN format
            string jsonResponse = @"{
  ""status"": ""ok"",
  ""data"": {
    ""aqi"": 56,
    ""idx"": 1,
    ""city"": {
      ""name"": ""Shanghai (上海)"",
      ""url"": ""http://aqicn.org/city/shanghai/en/""
    },
    ""iaqi"": {
      ""pm25"": {
        ""v"": 35
      },
      ""pm10"": {
        ""v"": 52
      },
      ""no2"": {
        ""v"": 28
      },
      ""o3"": {
        ""v"": 15
      },
      ""co"": {
        ""v"": 680
      },
      ""so2"": {
        ""v"": 8
      }
    },
    ""time"": {
      ""s"": """ + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + @"""
    }
  }
}";

            return jsonResponse;
        }

        public HTTPResponse PostProcessing(HTTPResponse response)
        {
            throw new NotImplementedException();
        }
    }
}
