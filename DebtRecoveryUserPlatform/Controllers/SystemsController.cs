using DebtRecoveryUserPlatform.Data;
using DebtRecoveryUserPlatform.Helpers;
using DebtRecoveryUserPlatform.Models.Systems;
using LeadsModuleAPI.Repository.Interface;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Transactions;

namespace DebtRecoveryUserPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemsController : ControllerBase
    {
        private readonly RepositoryInterface<Systems> _SystemsRepository;
        private readonly AppSettings _appSettings;

        public IOptions<AppSettings> AppSettings { get; }
        private IConfiguration configuration { get; }
        public DBContext Context { get; }

        public SystemsController(RepositoryInterface<Systems> SystemsRepository, IOptions<AppSettings> appSettings, IConfiguration configuration, DBContext context)
        {
            _SystemsRepository = SystemsRepository;
            AppSettings = appSettings;
            _appSettings = appSettings.Value;
            this.configuration = configuration;
            Context = context;
        }

        // GET: /Systems/ (All)
        public IActionResult GET()
        {
            List<Systems> Systems = _SystemsRepository.GetAll();
            return new OkObjectResult(Systems);
        }

        // GET: /Systems/int (Single)
        [HttpGet("getSingle")]
        public IActionResult Get(Guid SystemsID)
        {
            var Systems = _SystemsRepository.Get(SystemsID);
            return new OkObjectResult(Systems);
        }

        // POST: /Systems/Create
        [HttpPost("Create")]
        public IActionResult Post([FromBody] Systems Systems)
        {
            using (var scope = new TransactionScope())
            {
                _SystemsRepository.Create(Systems);
                _SystemsRepository.Save();
                scope.Complete();
                return CreatedAtAction(nameof(GET), new { id = Systems.ID }, Systems);
            };
        }

        // PUT: /Systems/int
        [HttpPut("")]
        public IActionResult Put([FromBody] Systems Systems)
        {
            if (Systems != null)
            {
                using (var scope = new TransactionScope())
                {
                    _SystemsRepository.Update(Systems);
                    scope.Complete();
                    return new OkObjectResult(Systems);
                }
            }
            return new NoContentResult();
        }

        // DELETE: /Systems/int
        [HttpDelete("{SystemsID}")]
        public IActionResult Delete(Guid SystemsID)
        {
            _SystemsRepository.Delete(SystemsID);
            return new OkResult();
        }
    }
}
