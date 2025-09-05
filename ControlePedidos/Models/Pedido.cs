using System;
using System.Collections.Generic;

namespace ControlePedidos.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }
}
