using System.ComponentModel.DataAnnotations;
using ProjetoElvis.Models;

namespace ProjetoElvis.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Nome { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), MinLength(6)]
        public string Senha { get; set; }

        [Required, DataType(DataType.Password), Compare("Senha")]
        public string ConfirmarSenha { get; set; }

        [Required]
        public Papel Papel { get; set; }
    }
}
