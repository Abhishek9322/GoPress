using GoPress.Application.Features.DeliveryVerification.Command;
using GoPress.Application.Features.Orders.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.DeliveryVerification.CommandHndler
{
    public class GenerateDeliveryOtpCommandHandler : IRequestHandler<GenerateDeliveryOtpCommand, Response<string>>
    {
        public GenerateDeliveryOtpCommandHandler()
        {
            
        }
        public Task<Response<string>> Handle(GenerateDeliveryOtpCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
