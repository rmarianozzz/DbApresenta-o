using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai.TbApresentação.Modelos
{
    public class Jogo
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Nome: {Nome}, Preco: {Preco:C}";
        }
    }
}