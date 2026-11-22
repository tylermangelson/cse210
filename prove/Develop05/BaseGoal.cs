class BaseGoal
{
    private string _name;
    private string _description;
    private int _points;
    private bool _status; //needs to be written
    private string _goalType; //needs to be written

    // public BaseGoal(string name, string description, int points, bool status, string goalType)
    // {
    //     _name = name;
    //     _description = description;
    //     _points = points;
    //     _status = status;
    //     _goalType = goalType;
    // }
    
    // public BaseGoal()
    // {
    //     GetGoalName();
    //     GetGoalDescription();
    //     GetGoalPoints();
    //     GetGoalStatus();
    //     GetGoalType();
    // }

    public void GetGoalName()
    {
        Console.Write("Goal name: ");
        _name = Console.ReadLine();
    }

    public void GetGoalDescription()
    {
        Console.Write("Goal description: ");
        _description = Console.ReadLine();
    }

    public void GetGoalPoints()
    {
        Console.Write("Goal points: ");
        _points = int.Parse(Console.ReadLine());
    }

    
    
    
    public void GetGoalStatus()
    {
        
    }

    public void GetGoalType()
    {
        
    }

    public void LoadGoal()
    {
        Console.Clear();
        Console.WriteLine(_name);
        Console.WriteLine($"Points: {_points}");
        Console.WriteLine(_description);
    }

   
    

}