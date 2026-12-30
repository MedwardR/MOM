using System.ComponentModel.DataAnnotations;
using DataCommon.Models.Abstractions;

namespace DataCommon.Models;

public class ContributionAccount : AuditableEntity
{
	public int Id { get; set; }
	[Required] public required string Name { get; set; }

	public override string ToString() => Name;
}
