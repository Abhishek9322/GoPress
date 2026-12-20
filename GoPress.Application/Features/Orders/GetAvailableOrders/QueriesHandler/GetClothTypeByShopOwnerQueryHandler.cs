using GoPress.Application.DTOs.Orders;
using GoPress.Application.Features.Orders.GetAvailableOrders.Queries;
using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Orders.GetAvailableOrders.QueriesHandler
{
    public class GetClothTypeByShopOwnerQueryHandler : IRequestHandler<GetClothTypeByShopOwnerQuery, Response<List<ShopOnwerClothTypeDto>>>
    {
        private readonly IShopOwnerClothPriceRepository _shopOwnerClothPrice;
        public GetClothTypeByShopOwnerQueryHandler(IShopOwnerClothPriceRepository shopOwnerClothPrice)
        {
            _shopOwnerClothPrice = shopOwnerClothPrice;
        }

        public async Task<Response<List<ShopOnwerClothTypeDto>>> Handle(GetClothTypeByShopOwnerQuery request, CancellationToken cancellationToken)
        {
            var clothType = await _shopOwnerClothPrice.GetClothTypeAsync(request.ShopOnwerId);

            var result = clothType.Select(cloth => new ShopOnwerClothTypeDto
            {
                ClothTypeId = cloth.Id,
                ClothName = cloth.ClothType.Name
              

            }).ToList();

            return new Response<List<ShopOnwerClothTypeDto>>(result, "All Cloth Type Of ShopOnwer");
        }
    }
}
