using System;
using System.Net;
using System.Text;

namespace MyHttpServer;

internal class Server
{
    private const int _PORT = 8082;
    private const string _HOST = "localhost";
    static async Task Main(string[] args)
    {
        try
        {
            HttpListener server = new HttpListener();
            server.Prefixes.Add($"http://{_HOST}:{_PORT}/");
            server.Start();
            Console.WriteLine($"Server has been started on port {_PORT}");
            while (true)
            {
                HttpListenerContext ctx = await server.GetContextAsync();
                HttpListenerRequest request = ctx.Request;
                HttpListenerResponse response = ctx.Response;
                if(request.HttpMethod=="GET")
                {
                    string path = request.Url.AbsolutePath.Trim('/');
                    if(path==String.Empty)
                    {
                        path = "index.html";
                    }

                    string fullPath = Path.Combine("www", path);
                    Console.WriteLine(fullPath);
                    Console.WriteLine(Path.GetExtension(fullPath));
                    string contentType = GetTypeContent(Path.GetExtension(fullPath));
                   
                    if (File.Exists(fullPath) && contentType!=String.Empty)
                    {
                        Console.WriteLine(contentType);
                        byte[] content = File.ReadAllBytes(fullPath);
                        response.ContentLength64 = content.Length;
                        response.ContentType = contentType;
                        await response.OutputStream.WriteAsync(content, 0, content.Length);
                    }
                    else
                    {
                        response.StatusCode = 404;
                    }
                }
                else
                {
                    response.StatusCode = 404;
                }

                response.OutputStream.Close();
                response.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: "+ex.Message);
        }
    }

    static string GetTypeContent(string ext)
    {
        switch (ext){
            case ".css":
                return "text/css";
            case ".png":
                return "image/png";
            case ".html":
                return "text/html";
            default:
                return String.Empty;
        }
    }
}