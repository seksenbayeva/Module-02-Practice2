using System.Collections.Generic;

public class UserManager
{
    private readonly List<User> users = new List<User>();

    public void AddUser(User user)
    {
        users.Add(user);
    }

    public void RemoveUser(string email)
    {
        var user = FindByEmail(email);
        if (user != null)
        {
            users.Remove(user);
        }
    }

    public void UpdateUser(string email, string newName, string newRole)
    {
        var user = FindByEmail(email);
        if (user != null)
        {
            user.Name = newName;
            user.Role = newRole;
        }
    }

    public List<User> GetUsers()
    {
        return users;
    }

    private User FindByEmail(string email)
    {
        return users.Find(u => u.Email == email);
    }
}
