public class AuthService(UserRepository users, IPasswordService passwords)
{
    public async Task<User> Register(string username, string password)
    {
        //check entered information
        if (string.IsNullOrWhiteSpace(username) ||
            username.Trim().Length < 3 ||
            username.Trim().Length > 100)
        {
            throw new ArgumentException("Username must be 3–100 characters.");
        }

        if (string.IsNullOrEmpty(password) || password.Length < 8)
            throw new ArgumentException("Password must have at least 8 characters.");

        username = username.Trim();

        //prevent duplicate accounts
        if (await users.FindByUsername(username) != null)
            throw new InvalidOperationException("Username already exists.");

        //hash the password and save the user
        var user = new User(0, username, passwords.HashPassword(password), DateTime.UtcNow);

        await users.Add(user);
        return user;
    }

    public async Task<User?> Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || password == null)
            return null;

        var user = await users.FindByUsername(username.Trim());

        if (user == null || !passwords.VerifyPassword(password, user.PasswordHash))
            return null;

        return user;
    }
}
