namespace CustomActionFilterEx.Models
{
	public class ActionLog
	{
		public Int64 ActionLogID { get; set; }
		public DateTime ActionLogDate { get; set; }
		public string ControllerName { get; set; }
		public string ActionName { get; set; }
	}
}
