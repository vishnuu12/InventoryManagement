using InventoryManagement.Dto;

namespace InventoryManagement.Service.Interface
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryItemDto>> GetAllAsync();
        Task<InventoryItemDto?> GetByIdAsync(int id);
        Task AddAsync(InventoryItemDto dto);
        Task UpdateAsync(InventoryItemDto dto);
        Task DeleteAsync(int id);
    }
}
