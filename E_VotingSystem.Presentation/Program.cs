using Microsoft.EntityFrameworkCore;
using E_VotingSystem.Infrastructure;
using E_VotingSystem.Service.Interfaces;
using E_VotingSystem.Service.Implementations;
using E_VotingSystem.Infrastructure.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

//  Register IHttpContextAccessor for _Layout.cshtml
builder.Services.AddHttpContextAccessor();

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
});

// Add In-Memory Database
builder.Services.AddDbContext<VotingDbContext>(opt =>
    opt.UseInMemoryDatabase("VotingDB"));

// Register services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IVoteService, VoteService>();

var app = builder.Build();

// Use session middleware
app.UseSession();

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VotingDbContext>();

    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new User { Username = "admin", Password = "admin", Role = Role.Admin },
            new User { Username = "student1", Password = "pass", Role = Role.Student },
            new User { Username = "student2", Password = "pass", Role = Role.Student }
        );
        db.SaveChanges();
    }

    if (!db.Candidates.Any())
    {
        db.Candidates.AddRange(
            new Candidate { Id = 1, Name = "Tyler Rodriguez", Position = "President" },
            new Candidate { Id = 2, Name = "James Fronda", Position = "President" },
            new Candidate { Id = 3, Name = "DM Alcantara", Position = "Vice President" }
        );
        db.SaveChanges();
    }
}

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default route: opens Voting page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Voting}/{action=Index}/{id?}");


app.Run();
