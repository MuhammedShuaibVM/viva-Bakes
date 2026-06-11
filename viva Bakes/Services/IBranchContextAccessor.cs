using viva_Bakes.Models;

namespace viva_Bakes.Services
{
    public interface IBranchContextAccessor
    {
        BranchInfo? Current { get; set; }
    }

    public class BranchContextAccessor : IBranchContextAccessor
    {
        public BranchInfo? Current { get; set; }
    }
}
