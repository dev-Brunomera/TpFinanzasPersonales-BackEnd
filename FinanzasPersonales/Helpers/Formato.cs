using System.Globalization;

namespace FinanzasPersonales.Helpers
{
    // Pequeña clase de ayuda para mostrar los montos como pesos argentinos: $ 1.500,50
    public static class Formato
    {
        private static readonly CultureInfo CulturaArgentina = new CultureInfo("es-AR");

        public static string Pesos(decimal monto)
        {
            return monto.ToString("C2", CulturaArgentina);
        }

        public static string Fecha(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy");
        }
    }
}
