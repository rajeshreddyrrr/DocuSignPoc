using DocuSignPoc.Models;
using DocuSignPoc.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DocuSignSettings>(builder.Configuration.GetSection("DocuSign"));
builder.Services.AddSingleton<DocuSignAuthService>();
builder.Services.AddSingleton<DocuSignService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
