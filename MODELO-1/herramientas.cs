namespace Eventos
{
    class EventoAntiguo
    {
        public int IdEvento {get; set;}
        public string? NombreCliente {get; set;}
        public int CantidadAsistentes {get; set;}
        public bool EstaAbonado {get; set;}

        public EventoAntiguo(int id, string nombreC, int cant, bool abonado)
        {
            IdEvento = id;
            NombreCliente= nombreC;
            CantidadAsistentes = cant;
            EstaAbonado = abonado;
        }
    }

    class ReporteWeb
    {
        public string? NombreCliente {get; set;}
        public int CantidadAsistentes {get; set;}
        public float CostoTotal {get; set;}

        public ReporteWeb(string? nombreC, int cant, float costo)
        {
            NombreCliente = nombreC;
            CantidadAsistentes = cant;
            CostoTotal = costo;
        }
    }
}