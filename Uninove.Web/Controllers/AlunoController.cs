using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Uninove.Web.Models;

namespace Uninove.Web.Controllers;

public class AlunoController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Nome = "Matheus Martins";
        ViewBag.Curso = "Análise e desenvolvimento de sistemas";
         ViewBag.Sementre = 1;

         return View();
    }
}