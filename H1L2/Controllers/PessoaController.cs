using Microsoft.AspNetCore.Mvc;
using H1L2.Models;

namespace H1L2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        // Lista que funciona como nosso "banco de dados"
        private static List<Pessoa> pessoas = new List<Pessoa>();


        // A - Adicionar uma pessoa
        [HttpPost]
        public IActionResult AdicionarPessoa(Pessoa pessoa)
        {
            pessoas.Add(pessoa);

            return Ok(pessoa);
        }


        // B - Atualizar os dados de uma pessoa
        [HttpPut("{cpf}")]
        public IActionResult AtualizarPessoa(string cpf, Pessoa pessoaAtualizada)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);

            if (pessoa == null)
            {
                return NotFound("Pessoa não encontrada.");
            }

            pessoa.Nome = pessoaAtualizada.Nome;
            pessoa.Peso = pessoaAtualizada.Peso;
            pessoa.Altura = pessoaAtualizada.Altura;

            return Ok(pessoa);
        }


        // C - Remover uma pessoa pelo CPF
        [HttpDelete("{cpf}")]
        public IActionResult RemoverPessoa(string cpf)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);

            if (pessoa == null)
            {
                return NotFound("Pessoa não encontrada.");
            }

            pessoas.Remove(pessoa);

            return Ok("Pessoa removida com sucesso.");
        }


        // D - Buscar todas as pessoas
        [HttpGet]
        public IActionResult BuscarTodas()
        {
            return Ok(pessoas);
        }


        // E - Buscar uma pessoa pelo CPF
        [HttpGet("{cpf}")]
        public IActionResult BuscarPorCpf(string cpf)
        {
            var pessoa = pessoas.FirstOrDefault(p => p.Cpf == cpf);

            if (pessoa == null)
            {
                return NotFound("Pessoa não encontrada.");
            }

            return Ok(pessoa);
        }


        // F - Buscar pessoas com IMC entre 18 e 24
        [HttpGet("imc")]
        public IActionResult BuscarPorImc()
        {
            var resultado = pessoas.Where(p =>
                p.Peso / (p.Altura * p.Altura) >= 18 &&
                p.Peso / (p.Altura * p.Altura) <= 24
            ).ToList();

            return Ok(resultado);
        }


        // G - Buscar pessoas pelo nome
        [HttpGet("nome/{nome}")]
        public IActionResult BuscarPorNome(string nome)
        {
            var resultado = pessoas
                .Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(resultado);
        }
    }
}