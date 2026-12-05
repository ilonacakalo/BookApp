using BookApp.Contracts;
using BookApp.Application.Security;
using BookApp.Application.Services;
using BookApp.Domain.Entities;
using BookApp.Domain.Repositories;

namespace BookApp.Tests.Unit;

public class UserServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_users, _unitOfWork, new FakePasswordService());
    }

    private static RegisterRequest Request(string username = "ana", string email = "ana@test.com") => new()
    {
        Username = username,
        Email = email,
        Password = "Lozinka123"
    };

    [Fact]
    public async Task Register_NewUser_StoresNormalizedUserAndSaves()
    {
        var result = await _service.RegisterAsync(Request(" ana ", " ANA@Test.com "));

        Assert.Equal(RegisterResult.Success, result);
        var user = Assert.Single(_users.Items);
        Assert.Equal("ana", user.Username);
        Assert.Equal("ana@test.com", user.Email);
        Assert.Equal("hashed:Lozinka123", user.PasswordHash);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Register_EmailTaken_ReturnsEmailTakenWithoutSaving()
    {
        await _service.RegisterAsync(Request("ana", "ana@test.com"));

        var result = await _service.RegisterAsync(Request("ivo", "ANA@test.com"));

        Assert.Equal(RegisterResult.EmailTaken, result);
        Assert.Single(_users.Items);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Register_UsernameTaken_ReturnsUsernameTaken()
    {
        await _service.RegisterAsync(Request("ana", "ana@test.com"));

        var result = await _service.RegisterAsync(Request("ana", "other@test.com"));

        Assert.Equal(RegisterResult.UsernameTaken, result);
        Assert.Single(_users.Items);
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsUserResponse()
    {
        await _service.RegisterAsync(Request());

        var user = await _service.LoginAsync(new LoginRequest { Username = "ana", Password = "Lozinka123" });

        Assert.NotNull(user);
        Assert.Equal("ana", user.Username);
        Assert.Equal("ana@test.com", user.Email);
        Assert.Equal("Student", user.Role);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        await _service.RegisterAsync(Request());

        var user = await _service.LoginAsync(new LoginRequest { Username = "ana", Password = "Wrong1234" });

        Assert.Null(user);
    }

    [Fact]
    public async Task Login_UnknownUser_ReturnsNull()
    {
        var user = await _service.LoginAsync(new LoginRequest { Username = "nobody", Password = "Lozinka123" });

        Assert.Null(user);
    }

    [Fact]
    public async Task UpdateProfile_ValidData_UpdatesAndReturnsUser()
    {
        await _service.RegisterAsync(Request());
        var id = _users.Items.Single().Id;

        var (result, user) = await _service.UpdateProfileAsync(id,
            new UpdateProfileRequest { Username = " ana2 ", Email = " ANA2@Test.com " });

        Assert.Equal(ProfileUpdateResult.Success, result);
        Assert.NotNull(user);
        Assert.Equal("ana2", user.Username);
        Assert.Equal("ana2@test.com", user.Email);
        Assert.Equal("ana2", _users.Items.Single().Username);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateProfile_KeepingOwnUsernameAndEmail_Succeeds()
    {
        await _service.RegisterAsync(Request());
        var id = _users.Items.Single().Id;

        var (result, _) = await _service.UpdateProfileAsync(id,
            new UpdateProfileRequest { Username = "ana", Email = "ana@test.com" });

        Assert.Equal(ProfileUpdateResult.Success, result);
    }

    [Fact]
    public async Task UpdateProfile_UnknownUser_ReturnsNotFound()
    {
        var (result, user) = await _service.UpdateProfileAsync(999,
            new UpdateProfileRequest { Username = "ana", Email = "ana@test.com" });

        Assert.Equal(ProfileUpdateResult.NotFound, result);
        Assert.Null(user);
    }

    [Fact]
    public async Task UpdateProfile_EmailUsedByOtherUser_ReturnsEmailTaken()
    {
        await _service.RegisterAsync(Request("ana", "ana@test.com"));
        await _service.RegisterAsync(Request("ivo", "ivo@test.com"));
        var ivoId = _users.Items.Single(u => u.Username == "ivo").Id;

        var (result, user) = await _service.UpdateProfileAsync(ivoId,
            new UpdateProfileRequest { Username = "ivo", Email = "ANA@test.com" });

        Assert.Equal(ProfileUpdateResult.EmailTaken, result);
        Assert.Null(user);
        Assert.Equal("ivo@test.com", _users.Items.Single(u => u.Id == ivoId).Email);
    }

    [Fact]
    public async Task UpdateProfile_UsernameUsedByOtherUser_ReturnsUsernameTaken()
    {
        await _service.RegisterAsync(Request("ana", "ana@test.com"));
        await _service.RegisterAsync(Request("ivo", "ivo@test.com"));
        var ivoId = _users.Items.Single(u => u.Username == "ivo").Id;

        var (result, _) = await _service.UpdateProfileAsync(ivoId,
            new UpdateProfileRequest { Username = "ana", Email = "ivo@test.com" });

        Assert.Equal(ProfileUpdateResult.UsernameTaken, result);
    }

    [Fact]
    public async Task ChangePassword_CorrectCurrentPassword_StoresNewHash()
    {
        await _service.RegisterAsync(Request());
        var id = _users.Items.Single().Id;

        var result = await _service.ChangePasswordAsync(id,
            new ChangePasswordRequest { CurrentPassword = "Lozinka123", NewPassword = "NovaLozinka1" });

        Assert.Equal(ChangePasswordResult.Success, result);
        Assert.Equal("hashed:NovaLozinka1", _users.Items.Single().PasswordHash);
    }

    [Fact]
    public async Task ChangePassword_WrongCurrentPassword_ReturnsWrongPasswordAndKeepsHash()
    {
        await _service.RegisterAsync(Request());
        var id = _users.Items.Single().Id;

        var result = await _service.ChangePasswordAsync(id,
            new ChangePasswordRequest { CurrentPassword = "Wrong1234", NewPassword = "NovaLozinka1" });

        Assert.Equal(ChangePasswordResult.WrongPassword, result);
        Assert.Equal("hashed:Lozinka123", _users.Items.Single().PasswordHash);
    }

    [Fact]
    public async Task ChangePassword_UnknownUser_ReturnsNotFound()
    {
        var result = await _service.ChangePasswordAsync(999,
            new ChangePasswordRequest { CurrentPassword = "Lozinka123", NewPassword = "NovaLozinka1" });

        Assert.Equal(ChangePasswordResult.NotFound, result);
    }

    private sealed class FakePasswordService : IPasswordService
    {
        public string Hash(string password) => $"hashed:{password}";
        public bool Verify(string password, string passwordHash) => passwordHash == Hash(password);
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public List<User> Items { get; } = [];

        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(u => u.Id == id));

        public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<User>>(Items.ToList());

        public Task AddAsync(User entity, CancellationToken cancellationToken = default)
        {
            entity.Id = Items.Count == 0 ? 1 : Items.Max(u => u.Id) + 1;
            Items.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(User entity)
        {
        }

        public void Remove(User entity) => Items.Remove(entity);

        public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.FirstOrDefault(u => u.Username == username));

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(u => u.Email == email));

        public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(u => u.Username == username));

        public Task<bool> EmailExistsForOtherUserAsync(int userId, string email, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(u => u.Id != userId && u.Email == email));

        public Task<bool> UsernameExistsForOtherUserAsync(int userId, string username, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(u => u.Id != userId && u.Username == username));
    }
}
