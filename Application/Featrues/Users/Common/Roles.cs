namespace Application.Featrues.Users.Common;

// الأدوار المعتمدة في النظام (تُحدد في الباك إند فقط ولا تأتي من الـ request)
public static class Roles
{
    public const string Citizen = "Citizen";
    public const string Driver = "Driver";
    public const string Admin = "Admin";
}
