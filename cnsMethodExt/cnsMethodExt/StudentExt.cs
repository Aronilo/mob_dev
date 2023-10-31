static class StudentExt
{   
    public static void hello()
    {
        Console.WriteLine("Hello");
            
    }

    public static string get_FullName(this Student v)
    {
        return $"{v.Surname} {v.Name}";
    }
}
