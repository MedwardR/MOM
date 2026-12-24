using System.ComponentModel.DataAnnotations;
using DataCommon.Enums;
using DataCommon.Models.Abstractions;

namespace DataCommon.Models;

public class User : AuditableEntity
{
	public int Id { get; set; }

	[Required] public required string Username { get; set; }
	[Required] public required string PasswordHash { get; set; }
	public UserRole Role { get; set; }
	public bool IsLoggedIn { get; set; }

	public User()
	{
		IsLoggedIn = false;
	}
}
