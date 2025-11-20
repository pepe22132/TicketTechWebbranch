using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using testeTicketTech.Data;
using testeTicketTech.Enums;
using testeTicketTech.Models;

public class CadastroController : Controller
{
    private readonly ApplicationDbContext _db;

    public CadastroController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(UsuarioModel usuario)
    {
        if (ModelState.IsValid)
        {
            usuario.Perfil = PerfilEnum.Padrao;
            usuario.DataCadastro = DateTime.Now;

            // Criptografa a senha antes de salvar (mesmo algoritmo usado em LoginController)
            usuario.Senha = Criptografar(usuario.Senha);

            _db.Usuarios.Add(usuario);
            _db.SaveChanges();

            TempData["MensagemSucesso"] = "Cadastro realizado com sucesso!";
            return RedirectToAction("Index", "Login");
        }

        return View(usuario);
    }

    // Utilitário de criptografia compatível com o LoginController
    private string Criptografar(string? senha)
    {
        if (string.IsNullOrEmpty(senha)) return string.Empty;

        using (var sha256 = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(senha);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }
    }
}

