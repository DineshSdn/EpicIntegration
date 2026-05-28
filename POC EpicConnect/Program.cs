using POC_EpicConnect.Model;
using POC_EpicConnect.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<PatientService>();
builder.Services.AddScoped<Authentication>();
builder.Services.AddScoped<ConditionService>();

builder.Services.AddHttpClient(UrlConstant.EpicAPIClient, httpClient =>
{
    httpClient.Timeout = TimeSpan.FromSeconds(300);
    httpClient.BaseAddress = new Uri("https://fhir.epic.com/interconnect-fhir-oauth/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
});

// Use CORS
app.UseCors("AllowAllOrigins");

app.UseAuthorization();

app.MapControllers();

app.Run();
