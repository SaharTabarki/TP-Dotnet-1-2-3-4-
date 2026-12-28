using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public interface IRentalService
    {
        Task<IEnumerable<RentalHistoryItemVm>> GetRentalHistoryAsync(
            int customerId);
    }

}