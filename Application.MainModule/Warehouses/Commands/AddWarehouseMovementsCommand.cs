using Application.MainModule.Common.Interfaces;
using Application.MainModule.Warehouses.Dtos;
using AutoMapper;
using Domain.MainModule.Entities.Business;
using Domain.MainModule.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Warehouses.Commands
{
    public class AddWarehouseMovementsCommand : IRequest<InventoryProductDto>
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int? Destiny { get; set; }
        public string? ReferenceNumber { get; set; }
        public string Type { get; set; }
        public int UserId { get; set; }
        public string? Metadata{ get; set; }
        public string? Location{ get; set; }
        public int ProviderId { get; set; }
    }

    public class AddWarehouseMovementsCommandHandler : IRequestHandler<AddWarehouseMovementsCommand, InventoryProductDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AddWarehouseMovementsCommandHandler(IApplicationDbContext context, IMapper mapper)
        {
            this._context = context;
            _mapper = mapper;
        }


        public async Task<InventoryProductDto> Handle(AddWarehouseMovementsCommand request, CancellationToken cancellationToken)
        {
            var xx = _mapper.Map<InventoryMovementType>(request.Type);
            var movType = _context.InventoryMovementTypes.Where(x => x.Type == xx).FirstOrDefault();

            var warehouse = _context.Warehouses.Where(x => x.Id == request.Id).FirstOrDefault();

            var prod = _context.Products.Where(p => p.Id == request.ProductId).Include(z => z.Category).FirstOrDefault();

            var prov = _context.Providers.Where(x => x.Id == request.ProviderId).FirstOrDefault();

            if (warehouse != null)
            {
                /* 1. Generar nuevo movimiento */
                _context.InventoryMovements.Add(new InventoryMovements()
                {
                    CreationDate = DateTime.Now,
                    DstWarehouseId = warehouse.Id,
                    SrcWarehouseId = request.Destiny == null ? warehouse.Id : (int)request.Destiny,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    ReferenceNumber = request.ReferenceNumber == null ? String.Empty : request.ReferenceNumber,
                    Metadata = request.Metadata == null ? String.Empty : request.Metadata,
                    TypeId = movType.Id,
                    UserId = request.UserId,
                    
                });

                switch (movType.Type)
                {
                    case InventoryMovementType.Inbound:
                        {
                            /* 2. Buscar inventario */
                            var inv = _context.Inventories.Include(x => x.Provedor).Where(x => x.WarehouseId == warehouse.Id && 
                                                                      x.ProductoId == request.ProductId &&
                                                                      x.ProviderId == request.ProviderId
                            ).FirstOrDefault();
                            if (inv == null)
                            {
                                inv = new Inventory()
                                {
                                    CreationDate = DateTime.Now,
                                    ModificationDate = DateTime.Now,
                                    Location = request.Location == null ? String.Empty : request.Location,
                                    ProductoId = request.ProductId,
                                    Quantity = request.Quantity,
                                    WarehouseId = warehouse.Id,
                                    ProviderId = request.ProviderId
                                };
                                _context.Inventories.Add(inv);
                            }else
                            {
                                inv.Quantity += request.Quantity;
                            }

                            /* 3. Buscar los IPV activos e incrementar las entradas asociadas a este producto */
                            //var ipvs = _context.IpvProducts.Include(x => x.Ipv).Where(x => x.Ipv.Closed == false && x.ProductId == prod.Id && x.WarehouseId == warehouse.Id);
                            //foreach (var item in ipvs)
                            //{
                            //    item.Inputs += request.Quantity;
                            //}

                            await _context.SaveChangesAsync();

                            InventoryProductDto dto = new InventoryProductDto()
                            {
                                Category = prod.Category.Name,
                                Count = inv.Quantity,
                                ProductId = prod.Id,
                                WarehouseId = warehouse.Id,
                                ProviderId = prov.Id,
                                Provider = prov.Name
                            };



                            return dto;
                        }
                    case InventoryMovementType.Outbound:
                        {
                            /* Actualizar inventario */
                            var inv = _context.Inventories.Include(x => x.Provedor).Where(x => x.WarehouseId == warehouse.Id &&
                                                                      x.ProductoId == request.ProductId &&
                                                                      x.ProviderId == request.ProviderId
                                                                      ).FirstOrDefault();
                            if (inv != null)
                            {
                                InventoryProductDto dto = new InventoryProductDto()
                                {
                                    Category = prod.Category.Name,
                                    Count = inv.Quantity,
                                    ProductId = prod.Id,
                                    WarehouseId = warehouse.Id,
                                    ProviderId = prov.Id,
                                    Provider = prov.Name
                                };

                                if (inv.Quantity == 0)
                                {
                                    return dto;

                                } else
                                {
                                    int count = inv.Quantity - request.Quantity;

                                    if (count >= 0)
                                    {
                                        inv.Quantity -= request.Quantity;

                                        /* 3. Buscar los IPV activos e incrementar las salidas asociadas a este producto */
                                        //var ipvs = _context.IpvProducts.Include(x => x.Ipv).Where(x => x.Ipv.Closed == false && x.ProductId == prod.Id && x.WarehouseId == warehouse.Id);
                                        //foreach (var item in ipvs)
                                        //{
                                        //    item.Outputs += request.Quantity;
                                        //}

                                        await _context.SaveChangesAsync();

                                        return dto;
                                    }
                                    else
                                    {
                                        throw new InvalidOperationException("No quedan productos suficientes.");
                                    }
                                }
                            }

                            break;
                        }
                    case InventoryMovementType.Transfer:
                        {
                            var dstWarehouse = _context.Warehouses.Where(x => x.Id == request.Destiny).FirstOrDefault();

                            if (dstWarehouse != null)
                            {
                                /* Actualizar inventario */
                                var srcInv = _context.Inventories.Include(x => x.Provedor).Where(x => x.WarehouseId == warehouse.Id && x.ProductoId == request.ProductId && x.ProviderId == request.ProviderId).FirstOrDefault();
                                var dstInv = _context.Inventories.Include(x => x.Provedor).Where(x => x.WarehouseId == request.Destiny && x.ProductoId == request.ProductId && x.ProviderId == request.ProviderId).FirstOrDefault();

                                if (srcInv == null)
                                    throw new InvalidOperationException("No existe ningún producto asociado el ID especificado en el almacén de origen.");

                                if (dstInv == null)
                                {
                                    dstInv = new Inventory()
                                    {
                                        CreationDate = DateTime.Now,
                                        ModificationDate = DateTime.Now,
                                        Location = request.Location == null ? String.Empty : request.Location,
                                        ProductoId = request.ProductId,
                                        Quantity = request.Quantity,
                                        WarehouseId = dstWarehouse.Id,
                                        ProviderId = request.ProviderId,
                                    };

                                    _context.Inventories.Add(dstInv);
                                } else
                                {
                                    dstInv.Quantity += request.Quantity;
                                }

                                srcInv.Quantity -= request.Quantity;
                                await _context.SaveChangesAsync();

                                return new InventoryProductDto()
                                {
                                    Category = prod.Category.Name,
                                    Count = srcInv.Quantity,
                                    ProductId = prod.Id,
                                    WarehouseId = warehouse.Id,
                                    ProviderId = srcInv.ProviderId,
                                    Provider = srcInv.Provedor.Name
                                };
                            } else
                            {
                                throw new InvalidOperationException("No existe ningún almacen como destino que esté asociado el ID especificado.");
                            }
                        }
                    case InventoryMovementType.Adjustment:
                        {
                            /* Buscar inventario */
                            var inv = _context.Inventories.Include(x => x.Provedor).Where(x => x.WarehouseId == warehouse.Id && x.ProductoId == request.ProductId && x.ProviderId == request.ProviderId).FirstOrDefault();
                            
                            if (inv != null)
                            {
                                inv.Quantity = request.Quantity;
                                await _context.SaveChangesAsync();
                            }
                            else
                            {
                                throw new InvalidOperationException("No existe ninguna entrada en el  inventario asociado el ID del producto especificado.");
                            }

                            return new InventoryProductDto()
                            {
                                Category = prod.Category.Name,
                                Count = inv.Quantity,
                                ProductId = prod.Id,
                                WarehouseId = warehouse.Id,
                                ProviderId = prov.Id,
                                Provider = prov.Name
                            };
                        }
                }

                return null;
            }

            throw new InvalidOperationException("No existe ningún almacen asociado el ID especificado.");
        }
    }
}
