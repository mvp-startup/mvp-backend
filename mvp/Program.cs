using mvp.Configurations;
using mvp.Services.Interface;
using mvp.Services;
using mvp.Utilities.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddMiddlewareServices();

builder.Services.AddSwaggerDocumentation("MVP Backend API", "v1");

builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

app.UseApplicationMiddleware();

app.UseSwaggerDocumentation();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
