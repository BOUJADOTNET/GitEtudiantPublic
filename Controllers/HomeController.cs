using Microsoft.AspNetCore.Mvc;

namespace GestionEtudiant.Controllers
{
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            return Ok(new { 
                message = "API Gestion Etudiant is running",
                swagger = "/swagger",
                endpoints = new[] {
                    "/api/etudiants",
                    "/api/filieres", 
                    "/api/modules",
                    "/api/semestres",
                    "/api/chapitres",
                    "/api/activites",
                    "/api/questions",
                    "/api/reponses"
                }
            });
        }
    }
}