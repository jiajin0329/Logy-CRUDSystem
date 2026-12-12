using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Application.Todos;
using Logy.CRUDSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"「{value}」不是有效的{field}。");
    messages.SetValueIsInvalidAccessor(value => $"「{value}」不是有效的值。");
    messages.SetValueMustNotBeNullAccessor(_ => "請選擇有效的值。");
});
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICrudService<TodoDto, CreateTodoDto, UpdateTodoDto>, TodoService>();

var app = builder.Build();

app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todo}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
