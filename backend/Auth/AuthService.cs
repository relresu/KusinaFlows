namespace backend.Auth;

public interface IAuthService
{
    LoginResponse Login(LoginRequest request);
}

public class AuthService : IAuthService
{
    // In-memory user database for demonstration
    private static readonly List<User> Users = new()
    {
        new User 
        { 
            Id = 1, 
            Username = "manager", 
            FullName = "John Manager",
            Password = "password123", 
            Role = "manager" 
        },
        new User 
        { 
            Id = 2, 
            Username = "employee", 
            FullName = "Jane Employee",
            Password = "password123", 
            Role = "employee" 
        },
        new User 
        { 
            Id = 3, 
            Username = "alice", 
            FullName = "Alice Admin",
            Password = "password123", 
            Role = "manager" 
        }
    };

    public LoginResponse Login(LoginRequest request)
    {
        var user = Users.FirstOrDefault(u => 
            u.Username.Equals(request.Username, StringComparison.OrdinalIgnoreCase) && 
            u.Password == request.Password);

        if (user == null)
        {
            return new LoginResponse 
            { 
                Success = false, 
                Message = "Invalid username or password" 
            };
        }

        return new LoginResponse 
        { 
            Success = true, 
            Message = "Login successful",
            User = new UserDto 
            { 
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role 
            }
        };
    }
}
