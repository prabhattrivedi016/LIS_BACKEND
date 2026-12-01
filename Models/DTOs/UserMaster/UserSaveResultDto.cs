namespace LisBackend.Models.DTOs.UserMaster;

/// <summary>Outcome codes returned by dbo.usp_CreateUpdateUserMaster (column "Result").</summary>
public enum UserSaveStatus
{
    Created = 1,
    Updated = 2,
    NotFound = -1,
    DuplicateUserName = -2,
    InvalidLoginType = -3,
    PasswordRequired = -4,
    UnknownCenter = -5,
    InvalidGender = -6
}

/// <summary>Row returned by dbo.usp_CreateUpdateUserMaster: Result, UserId.</summary>
public class UserSaveResultDto
{
    public UserSaveStatus Result { get; set; }
    public int UserId { get; set; }
}
