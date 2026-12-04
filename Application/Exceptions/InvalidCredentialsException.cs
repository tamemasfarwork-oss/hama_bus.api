namespace Application.Exceptions;

// يُرمى عند فشل تسجيل الدخول (اسم مستخدم أو كلمة مرور خاطئة)، ويتحول في الـ API إلى 401
public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("Invalid username or password.")
    {
    }
}
