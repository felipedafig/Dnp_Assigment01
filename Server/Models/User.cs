namespace Models;
public class User
{

    public int Id { get; set; }
    public String Username { get; set; }
    public String Password { get; set; }

    public User(int Id, String username, string password)
    {
        this.Id = Id;
        this.Username = username;
        this.Password = password;
    }

}