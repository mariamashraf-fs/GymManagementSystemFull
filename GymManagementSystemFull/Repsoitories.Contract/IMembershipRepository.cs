using GymManagementSystemFull.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemFull.Repsoitories.Contract
{
    public interface IMembershipRepository:IGenericRepository<Membership>
    {
      

        Task<IEnumerable<Membership>> GetAllMembershipsWithPlanAndMemberAsync(CancellationToken ct = default);

        Task<DateTime?> GetLatestMembershipEndDate(int memberId, CancellationToken ct = default);


    }
}
