using ChatTgSosat.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowFrontend");
app.MapOpenApi();
app.UseSwagger();
app.UseRouting();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "Это ваггер детка";
    options.HeadContent = "Какой-то хед контент";
});
app.MapControllers();
app.MapHub<SignalRClass>("/chatHub");

app.Run();
