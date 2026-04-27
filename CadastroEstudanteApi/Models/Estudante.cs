using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CadastroEstudanteApi.Models
{
    public class Estudante
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="O nomedo estudante é obrigatório")]
        public String Nome {get; set;}
    }
}