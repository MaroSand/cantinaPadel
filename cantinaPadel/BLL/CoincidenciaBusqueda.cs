using System;
using System.Linq;

namespace cantinaPadel.BLL
{
    internal static class CoincidenciaBusqueda
    {
        public static bool EmpiezaConAlgunCampo(string texto, params string?[] campos)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return false;

            return campos.Any(campo =>
                campo?.StartsWith(texto, StringComparison.CurrentCultureIgnoreCase) == true);
        }

        public static int Prioridad(string texto, params string?[] campos)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return 3;

            string termino = texto.Trim();
            if (campos.Any(campo => string.Equals(campo?.Trim(), termino, StringComparison.CurrentCultureIgnoreCase)))
                return 0;

            if (EmpiezaConAlgunCampo(termino, campos))
                return 1;

            if (campos.Any(campo => campo?.Contains(termino, StringComparison.CurrentCultureIgnoreCase) == true))
                return 2;

            return 3;
        }
    }
}
