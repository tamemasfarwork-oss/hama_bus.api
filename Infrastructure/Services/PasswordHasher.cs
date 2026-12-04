using System.Security.Cryptography;
using Application.IServices;

namespace Infrastructure.Services;

// تشفير كلمات المرور بخوارزمية PBKDF2 مع Salt عشوائي لكل مستخدم
public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;        // حجم الـ Salt بالبايت
    private const int HashSize = 32;        // حجم الناتج بالبايت
    private const int Iterations = 100_000; // عدد مرات التكرار

    public string Hash(string password)
    {
        // توليد Salt عشوائي
        var salt = RandomNumberGenerator.GetBytes(SaltSize);

        // اشتقاق الهاش من كلمة المرور والـ Salt
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        // نخزن الصيغة: iterations.salt.hash
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string hash)
    {
        // تفكيك النص المخزّن إلى أجزائه
        var parts = hash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations))
            return false;

        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);

        // إعادة حساب الهاش بنفس الـ Salt
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

        // مقارنة آمنة ضد هجمات التوقيت
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
