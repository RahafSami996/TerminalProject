using CRMTerminalApp.Application.Abstraction.IRepository;
using CRMTerminalApp.Application.Abstraction.IServices;
using CRMTerminalApp.Application.Services;
using CRMTerminalApp.Domain.CRMTerminalApp.Domain;
using CRMTerminalApp.Infrastructure;
using CRMTerminalApp.Infrastructure.CRMTerminalApp.Infrastructure;
using CRMTerminalApp.Infrastructure.Repository;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using TerminalApp.Application.Abstraction.IRepository;
using TerminalApp.Application.Command;
using TerminalApp.Application.Infstru.InterfacesServices;
using TerminalApp.Application.Services;
using TerminalApp.Domain.TerminalApp.Domain;
using TerminalApp.Domain.TerminalApp.Domain.Entites;
using TerminalApp.Infrastructure.Repository;


var builder = WebApplication.CreateBuilder(args);

// ======================================
// 🟢 1. إعداد قاعدة البيانات
// ======================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var connectionStringCRM = builder.Configuration.GetConnectionString("CRMConnection");

// 1. Terminal DBContext (DB First)
builder.Services.AddDbContext<TerminalDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Identity DbContext (مستقل)
builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseSqlServer(connectionString));

//CRM DBContext 

// 1. CRM Terminal DBContext (DB First)
builder.Services.AddDbContext<CRMTerminalDbContext>(options =>
    options.UseSqlServer(connectionString));


// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<IdentityDbContext>()
    .AddDefaultTokenProviders();

// ======================================
// 🟢 2. تسجيل الخدمات (Dependency Injection)
// ======================================
builder.Services.AddScoped<ITerminalRepository, TerminalRepository>();
builder.Services.AddScoped<ITerminaService, TerminalService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<ITransactionsRepository, TransactionRepository>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<ITerminalCRMServices,TerminalCRMServices>();
builder.Services.AddScoped<ITerminalCRMRepository,TerminalCRMRepository>();
builder.Services.AddScoped<ITicketServices,TicketServices>();
builder.Services.AddScoped<ITicketRepostory,TicketRepository>();




// ======================================
// 🟢 3. إعداد CORS
// ======================================
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4300") // رابط الـ Angular
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ======================================
// 🟢 4. إعداد JWT Authentication
// ======================================
//var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Secret"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"])),
        ClockSkew = TimeSpan.Zero // تعطيل فارق الوقت الافتراضي (5 دقائق)
    };
});


// 1) إنشاء Logger الرئيسي للتطبيق باستخدام Serilog
//    هذا Logger سيستخدم لجميع الـ Logs في المشروع
Log.Logger = new LoggerConfiguration()

    // 2) قراءة الإعدادات من ملف appsettings.json أو أي مصدر Configuration
    //    يسمح لك بتغيير مستوى الـ Log أو الـ Sinks دون تعديل الكود
    .ReadFrom.Configuration(builder.Configuration)

    // 3) إضافة Context تلقائي لكل Log
    //    مثل RequestId، ThreadId، اسم المستخدم، إلخ
    .Enrich.FromLogContext()

    // 4) تسجيل كل Log في نافذة الـ Console أثناء التشغيل
    //    مفيد لمراقبة التطبيق أثناء التطوير
    .WriteTo.Console()

    // 5) تسجيل كل Log في ملف نصي داخل مجلد "logs"
    //    يتم إنشاء ملف جديد كل يوم باستخدام RollingInterval.Day
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)

    // 6) إنشاء الـ Logger النهائي بعد ضبط كل الإعدادات
    .CreateLogger();


builder.Host.UseSerilog();   // <<< important

// تسجيل جميع Handlers في Application Layer
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));

builder.Services.AddScoped<ISeriLogRepository, SeriLogRepository>();



// ======================================
// 🟢 5. إضافة الـ Controllers و Swagger
// ======================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ======================================
// 🟢 6. بناء التطبيق
// ======================================
var app = builder.Build();

// ======================================
// 🟢 7. إعداد الـ Middleware بالترتيب الصحيح
// ======================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// الترتيب الصحيح مهم جدًا 👇
app.UseRouting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.UseSerilogRequestLogging(); // Logs requests automatically

app.MapControllers();

// في حال عندك واجهة Angular تستضيفها من نفس السيرفر:
app.UseDefaultFiles();
app.UseStaticFiles();

// (اختياري) لدعم SPA:
app.MapFallbackToFile("index.html");

// ======================================
// 🟢 8. تشغيل التطبيق
// ======================================
app.Run();
