//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Hall_Schedule.Data;
//var builder = WebApplication.CreateBuilder(args);
//var connectionString = builder.Configuration.GetConnectionString("ApplicstionDbContextConnection") ?? throw new InvalidOperationException("Connection string 'ApplicstionDbContextConnection' not found.");;

//builder.Services.AddDbContext<ApplicstionDbContext>(options => options.UseSqlServer(connectionString));

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicstionDbContext>();

//// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();


//app.Run();


using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Hall_Schedule.Data;
using Hall_Schedule.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ApplicstionDbContextConnection") ?? throw new InvalidOperationException("Connection string 'ApplicstionDbContextConnection' not found.");
builder.Services.AddDbContext<ApplicstionDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>() // أضف هذه السطر لدعم الأدوار
    .AddEntityFrameworkStores<ApplicstionDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});
builder.Services.AddScoped<GeneticAlgorithmService>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// إنشاء الأدوار ومستخدم "سوبر يوزر" عند بدء التشغيل
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // إنشاء الأدوار إذا لم تكن موجودة
    string[] roleNames = { "اداري", "عضو هيئة تدريس", "سوبر يوزر" };
    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // إنشاء مستخدم "سوبر يوزر" إذا لم يكن موجودًا
    string superUserEmail = "superuser1@example.com"; // البريد الإلكتروني لسوبر يوزر
    string superUserPassword = "SuperUser@1234"; // كلمة مرور قوية

    var superUser = await userManager.FindByEmailAsync(superUserEmail);
    if (superUser == null)
    {
        superUser = new IdentityUser
        {
            UserName = superUserEmail,
            Email = superUserEmail,
            EmailConfirmed = true // تأكيد البريد الإلكتروني تلقائيًا
        };

        var result = await userManager.CreateAsync(superUser, superUserPassword);
        if (result.Succeeded)
        {
            // تعيين دور "سوبر يوزر" للمستخدم
            await userManager.AddToRoleAsync(superUser, "سوبر يوزر");
        }
    }
}

app.MapRazorPages();

app.MapControllerRoute(
    name: "login",
    pattern: "/",
    defaults: new { area = "Identity", page = "/Account/Login" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Facility_info}/{action=Index1}/{id?}");

app.Run();

//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Hall_Schedule.Data;

//var builder = WebApplication.CreateBuilder(args);

//var connectionString = builder.Configuration.GetConnectionString("ApplicstionDbContextConnection") ?? throw new InvalidOperationException("Connection string 'ApplicstionDbContextConnection' not found.");

//builder.Services.AddDbContext<ApplicstionDbContext>(options =>
//    options.UseSqlServer(connectionString));

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
//    .AddRoles<IdentityRole>() // أضف هذه السطر لدعم الأدوار
//    .AddEntityFrameworkStores<ApplicstionDbContext>();

//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.LoginPath = "/Identity/Account/Login";
//    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
//});

//builder.Services.AddControllersWithViews();
//builder.Services.AddRazorPages();

//var app = builder.Build();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();

//// إنشاء الأدوار عند بدء التشغيل
//using (var scope = app.Services.CreateScope())
//{
//    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//    string[] roleNames = { "اداري", "عضو هيئة تدريس" };
//    foreach (var roleName in roleNames)
//    {
//        var roleExist = await roleManager.RoleExistsAsync(roleName);
//        if (!roleExist)
//        {
//            await roleManager.CreateAsync(new IdentityRole(roleName));
//        }
//    }
//}

//app.MapRazorPages();

//app.MapControllerRoute(
//    name: "login",
//    pattern: "/",
//    defaults: new { area = "Identity", page = "/Account/Login" });

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

//app.Run();
