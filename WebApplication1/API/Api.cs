using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace PIZZAGRILL_WEB.API
{
    public class Api
    {
        public HttpClient Conectarse()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:48321")
            };
            return client;
        }
    }
}
