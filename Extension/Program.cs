using CrudApp.Extensions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseCrudApp(); 
app.Run();
