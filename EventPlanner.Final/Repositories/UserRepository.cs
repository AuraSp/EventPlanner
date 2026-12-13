using Microsoft.EntityFrameworkCore;

public class UserRepository(EventPlannerDbContext db)
{
    //find a user by username
    public async Task<User?> FindByUsername(string username)
    {
        return await db.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    //save a new user
    public async Task Add(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
