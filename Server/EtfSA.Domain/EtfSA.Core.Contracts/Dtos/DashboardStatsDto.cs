namespace EtfSA.Core.Contracts.Dtos;

public class DashboardStatsDto
{
  public int PendingDocuments { get; set; }
  public int PendingBankingAuth { get; set; }
  public int PendingChanges { get; set; }
  public int TotalInvestors { get; set; }
  public int ActiveInvestors { get; set; }
  public int RecentRegistrations { get; set; }
}
