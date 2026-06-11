namespace Lab1_G2.Utilitarios
{
    public class Respuesta<T>
    {
        public bool EsCorrecto { get; set; }
        public string Mensaje { get; set; }
        public T? Datos { get; set; }

        public Respuesta()
        {
            EsCorrecto = true;
            Mensaje = string.Empty;
        }

        public Respuesta(T? datos, bool esCorrecto = true, string mensaje = "")
        {
            Datos = datos;
            EsCorrecto = esCorrecto;
            Mensaje = mensaje;
        }
    }
}
