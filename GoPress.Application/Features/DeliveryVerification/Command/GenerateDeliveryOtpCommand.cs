using GoPress.Application.Features.Orders.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.DeliveryVerification.Command
{
    public class GenerateDeliveryOtpCommand:IRequest<Response<String>>
    {
        public int OrderId { get; set; }
        public int DeliveryBoyId { get; set; }
    }
}
