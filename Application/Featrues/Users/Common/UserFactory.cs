using Application.IServices;
using Domin.Entities;

namespace Application.Featrues.Users.Common;

// بناء كائن المستخدم من بيانات التسجيل المشتركة (مكان واحد بدل التكرار في كل Handler)
public static class UserFactory
{
    public static User Create(IUserRegistration data, IPasswordHasher hasher, string role) => new()
    {
        FullName = data.FullName.Trim(),
        DateOfBirth = data.DateOfBirth,
        Gmail = data.Gmail.Trim(),
        Username = data.Username.Trim(),
        PhoneNumber = data.PhoneNumber.Trim(),
        PasswordHash = hasher.Hash(data.Password), // لا نخزن كلمة المرور الأصلية أبداً
        Role = role                                 // الدور يحدده الباك إند فقط
    };
}
