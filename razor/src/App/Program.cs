var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AppSettings>(builder.Configuration);
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<ITime, TimeService>();
var app = builder.Build();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

public class AppSettings
{
    public Message Message { get; set; } = new Message();
}

public class Message
{
    public string En { get; set; } = "";
    public string De { get; set; } = "";
}