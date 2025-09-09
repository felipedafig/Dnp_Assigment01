namespace Models;
public class Comments
{

    public int Id { get; set; }
    public string Body { get; set; }
    public int UserId { get; set; }

    public Comments(int Id, string Body, int UserId)
    {
        this.Id = Id;
        this.Body = Body;
        this.UserId = UserId;
    }
}