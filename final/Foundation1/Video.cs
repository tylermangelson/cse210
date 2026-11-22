public class Video

{
    // title, author, length, comments
    public string _title;
    public string _author;
    public int _length;
    public List<Comment> _comments;

    public Video(string title, string author, int length, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }

    public void DisplayVideo()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length: {_length} seconds");

        Console.WriteLine($"Comments:");

        foreach (Comment comment in _comments)
        {
            comment.DisplayComment();
        }
    }

    public int CommentCount()
    {
        return _comments.Count;
    }
   
}