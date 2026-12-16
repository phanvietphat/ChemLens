namespace ChemLens.Shared;

public static class Roles
{
    public const string Guest = "Guest";
    public const string Student = "Student";
    public const string Teacher = "Teacher";
    public const string Admin = "Admin";

    public static readonly string[] All = [Guest, Student, Teacher, Admin];
}
