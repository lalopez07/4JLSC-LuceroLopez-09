using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;

namespace Validacionsp
{
    public static class validacion
    {
        public static bool EsEnteroValido(string valor)
        {
            int resultado;
        return int.TryParse(valor, out resultado);
    }
        public static bool EsDecimalValoido(string valor){
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
        }

        public static bool EsEnteroValidoDe10Digitos(string valor){
            long resultado;
            return long.TryParse(valor, out resultado) && valor.Length == 10; 
        }

        public static bool EsTextoValido(string valor)
        {
            if(string.IsNullOrWhiteSpace(valor)) //Espacio o vacio en blanco
            {
                return false;
            }
            else{
                return Regex.IsMatch(valor, @"[a-zA-Z\S]+$"); //se pude agregar letra,
            }
        }
    }

}
