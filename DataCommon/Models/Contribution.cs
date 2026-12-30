using System.ComponentModel.DataAnnotations.Schema;
using DataCommon.Enums;
using DataCommon.Models.Abstractions;

namespace DataCommon.Models;

public class Contribution : AuditableEntity
{
	public long Id { get; set; }
	public long HouseholdId { get; set; }

	public decimal Amount { get; set; }
	public string? CheckNumber { get; set; }
	public ContributionType Type { get; set; }
	public int AccountId { get; set; }

	[ForeignKey(nameof(HouseholdId))] public virtual required Household Household { get; set; }
	[ForeignKey(nameof(AccountId))] public virtual required ContributionAccount Account { get; set; }

	public string FormattedAmount => Amount.ToString("C");
}
