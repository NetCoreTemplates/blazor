[assembly: HostingStartup(typeof(MyApp.AppHost))]

namespace MyApp;

public class AppHost() : AppHostBase("MyApp"), IHostingStartup
{
    public void Configure(IWebHostBuilder builder) => builder
        .ConfigureServices((context, services) =>
        {
            // Configure ASP.NET Core IOC Dependencies
        });

    // Configure your AppHost with the necessary configuration and dependencies your App needs
    public override void Configure()
    {
        SetConfig(new HostConfig {
        });
    }

    // TODO: Replace with your own License Key. FREE Individual or OSS License available from: https://servicestack.net/free
    public static void RegisterKey() =>
        ServiceStack.Licensing.RegisterLicense("OSS BSD-3-Clause 2027 https://github.com/ServiceStack/ServiceStack grD8v0jjGY6WK73ab1VQnF6LEQRhfsqUUc+KcR2AXxMhOzLtIHkPqNWN0zss3FUKbuQ+9cPrY8QzA0lHNAzwL9izxfwP8xKhxGb/UENQI7cptBdqSs3IIa1wezUiOVlQUJChYqsl2BVxlzQxGv4bh1PSq72dQA6EopjWSNPa6xQ=");
}
