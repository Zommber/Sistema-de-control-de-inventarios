using System;
using System.Globalization;

namespace Sistema_de_control_de_inventarios
{
    public class Articulo
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public decimal CostoUnitario { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string MetodoValuacion { get; set; } // "PEPS" o "UEPS"

        public Articulo(int id, string nombre, decimal costoUnitario, int cantidad, DateTime fechaIngreso, string metodoValuacion)
        {
            ID = id;
            Nombre = nombre ?? string.Empty;
            CostoUnitario = costoUnitario;
            Cantidad = cantidad;
            FechaIngreso = fechaIngreso;
            MetodoValuacion = metodoValuacion ?? string.Empty;
        }

        // Retorna una línea formateada para guardarse en un archivo TXT (separador: |)
        public string GenerarLineaArchivo()
        {
            return string.Join("|",
                ID.ToString(),
                Nombre.Replace("|", " "), // evitar barras en los datos
                CostoUnitario.ToString(CultureInfo.InvariantCulture),
                Cantidad.ToString(),
                FechaIngreso.ToString("yyyy-MM-dd"),
                MetodoValuacion);
        }

        // Crear Articulo desde línea guardada (o lanzar excepción si formato inválido)
        public static Articulo FromLineaArchivo(string linea)
        {
            var partes = linea.Split('|');
            if (partes.Length < 6) throw new FormatException("Línea de artículo con formato inválido.");

            int id = int.Parse(partes[0]);
            string nombre = partes[1];
            decimal costo = decimal.Parse(partes[2], CultureInfo.InvariantCulture);
            int cantidad = int.Parse(partes[3]);
            DateTime fecha = DateTime.Parse(partes[4]);
            string metodo = partes[5];

            return new Articulo(id, nombre, costo, cantidad, fecha, metodo);
        }

        public override string ToString() =>
            $"{ID} | {Nombre} | Cant: {Cantidad} | Costo: {CostoUnitario.ToString(CultureInfo.InvariantCulture)} | {MetodoValuacion}";
    }
}
