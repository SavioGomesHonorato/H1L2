using H1L2.Models;
using Microsoft.AspNetCore.Mvc;

namespace H1L2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private static readonly List<Aluno> alunos = new();

        [HttpPost]
        public IActionResult AdicionarAluno(Aluno aluno)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            alunos.Add(aluno);

            return Ok(aluno);
        }

        [HttpGet]
        public IActionResult BuscarTodos()
        {
            return Ok(alunos);
        }
    }
}