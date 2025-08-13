namespace SpaceSlot.Application.DTO;

public class UserCreate(string email, string username)
{
  public string Email { get; set; } = email;
  public string Username { get; set; } = username;
}