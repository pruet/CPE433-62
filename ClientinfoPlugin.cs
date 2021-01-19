using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace DNWS
{
    class ClientInfo : IPlugin
    {
        protected static Dictionary<String, String> clientInfo = null;
        public void PreProcessing(HTTPRequest request)
        {
            if (clientInfo == null)
            {
                clientInfo = new Dictionary<String, String>();
                String[] endpointInfo = DotNetWebServer.GetClientSocket().RemoteEndPoint.ToString().Split(':');
                
                clientInfo["Client IP"] = endpointInfo[0];
                clientInfo["Client Port"] = endpointInfo[1];
                clientInfo["Browser Information"] = request.getPropertyByKey("User-Agent");
                clientInfo["Accept Language"] = request.getPropertyByKey("Accept-Language");
                clientInfo["Accept Encoding"] = request.getPropertyByKey("Accept-Encoding");
            }
        }
        
        public HTTPResponse PostProcessing(HTTPResponse response)
        {
            throw new NotImplementedException();
        }

        public HTTPResponse GetResponse(HTTPRequest request)
        {
            HTTPResponse response = null;
            StringBuilder sb = new StringBuilder();
            sb.Append("<html><body>");
            foreach (KeyValuePair<String, String> entry in clientInfo)
            {
                sb.Append("<p>" + entry.Key + ": " + entry.Value + "</p>");
            }
            sb.Append("</body></html>");
            response = new HTTPResponse(200);
            response.body = Encoding.UTF8.GetBytes(sb.ToString());
            return response;
        }
    }
}