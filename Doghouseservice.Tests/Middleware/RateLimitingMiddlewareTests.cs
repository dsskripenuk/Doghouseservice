using Doghouseservice.Middleware;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doghouseservice.Tests.Middleware
{
    public class RateLimitingMiddlewareTests
    {
        [Fact]
        public async Task AllowsRequests_WithinLimit()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var middleware = new RateLimitingMiddleware(async (innerContext) =>
            {
                await innerContext.Response.WriteAsync("OK");
            }, 5);

            await middleware.InvokeAsync(context);
            Assert.Equal(200, context.Response.StatusCode);
        }

        [Fact]
        public async Task BlocksRequests_WhenOverLimit()
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var middleware = new RateLimitingMiddleware(async (innerContext) =>
            {
                await innerContext.Response.WriteAsync("OK");
            }, 1);

            await middleware.InvokeAsync(context);
            var context2 = new DefaultHttpContext();
            context2.Response.Body = new MemoryStream();
            await middleware.InvokeAsync(context2);

            Assert.Equal(429, context2.Response.StatusCode);
        }
    }
}
