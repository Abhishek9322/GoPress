using GoPress.Application.DTOs.Orders;
using GoPress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Interfaces.Repositories
{
    public interface IShopOwnerClothPriceRepository
    {
        Task AddClothTypeAsync(ClothType clothType);
        Task AddAsync(ShopOwnerClothPrice clothPrice);
        Task<ClothType?> GetClothTypeByNameAsync(string name);
        Task<ShopOwnerClothPrice?> GetByShopOwnerAndClothTypeAsync(int shopOwnerId,int clothTypeId);
        Task<List<ShopOwnerClothPrice>> GetClothTypeAsync(int shopOwnerId);

        Task<List<ShopOnwerClothTypeDto>> GetAllClothTypesWithPriceAsync(int shopOwnerId);
        Task<List<ShopOwnerClothPrice>> GetByShopOwnerIdAsync(int shopOwnerId);
        Task<ShopOwnerClothPrice?>GetByIdAsync(int id);
        Task UpdateAsync(ShopOwnerClothPrice clothPrice);
        Task DeleteAsync(ShopOwnerClothPrice clothPrice);


    }
}
