using Microsoft.AspNetCore.Mvc;
using Projeto_BancoDados.Models;
using Projeto_BancoDados.Repository.Contract;

namespace Projeto_BancoDados.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // LISTAR
        public IActionResult Index()
        {
            return View(_usuarioRepository.ObterTodosUsuarios());
        }

        // CADASTRAR (GET)
        [HttpGet]
        public IActionResult CadastrarUsuario()
        {
            return View();
        }

        // CADASTRAR (POST)
        [HttpPost]
        public IActionResult CadastrarUsuario(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _usuarioRepository.CadastrarUsuario(usuario);
                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        // DETALHES
        [HttpGet]
        public IActionResult DetalhesUsuario(int id)
        {
            Usuario usuario = _usuarioRepository.ObterUsuario(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // ATUALIZAR (GET)
        [HttpGet]
        public IActionResult AtualizarUsuario(int id)
        {
            Usuario usuario = _usuarioRepository.ObterUsuario(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // ATUALIZAR (POST)
        [HttpPost]
        public IActionResult AtualizarUsuario(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _usuarioRepository.AtualizarUsuario(usuario);
                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        // EXCLUIR
        [HttpGet]
        public IActionResult ExcluirUsuario(int id)
        {
            _usuarioRepository.ExcluirUsuario(id);

            return RedirectToAction(nameof(Index));
        }
    }
}