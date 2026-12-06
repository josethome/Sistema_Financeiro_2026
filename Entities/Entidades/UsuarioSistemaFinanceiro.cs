using Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    [Table("Usuario_Sys_Financeiro")]
    public class UsuarioSistemaFinanceiro 
    {
        public int Id { get; set; }

        public string EmailUsuario { get; set; }

        public bool Administardor { get; set; }

        public bool SistemaAtual { get; set; }

        public  int IdSistema { get; set; }

        [ForeignKey("Sistema_Financeiro")]
        [Column(Order = 1)]
        public virtual SistemaFinanceiro SistemaFinanceiro { get; set; }
    }
}
