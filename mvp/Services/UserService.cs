using mvp.Data.Entities;
using mvp.Data.Entities.Events;
using mvp.Data.Repositories.Interface;
using mvp.Models.Dto;
using mvp.Services.Interface;
using mvp.Utilities.DomainEvents;
using mvp.Utilities.Pagination;

namespace mvp.Services;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IRepository<User> userRepository, 
        IDomainEventDispatcher domainEventDispatcher,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _domainEventDispatcher = domainEventDispatcher;
        _logger = logger;
    }

    public async Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        return user != null ? MapToDto(user) : null;
    }

    public async Task<PaginatedList<UserDto>> GetPaginatedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paginatedUsers = await _userRepository.GetPaginatedAsync(
            pageNumber, 
            pageSize, 
            u => !u.IsDeleted, 
            cancellationToken);

        return paginatedUsers.Map(MapToDto);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto createDto, CancellationToken cancellationToken = default)
    {
        if (await ExistsByEmailAsync(createDto.Email, cancellationToken))
        {
            throw new ArgumentException($"User with email '{createDto.Email}' already exists.");
        }

        var user = new User
        {
            FirstName = createDto.FirstName,
            LastName = createDto.LastName,
            Email = createDto.Email,
            PhoneNumber = createDto.PhoneNumber
        };

        var createdUser = await _userRepository.AddAsync(user, cancellationToken);
        _logger.LogInformation("User created with ID: {UserId}", createdUser.Id);
        
        var userCreatedEvent = new UserCreatedEvent(createdUser.Id, createdUser.Email);
        await _domainEventDispatcher.PublishAsync(userCreatedEvent, cancellationToken);
        
        return MapToDto(createdUser);
    }

    public async Task<UserDto> UpdateAsync(UpdateUserDto updateDto, CancellationToken cancellationToken = default)
    {
        var existingUser = await _userRepository.GetByIdAsync(updateDto.Id, cancellationToken);
        if (existingUser == null)
        {
            throw new KeyNotFoundException($"User with ID {updateDto.Id} not found.");
        }

        if (existingUser.Email != updateDto.Email && 
            await ExistsByEmailAsync(updateDto.Email, cancellationToken))
        {
            throw new ArgumentException($"User with email '{updateDto.Email}' already exists.");
        }

        existingUser.FirstName = updateDto.FirstName;
        existingUser.LastName = updateDto.LastName;
        existingUser.Email = updateDto.Email;
        existingUser.PhoneNumber = updateDto.PhoneNumber;
        existingUser.UpdatedAt = DateTime.UtcNow;

        var updatedUser = await _userRepository.UpdateAsync(existingUser, cancellationToken);
        _logger.LogInformation("User updated with ID: {UserId}", updatedUser.Id);
        
        return MapToDto(updatedUser);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user == null)
        {
            return false;
        }

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, cancellationToken);
        
        _logger.LogInformation("User soft deleted with ID: {UserId}", id);
        return true;
    }

    public async Task<UserDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetFirstOrDefaultAsync(
            u => u.Email == email && !u.IsDeleted, 
            cancellationToken);
        
        return user != null ? MapToDto(user) : null;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _userRepository.ExistsAsync(
            u => u.Email == email && !u.IsDeleted, 
            cancellationToken);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            IsDeleted = user.IsDeleted
        };
    }
}