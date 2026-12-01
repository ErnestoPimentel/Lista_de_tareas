namespace TaskManager.Web.Models.Dashboard;

public sealed class DashboardSummaryModel
{
    public int TotalTasks { get; set; }
    public int PendingTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int OverdueTasks { get; set; }

    public double CompletionPercentage => TotalTasks == 0 ? 
        0 :
        Math.Round((double)CompletedTasks / TotalTasks * 100, 1);
}
