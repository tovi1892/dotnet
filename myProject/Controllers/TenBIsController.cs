using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; 
using myProject.Interfaces; 

namespace myProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TenBIsController : ControllerBase
    {
        private readonly ITenBisService _tenBIsService; 
        public TenBIsController(ITenBisService tenBIsService)
        {
            _tenBIsService = tenBIsService; 
        }

        [HttpGet()]
        public ActionResult<IEnumerable<TenBIs>> Get()
        {
            return _tenBIsService.Get(); 
        }

        [HttpGet("{id}")]
        public ActionResult<TenBIs> Get(int id)
        {
            var tenBIs = _tenBIsService.Get(id); 
            if (tenBIs == null)
                return NotFound();
            return tenBIs; 
        }

        [HttpPost]
        public ActionResult Create(TenBIs newTenBIs)
        {
            var postedTenBIs = _tenBIsService.Create(newTenBIs); 
            return CreatedAtAction(nameof(Create), new { id = postedTenBIs.Id });
        }
    }
}