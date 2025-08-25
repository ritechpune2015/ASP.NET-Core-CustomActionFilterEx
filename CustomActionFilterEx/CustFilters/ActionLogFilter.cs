using CustomActionFilterEx.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CustomActionFilterEx.CustFilters
{
	public class ActionLogFilter:ActionFilterAttribute
	{
		
		
		public override void OnActionExecuting(ActionExecutingContext context)
		{
			CompanyContext _companyContext =context.HttpContext.RequestServices.GetRequiredService<CompanyContext>(); 


			ActionLog rec = new ActionLog();
			rec.ActionLogDate =DateTime.Now;
			rec.ControllerName = context.RouteData.Values["controller"].ToString();
			rec.ActionName = context.RouteData.Values["action"].ToString();
			_companyContext.ActionLogs.Add(rec);
			_companyContext.SaveChanges();
		}
	}
}
