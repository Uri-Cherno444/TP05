using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ej_Session.Models;

namespace Ej_Session.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult IniciarSesion(string usuario, string contraseña)
    {
        Usuarios u = BD.IniciarSesion(usuario, contraseña);
        if (u != null)
        {
            HttpContext.Session.SetString("usuario", u.Usuario);
            return RedirectToAction("Bienvenida");
        }
        else
        {
            return View("Index");
        }
    }

    public IActionResult IniciarSesion()
    {
        return View("IniciarSesion");
    }

    public IActionResult Registrar()
    {
        return View();
    }

    [HttpPost]
    public IActionResult RegistrarUsuario(Usuarios u)
    {
        int resultado = BD.RegistrarUsuario(u);
        if (resultado > 0)
        {
            return RedirectToAction("IniciarSesion");
        }
        else
        {
            return View("Registrar");
        }
    }

    public IActionResult Bienvenida()
    {
        string usuario = HttpContext.Session.GetString("usuario");
        ViewBag.Usuario = usuario;
        return View();
    }

    [HttpPost]
    public IActionResult CerrarSesion()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
