using System.Text;
using mvp.Middleware.Common;
using mvp.Utilities;

namespace mvp.Middleware;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        // Log request
        await LogRequestAsync(context);

        // Capture response
        var originalResponseBodyStream = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            
            // Log response
            await LogResponseAsync(context, responseBodyStream, stopwatch.ElapsedMilliseconds);

            // Copy response back to original stream
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalResponseBodyStream);
        }
    }

    private async Task LogRequestAsync(HttpContext context)
    {
        var request = context.Request;
        
        var logMessage = new LogMessage("Information", "HTTP Request")
        {
            Category = "RequestResponseLogging",
            TraceId = context.TraceIdentifier
        };

        logMessage.AddProperty("Method", request.Method);
        logMessage.AddProperty("Path", request.Path.Value ?? "");
        logMessage.AddProperty("QueryString", request.QueryString.Value ?? "");
        logMessage.AddProperty("ContentType", request.ContentType ?? "");
        logMessage.AddProperty("ContentLength", request.ContentLength);
        logMessage.AddProperty("UserAgent", request.Headers.UserAgent.ToString());
        logMessage.AddProperty("RemoteIP", context.Connection.RemoteIpAddress?.ToString() ?? "");

        // Log request body for POST/PUT/PATCH requests
        if (HttpMethods.IsPost(request.Method) || 
            HttpMethods.IsPut(request.Method) || 
            HttpMethods.IsPatch(request.Method))
        {
            if (request.ContentLength > 0 && request.ContentLength < 10000) // Only log small bodies
            {
                request.EnableBuffering();
                var buffer = new byte[Convert.ToInt32(request.ContentLength)];
                await request.Body.ReadExactlyAsync(buffer, 0, buffer.Length);
                var bodyText = Encoding.UTF8.GetString(buffer);
                request.Body.Position = 0;
                
                logMessage.AddProperty("RequestBody", bodyText);
            }
        }

        ApplicationLog.LogStructured(_logger, logMessage);
    }

    private async Task LogResponseAsync(HttpContext context, MemoryStream responseBodyStream, long elapsedMilliseconds)
    {
        var response = context.Response;
        
        var logMessage = new LogMessage("Information", "HTTP Response")
        {
            Category = "RequestResponseLogging",
            TraceId = context.TraceIdentifier
        };

        logMessage.AddProperty("StatusCode", response.StatusCode);
        logMessage.AddProperty("ContentType", response.ContentType ?? "");
        logMessage.AddProperty("ContentLength", response.ContentLength);
        logMessage.AddProperty("ElapsedMilliseconds", elapsedMilliseconds);

        // Log response body for errors or small responses
        if (response.StatusCode >= 400 || responseBodyStream.Length < 10000)
        {
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
            logMessage.AddProperty("ResponseBody", responseBody);
        }

        ApplicationLog.LogStructured(_logger, logMessage);
    }
}