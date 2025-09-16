using Microsoft.AspNetCore.Mvc;
using MuhasebeProjesi.Presentation.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuhasebeProjesi.Presentation.Controller
{
    public class TestController : ApiController
    {
        [HttpGet()]
        public IActionResult Test()
        {
            return Ok("Uygulama Çalışıyor");
        }
    }
}
