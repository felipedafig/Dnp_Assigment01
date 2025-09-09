namespace Models;
public class User
{

    public int UserId { get; set; }
    public String username { get; set; }
    public String password { get; set; }

    public User(int Id, String username, string password)
    {
        this.UserId = UserId;
        this.username = username;
        this.password = password;
    }

}