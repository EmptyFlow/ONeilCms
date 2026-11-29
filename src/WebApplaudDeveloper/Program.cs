using System.Reflection;
using WebApplaudDeveloper;
using WebApplaudDeveloper.ApplicationApis;

Version? version = Assembly.GetEntryAssembly()?.GetName().Version;
string? fileVersion = version is not null ? $"{version.Major}.{version.Minor}.{version.Build}" : "";

if (await ConsoleCommandsHandler.Handle(fileVersion)) return;
if (!GlobalConfig.IsCorrectPaths()) return;

var builder = WebApplication.CreateBuilder([]);

builder.Services.ConfigureHttpJsonOptions(options => {
	options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();

var app = builder.Build();

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();

app.UseResponseCaching();
app.UseRouting();

app.Urls.Add("http://localhost:8181");

await AppApis.Initialize(app, 8181);

FolderApi.RegisterRoutes(app, [GlobalConfig.DataPath]);
AppApis.RegisterRoutes(app);

app.Run();


