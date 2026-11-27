using Application.Contracts;
using Application.Exceptions;
using Domain.Entities;

namespace Application.BusinessLogic.Access.Services;

public abstract class BaseAccessService<T> : IAccessService<T> where T : BaseEntity
{
    public abstract Task<T> GetAuthorizedAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    protected T CheckAnswer(AccessEntityDto<T>? entity)
    {
        if (entity == null)
            throw new NotFoundException("Not found");

        if (!entity.IsEnoughRights)
            throw new ForbiddenException("You dont have enough rights");

        return entity.Entity!;
    }
}