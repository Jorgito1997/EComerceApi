using Application.MainModule.Common.Models;
using Application.MainModule.Configuration.Commands.AddConfiguration;
using Application.MainModule.Configuration.Commands.DeleteConfiguration;
using Application.MainModule.Configuration.Commands.UpdateConfiguration;
using Application.MainModule.Configuration.Queries;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{
    public class ConfigurationController : BaseController
    {
        /// <summary>
        /// List  of paginated configurations
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet()]
        public async Task<ActionResult<PaginatedList<ConfigurationDTO>>> List([FromQuery] ListConfigurationsQuery query) {
            return await Mediator.Send(query);
        }

        /// <summary>
        /// Find configurations
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet()]
        public async Task<ActionResult<List<ConfigurationDTO>>> Find([FromQuery] FindConfigurationsQuery query)
        {
            return await Mediator.Send(query);
        }

        /// <summary>
        /// Add Configuration
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<int>> Add([FromBody]AddConfigurationCommand command) { 
            return await Mediator.Send(command);
        }

        /// <summary>
        /// Update configuration by id
        /// </summary>
        /// <param name="id">Configuration Id</param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPut("{id:int}")]
        public async Task<ActionResult<int>> Update(int id, [FromBody] UpdateConfigurationCommand command) { 
            if(id != command.Id)
                return BadRequest();
            return await Mediator.Send(command);

        }

        /// <summary>
        /// Delete Configuration by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            await Mediator.Send(new DeleteConfigurationCommand(id));

            return NoContent();
        }
    }
}
