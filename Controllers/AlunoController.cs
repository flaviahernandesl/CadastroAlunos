using Microsoft.AspNetCore.Mvc;
using CadastroAlunoMVC.Models;

namespace CadastroAlunoMVC.Controllers
{
    public class AlunoController : Controller
    {
        // 1 - ABRIR FORMULÁRIO
        [HttpGet]
        public IActionResult Cadastrar()
        {
            return View();
        }

        // 2 - RECEBER DADOS DO FORMULÁRIO
        [HttpPost]
        public IActionResult Cadastrar(Aluno aluno)
        {
            // validação automática do MVC
            if (ModelState.IsValid)
            {
                return View("Confirmacao", aluno);
            }

            // se tiver erro, volta pro formulário
            return View(aluno);
        }
    }
}