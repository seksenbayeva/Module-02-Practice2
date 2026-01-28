using System;

class Program
{
    static void Main()
    {
        var userManager = new UserManager();

        userManager.AddUser(new User("Anel", "anel@mail.com", "Admin"));
        userManager.AddUser(new User("Angelina", "angelina@mail.com", "User"));

        userManager.UpdateUser("angelina@mail.com", "Angelina", "Admin");
        userManager.RemoveUser("anel@mail.com");

        Console.WriteLine("Список пользователей:\n");

        foreach (var user in userManager.GetUsers())
        {
            Console.WriteLine($"{user.Name}  - {user.Email} - {user.Role}");
        }

        Console.ReadLine();
    }
}

