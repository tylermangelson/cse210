using System.ComponentModel.DataAnnotations;

public class Comment

{
    public string _comment;
    public string _commenter;

    public Comment(string commenter, string comment)
    {
        _comment = comment;
        _commenter = commenter;
    }

    public void DisplayComment()
    {
        Console.WriteLine($"{_commenter}: \"{_comment}\"");
    }
}