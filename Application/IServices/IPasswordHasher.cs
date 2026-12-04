namespace Application.IServices;

// واجهة تشفير كلمات المرور: التنفيذ الفعلي موجود في Infrastructure
public interface IPasswordHasher
{
    // تحويل كلمة المرور إلى نص مشفّر لتخزينه في الداتا بيس
    string Hash(string password);

    // مقارنة كلمة المرور المدخلة مع النص المشفّر المخزّن
    bool Verify(string password, string hash);
}
