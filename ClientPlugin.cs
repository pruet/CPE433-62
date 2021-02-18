using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DNWS
{
  class ClientPlugin : IPlugin
  {
    public ClientPlugin()
    {
      
    }

    public void PreProcessing(HTTPRequest request)
    {
      
    }
    public HTTPResponse GetResponse(HTTPRequest request)
    {
      HTTPResponse response = null;
      StringBuilder sb = new StringBuilder();

      String[] client = Regex.Split(request.getPropertyByKey("RemoteEndPoint"), ":"); //split IP:Port to array 0 -> IP, 1 -> Port
      sb.Append("<html><body>");
      sb.Append("Client IP: " + client[0].ToString() + "<br /><br />");
      sb.Append("Client Port: " + client[1].ToString() + "<br /><br />");
      //get porperty from HTTPRequest.cs
      sb.Append("Browser Information: " + request.getPropertyByKey("user-agent").ToString() + "<br /><br />"); 
      sb.Append("Accept Language: " + request.getPropertyByKey("accept-language").ToString() + "<br /><br />");
      sb.Append("Accept Encoding: " + request.getPropertyByKey("accept-encoding").ToString() + "<br /><br />");
      sb.Append("</body></html>");
      response = new HTTPResponse(200);
      response.body = Encoding.UTF8.GetBytes(sb.ToString());
      return response;
    }

    public HTTPResponse PostProcessing(HTTPResponse response)
    {
      throw new NotImplementedException();
    }
  }
}