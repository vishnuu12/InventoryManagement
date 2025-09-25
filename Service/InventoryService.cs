using AutoMapper;
using InventoryManagement.Dto;
using InventoryManagement.Models;
using InventoryManagement.Repository.Interface;
using InventoryManagement.Service.Interface;

namespace InventoryManagement.Service
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repository;
        private readonly IMapper _mapper;

        public InventoryService(IInventoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<InventoryItemDto>> GetAllAsync()
        {
            try
            {
                var items = await _repository.GetAllAsync();
                return _mapper.Map<IEnumerable<InventoryItemDto>>(items);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<InventoryItemDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<InventoryItemDto>(entity);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task AddAsync(InventoryItemDto dto)
        {
            try
            {
                var entity = _mapper.Map<InventoryItem>(dto);
                await _repository.AddAsync(entity);
                await _repository.SaveAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in AddAsync: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateAsync(InventoryItemDto dto)
        {
            try
            {
                var entity = _mapper.Map<InventoryItem>(dto);
                await _repository.UpdateAsync(entity);
                await _repository.SaveAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateAsync: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                await _repository.SaveAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteAsync: {ex.Message}");
                throw;
            }
        }
    }
}
