namespace Application.Featrues.Users.Common;

// البيانات المشتركة بين كل أنواع التسجيل (مواطن / سائق / أدمن)
public interface IUserRegistration
{
    string FullName { get; }
    DateOnly DateOfBirth { get; }
    string Gmail { get; }
    string Username { get; }
    string PhoneNumber { get; }
    string Password { get; }
}
