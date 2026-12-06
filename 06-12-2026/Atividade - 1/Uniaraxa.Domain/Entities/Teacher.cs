using System;
using System.Collections.Generic;
using System.Text;

namespace Uniaraxa.Domain.Entities
{
    public class Teacher
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UrlLattes { get; set; } = string.Empty;
        public DateTime DataAdmissao { get; set; }
    }
}
