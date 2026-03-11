namespace EtfSA.Security.Models.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EtfSA.Investors.Models.Models;

public class InvestorCommunicationPreference
{
  [Key]
  public int InvestorCommunicationPreferenceId { get; set; }

  public int InvestorId { get; set; }

  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  public int CommunicationPreferenceTypeId { get; set; }
}
