using AutoMapper;
using InventoryManagement.Dto;
using InventoryManagement.Models;

namespace InventoryManagement.Mapper
{
    public class InventoryMapper : Profile
    {
        public InventoryMapper()
        {
            CreateMap<InventoryItem, InventoryItemDto>().ReverseMap();
        }
    }
}
