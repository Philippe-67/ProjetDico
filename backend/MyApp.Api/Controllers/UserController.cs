using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Api.Interfaces;
using MyApp.Api.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace MyApp.Api.Controllers
{
    /// <summary>
    /// Contrôleur pour la gestion des utilisateurs (CRUD)
    /// Tous les endpoints nécessitent une authentification
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// GET /api/user - Récupère la liste de tous les utilisateurs
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _userService.GetAllAsync();
                // Ne pas retourner les mots de passe hachés
                var usersDto = users.Select(u => new { u.Id, u.Username }).ToList();
                return Ok(usersDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        /// <summary>
        /// GET /api/user/{id} - Récupère un utilisateur par son ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                // Vérifier que l'utilisateur demande ses propres infos ou est admin
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id)
                {
                    // Pour l'instant, autoriser uniquement l'accès à ses propres infos
                    // TODO: Ajouter un système de rôles (admin peut voir tous les utilisateurs)
                    return Forbid();
                }

                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé." });

                // Ne pas retourner le mot de passe haché
                return Ok(new { user.Id, user.Username });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        /// <summary>
        /// PUT /api/user/{id} - Modifie un utilisateur existant
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                // Vérifier que l'utilisateur modifie ses propres infos
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id)
                {
                    return Forbid();
                }

                if (string.IsNullOrWhiteSpace(request.Username) && string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { message = "Au moins un champ (username ou password) doit être fourni." });
                }

                var success = await _userService.UpdateAsync(id, request.Username, request.Password);
                if (!success)
                    return BadRequest(new { message = "Impossible de modifier l'utilisateur. Le nom d'utilisateur est peut-être déjà pris." });

                return Ok(new { message = "Utilisateur modifié avec succès." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/user/{id} - Supprime un utilisateur
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                // Vérifier que l'utilisateur supprime son propre compte
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != id)
                {
                    return Forbid();
                }

                var success = await _userService.DeleteAsync(id);
                if (!success)
                    return NotFound(new { message = "Utilisateur non trouvé." });

                return Ok(new { message = "Utilisateur supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur: " + ex.Message });
            }
        }
    }

    /// <summary>
    /// Modèle de requête pour la modification d'un utilisateur
    /// </summary>
    public class UpdateUserRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
