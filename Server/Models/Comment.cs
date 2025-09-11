namespace Models;
public class Comment
{

    public int Id { get; set; }
    public string Body { get; set; }
    public int UserId { get; set; }

    public Comment(int Id, string Body, int UserId)
    {
        this.Id = Id;
        this.Body = Body;
        this.UserId = UserId;
    }
}