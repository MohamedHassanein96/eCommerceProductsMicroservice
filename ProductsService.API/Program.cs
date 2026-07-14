using BusinessLogicLayer;
using DataAccessLayer;
using ProductsService.API.ApiEndpoints;
using ProductsService.API.Middlewares;
using RabbitMQ.Client;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDataAccessLayer(builder.Configuration);

builder.Services.AddBusinessLogicLayer();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();  //???

builder.Services.ConfigureHttpJsonOptions(opt =>
{
    opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

//add swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//cors 
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:4200")
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});


builder.Services.AddSingleton<IConnection>(sp =>
{
    var factory = new ConnectionFactory()
    {
        HostName = builder.Configuration["RabbitMQ_HostName"]!,
        UserName = builder.Configuration["RabbitMQ_UserName"]!,
        Password = builder.Configuration["RabbitMQ_Password"]!,
        Port = int.Parse(builder.Configuration["RabbitMQ_Port"]!)
    };

    return factory.CreateConnectionAsync().GetAwaiter().GetResult();

});


var app = builder.Build();




app.UseExceptionHandlingMiddleware();
app.UseRouting();

app.UseCors();

app.UseSwagger();
app.UseSwaggerUI();


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.MapProductApiEndpoints();


app.Run();
