using MTOA.Entities;

namespace MTOA.Interfaces.General;

public interface IGroupRepository : IDataRepository<Group>
{
    Task<OperationStatus<LinkItem>> AddLinkToGroupAsync(LinkItem linkItem);
}