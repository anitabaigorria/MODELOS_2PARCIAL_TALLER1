using System.Text.Json;
using Eventos;

// definimos las variables a utilizar
string ruta = "backup_premium.dat";
List<EventoAntiguo> listaEventos = new List<EventoAntiguo>();
List<ReporteWeb> listaEventosGuardar = new List<ReporteWeb>();
var opciones = new JsonSerializerOptions 
{ 
    WriteIndented = true,            // salida prolija 
    PropertyNameCaseInsensitive = true 
}; 

if (File.Exists(ruta))
{
    // PRIMERA PARTE - TRADUCIMOS EL ARCHIVO BINARIO Y EXTRAEMOS SU CONTENIDO A UNA LISTA
    // 1° llamamos filestream e instanciamos
    using (FileStream lector = new FileStream(ruta,FileMode.Open))
    {
        // CASO TAMAÑO DINÁMICO (usamos helpers con while condicionado para recorrer y guardar todo el archivo)
        using (BinaryReader leer = new BinaryReader(lector))
        {
            while (leer.BaseStream.Position < leer.BaseStream.Length)
            {
                listaEventos.Add(new EventoAntiguo(leer.ReadInt32(), leer.ReadString(), leer.ReadInt32(), leer.ReadBoolean()));
            }
        }
    }


    Console.WriteLine("=== CONTENIDO DEL ARCHIVO BINARIO (TRADUCIDO) ===");
    Console.WriteLine("IdEvento | NombreCliente | CantidadAsistentes | EstaAbonado");
    foreach (EventoAntiguo evento in listaEventos)
    {
        Console.WriteLine($"{evento.IdEvento} | {evento.NombreCliente} | {evento.CantidadAsistentes} | {evento.EstaAbonado}");
        
        // Recorremos la lista y procesamos los datos
        if (evento.EstaAbonado == true)
        {
            float costoBase = 15000 + (500 * evento.CantidadAsistentes);

            // guardamos los datos en una nueva lista
            listaEventosGuardar.Add(new ReporteWeb(evento.NombreCliente,evento.CantidadAsistentes,costoBase));
        }
    }
    
    // serializamos los nuevos datos y guardamos
    string textoJson = JsonSerializer.Serialize(listaEventosGuardar,opciones);
    
    Console.WriteLine("=== CONTENIDO FILTRADO, MODIFICADO Y SERIALIZADO ===");
    Console.WriteLine(textoJson);

    using (StreamWriter escritor = new StreamWriter("exportacion_web.json"))
    {
        escritor.WriteLine(textoJson);
    }
    Console.WriteLine("Carga realizada correctamente! === FIN DEL PROGRAMA ===");
}