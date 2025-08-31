
using Application.MainModule.Common.Models;
using Application.MainModule.Configuration.Queries;
using Application.MainModule.Modules.Queries.ModulesList;
using Domain.MainModule.Enums;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApi.Filters;

using Application.MainModule.Branchs.Dtos;
using Application.MainModule.Branchs.Queries;

using Application.MainModule.Branchs.Commands;

namespace Presentation.WebApi.Controllers
{
    public class BranchController : BaseController
    {

        /// <summary>
        /// Get all branches
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<BranchDto>>> All([FromQuery] AllBranchsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Find brabch data
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<BranchData>> Find([FromQuery] FindBranchQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Create or update a branch
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<BranchDto>> AddOrUpdate(AddOrUpdateBranchCommand command)
        {
            return await Mediator.Send(command);
        }

    }
}
