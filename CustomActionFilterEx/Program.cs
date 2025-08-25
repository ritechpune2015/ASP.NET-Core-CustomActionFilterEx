using CustomActionFilterEx.CustFilters;
using CustomActionFilterEx.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(opt => {
	opt.Filters.Add(new ActionLogFilter());
});

builder.Services.AddDbContextPool<CompanyContext>(
	opt=>opt.UseSqlServer(builder.Configuration.GetConnectionString("scon")));

var app = builder.Build();
app.MapDefaultControllerRoute();
app.Run();
