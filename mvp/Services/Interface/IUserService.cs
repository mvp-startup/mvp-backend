using mvp.Models.Dto;
using mvp.Utilities.Pagination;

namespace mvp.Services.Interface;

public interface IBaseService<TDto, TCreateDto, TUpdateDto>
{
    Task<TDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PaginatedList<TDto>> GetPaginatedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<TDto> CreateAsync(TCreateDto createDto, CancellationToken cancellationToken = default);
    Task<TDto> UpdateAsync(TUpdateDto updateDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IUserService : IBaseService<UserDto, CreateUserDto, UpdateUserDto>
{
    Task<UserDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
}