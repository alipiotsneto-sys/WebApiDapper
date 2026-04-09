using System.ComponentModel.DataAnnotations;
using WebApiDapper.Models;
// using Dapper.Contrib.Extensions;

namespace WebApiDapper.Entities
{
    public class UsuarioEntity
    {
        [Key] // Dapper.Contrib usa essa annotation para a PK
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sexo { get; set; }

        public UsuarioEntity() { }

        public UsuarioEntity(UsuarioModel p_Model)
        {
            Age = p_Model.Age;
            Name = p_Model.Name;
            Sexo = p_Model.Sexo;
        }
    }
}
