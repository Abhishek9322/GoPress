using GoPress.Application.DTOs.Orders;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using GoPress.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Infrastructure.Repositories
{
    public class ShopOwnerClothPriceRepository : IShopOwnerClothPriceRepository
    {
        private readonly ApplicationDbContext _context;
        public ShopOwnerClothPriceRepository(ApplicationDbContext context)
        {
            _context=context;
        }
        public async Task AddClothTypeAsync(ClothType clothType)
        {
            await _context.ClothTypes.AddAsync(clothType);
            await _context.SaveChangesAsync();
        }

        public async Task AddAsync(ShopOwnerClothPrice clothPrice)
        {
            try
            {
                await _context.ShopOwnerClothPrices.AddAsync(clothPrice);

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)//at the time of the saving the changes for the saving the cloth price 
            {
                Console.WriteLine("ERROR WHILE SAVING CLOTH PRICE");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException?.Message);

                throw;
            }
        }

      
        public async Task<ShopOwnerClothPrice?> GetByShopOwnerAndClothTypeAsync(int shopOwnerId, int clothTypeId)
        {
            return await _context.ShopOwnerClothPrices
                  .Include(x => x.ClothType)
                  .AsNoTracking()
                  .FirstOrDefaultAsync(x =>
                   x.ShopOwnerId == shopOwnerId &&
                   x.ClothTypeId == clothTypeId);
        }

        public async Task<List<ShopOwnerClothPrice>> GetClothTypeAsync(int shopOwnerId)
        {
            return await _context.ShopOwnerClothPrices
                 .Include(x => x.ClothType)
                 .Where(x => x.ShopOwnerId == shopOwnerId)
                 .AsNoTracking()
                 .ToListAsync();
        }
        public async Task<List<ShopOwnerClothPrice>> GetByShopOwnerIdAsync(int shopOwnerId)
        {
            return await _context.ShopOwnerClothPrices
                 .Include(c => c.ClothType)
                 .Where(x => x.ShopOwnerId == shopOwnerId)
                 .AsNoTracking()
                 .ToListAsync();
        }
        public async Task<ShopOwnerClothPrice?> GetByIdAsync(int id)
        {
            return await _context.ShopOwnerClothPrices
                .AsNoTracking()
                .FirstOrDefaultAsync(c=>c.Id == id);

        }
        public async Task UpdateAsync(ShopOwnerClothPrice clothPrice)
        {
            _context.ShopOwnerClothPrices
                .Update(clothPrice);

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(ShopOwnerClothPrice clothPrice)
        {
            _context.ShopOwnerClothPrices
               .Remove(clothPrice);

            await _context.SaveChangesAsync();
        }

       

        public async Task<ClothType?> GetClothTypeByNameAsync(string name)
        {
            return await _context.ClothTypes
                 .FirstOrDefaultAsync(x => x.Name.ToLower() == name.Trim());
        }

        public async Task<List<ShopOnwerClothTypeDto>> GetAllClothTypesWithPriceAsync(int shopOwnerId)
        {
            return await _context.ClothTypes
                  .Where(x => !x.IsDeleted)
                  .Select(cloth => new ShopOnwerClothTypeDto
                 {
                           ClothTypeId = cloth.Id,
                           ClothName = cloth.Name,
                           Price = _context.ShopOwnerClothPrices
                                           .Where(price =>
                                                  price.ClothTypeId == cloth.Id &&
                                                  price.ShopOwnerId == shopOwnerId)
                 .Select(price => (decimal?)price.Price)
                 .FirstOrDefault()
                })
                  .AsNoTracking()
                  .ToListAsync();
        }
    }
}
