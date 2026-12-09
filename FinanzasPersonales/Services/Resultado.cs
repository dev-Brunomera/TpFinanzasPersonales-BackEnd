namespace FinanzasPersonales.Services
{
    // Clase sencilla para que el Service le avise al Controller si una operación salió bien o mal,
    // y en caso de error, por qué. Así evitamos usar excepciones para reglas de negocio.
    public class Resultado
    {
        public bool Exito { get; private set; }
        public string Mensaje { get; private set; } = string.Empty;

        public static Resultado Ok(string mensaje = "")
        {
            return new Resultado { Exito = true, Mensaje = mensaje };
        }

        public static Resultado Error(string mensaje)
        {
            return new Resultado { Exito = false, Mensaje = mensaje };
        }
    }
}
