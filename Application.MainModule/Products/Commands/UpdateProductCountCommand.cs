using Application.MainModule.Common.Interfaces;
using Application.MainModule.Products.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Commands
{
    public class UpdateProductCountCommand : IRequest<UpdateProductCountDto>
    {
        public int? Id { get; set; }

        public int Count { get; set; }
    }

    public class UpdateProductCountCommandHandler : IRequestHandler<UpdateProductCountCommand, UpdateProductCountDto>
    {
        private readonly IApplicationDbContext _context;

        public UpdateProductCountCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<UpdateProductCountDto> Handle(UpdateProductCountCommand request, CancellationToken cancellationToken)
        {
            var prod = _context.Products.FirstOrDefault(x => x.Id == request.Id);

            if (prod != null)
            {
                if (request.Count < 0) /* Quitar productos del stock */
                {
                    UpdateProductCountDto resp = new UpdateProductCountDto();

                    int av = prod.MaxStock + request.Count;

                    if (av >= 0)
                    {
                        if (av <= prod.MinStock)
                        {
                            prod.MaxStock += request.Count;
                            resp.Aviable = prod.MaxStock;
                        } else
                        {
                            resp.Aviable = prod.MaxStock;
                            resp.Error = "La cantidad a incrementar sobrepasa la cantidad real";
                        }
                    }
                    else
                    {
                        resp.Aviable = prod.MinStock;

                        if (prod.MinStock == 1)
                        {
                            resp.Error = "Solo queda un producto disponible, no se pueden retirar la cantidad de " + Math.Abs(request.Count);
                        } else
                        {
                            resp.Error = "Solo quedan " + prod.MinStock + ", no se pueden retirar la cantidad de " + Math.Abs(request.Count);
                        }

                    }

                    await _context.SaveChangesAsync();

                    return resp;
                }
                else
                {
                    UpdateProductCountDto AddResp = new UpdateProductCountDto();

                    int av = prod.MaxStock + request.Count;

                    if (av <= prod.MinStock)
                    {
                        prod.MaxStock += request.Count;
                        AddResp.Aviable = prod.MaxStock;
                    }
                    else
                    {
                        AddResp.Aviable = prod.MaxStock;
                        AddResp.Error = "La cantidad a incrementar sobrepasa la cantidad real";
                    }

                    await _context.SaveChangesAsync();

                    return AddResp;

                }
            }

            throw new InvalidOperationException("El producto solicitado no existe.");
        }
    }
}
