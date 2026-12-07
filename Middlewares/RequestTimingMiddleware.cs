using Microsoft.AspNetCore.Http.Extensions;
using System.Diagnostics;

namespace MVC_Session01.Middlewares
{
    public class RequestTimingMiddleware
    {
        private RequestDelegate _next; 
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task  InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            Console.WriteLine($"Start {context.Request.GetDisplayUrl()}");
            await  _next(context);

            sw.Stop();
            Console.WriteLine($"end {context.Request.GetDisplayUrl()}");

            Console.WriteLine(sw.ElapsedMilliseconds);


        }
    }
}
