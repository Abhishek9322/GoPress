using GoPress.Application.Features.Orders.CreateOrder.Command;
using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Orders.CreateOrder.CommaandHandler
{
    public class AddClothTypeCommandHandler:IRequestHandler<AddClothTypeCommand,Response<string>>
    {
        private readonly IShopOwnerClothPriceRepository _ownerClothPriceRepository;
        public AddClothTypeCommandHandler(IShopOwnerClothPriceRepository ownerClothPriceRepository)
        {
            _ownerClothPriceRepository = ownerClothPriceRepository;
        }

        public async Task<Response<string>> Handle(AddClothTypeCommand request, CancellationToken cancellationToken)
        {
            var clothName = request.ClothTypes.Name?.Trim();

            if (string.IsNullOrWhiteSpace(clothName))
            {
                return new Response<string>("Cloth type name is required.");
            }

            var existingClothType = await _ownerClothPriceRepository.GetClothTypeByNameAsync(clothName);

            if (existingClothType != null)
            {
                return new Response<string>("This cloth type already exists.");
            }

            var clothType = new ClothType
            {
                Name = clothName
            };

            await _ownerClothPriceRepository.AddClothTypeAsync(clothType);

            return new Response<string>("Cloth type added successfully.");
        }
    }
}
