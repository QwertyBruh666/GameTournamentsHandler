using Application.BusinessLogic.RoleUpgradeRequests.Commands;
using Application.Contracts;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.BusinessLogic.RoleUpgradeRequests.EventHandlers;

public class RejectRoleUpgradeCommandHandler(IAppDbContext appDbContext, ICurrentUser currUser, IAccessService<RoleUpgradeRequest> auth) : IRequestHandler<RejectRoleUpgradeCommand>
{
    public async Task Handle(RejectRoleUpgradeCommand request, CancellationToken cancellationToken)
    {
        RoleUpgradeRequest roleUpdateRequest = await auth.GetAuthorizedAsync(request.RequestId, currUser.UserId, cancellationToken);
        roleUpdateRequest.Status = RoleRequestStatus.Reject;
        await appDbContext.SaveChangesAsync(cancellationToken);
    }
}