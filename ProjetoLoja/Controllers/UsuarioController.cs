//IMPORTANDO PACOTES PARA UTILIZAR NO PROJETO
using Microsoft.AspNetCore.Mvc;
using ProjetoLoja.Repositorio;
using ProjetoLoja.Models;

//DEFINE O NOME E AONDE A CLASSE ESTA LOCALIZADA, NAMESPACE AJUDA A ORGANIZAR O CODIGO
//E EVITAR CONFLITOS DE NOMES
namespace ProjetoLoja.Controllers
{
    //CLASSE USUARIOCONTROLLER QUE ESTA HERDANDO DA CLASSE CONTROLLER
    public class UsuarioController : Controller
    {
        //DECLARA UMA VARIAVEL PRIVADA SOMENTE LEITURA DO TIPO USUARIOREPOSITORIO CHAMADA(INSTANCIANDO) _usuarioRepositorio;
        //UsuarioRepositorio É UMA CLASSE RESPONSAVEL POR INTERAGIR COM A CAMADA DE DADOS E GERENCIA AS INFORMAÇÕES DO USUARIO;
        private readonly UsuarioRepositorio _usuarioRepositorio;

        // CONSTRUTOR QUE RECEBE A INSTANCIA USUARIOREPOSITORIO COM PARAMETROS (INJEÇÃO DE DEPENDECIA)
        //PARA SER INICIALIZADO.

        public UsuarioController(UsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        //INTERFACE É UMA REPRESENTAÇAO DO RESULTADO (TELA)
        [HttpGet]
        public IActionResult Login()
        {
            //RETORNA A PAGINA INDEX
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            var usuario = _usuarioRepositorio.ObterUsuario(email);

            if(usuario != null && usuario.Senha == senha)
            {
                return RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", "Email / senha Inválidos");


            //RETORNA A PAGINA INDEX
            return View();
        }
        //Cadastro

        //httpget pega os dados do servidor
        public IActionResult Cadastro()
        {
            return View();
        }

        //requisição para enviar os dados para o servidor
        [HttpPost]
        public IActionResult Cadastro(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _usuarioRepositorio.AdicionarUsuario(usuario);
                return RedirectToAction("Login");
            }

            return View();
        }
    }
}
