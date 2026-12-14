using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cantinaPadel.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        public const string DniConsumidorFinal = "00000000";
        public const string EmailConsumidorFinal = "cf@cantinapadel.com";

        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("id_persona")]
        public int IdPersona { get; set; }

        [Column("email")]
        [Required]
        public string Email { get; set; }

        // Crédito del cliente: plata entregada que todavía no saldó por
        // completo la próxima unidad impaga (o, si no debe nada, saldo a favor).
        // Solo lo modifican los pagos y las ventas de cuenta corriente; la
        // edición de datos del cliente no lo toca.
        [Column("saldo_cuenta_corriente")]
        public decimal SaldoCuentaCorriente { get; set; }

        [ForeignKey("IdPersona")]
        public Persona Persona { get; set; }

        public static bool EsConsumidorFinal(Cliente? cliente)
        {
            if (cliente == null)
                return false;

            return string.Equals(cliente.Persona?.Dni?.Trim(), DniConsumidorFinal, StringComparison.OrdinalIgnoreCase)
                || string.Equals(cliente.Email?.Trim(), EmailConsumidorFinal, StringComparison.OrdinalIgnoreCase);
        }

        public static bool PuedeIdentificarseEnVenta(Cliente? cliente)
        {
            return cliente?.Persona?.Activo == true && !EsConsumidorFinal(cliente);
        }

        // Valida la estructura/formato del propio Cliente (y delega en Persona lo que es de Persona).
        public void Validar()
        {
            if (Persona == null)
                throw new ArgumentException("Los datos de la persona son obligatorios.");

            Persona.ValidarDatosComunes();

            Email = Email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Email))
                throw new ArgumentException("El Email es obligatorio.");

            if (!EsEmailValido(Email))
                throw new ArgumentException("Ingrese un email válido. Por ejemplo: juan@gmail.com");
        }

        public static bool EsEmailValido(string email)
        {
            try
            {
                var direccion = new System.Net.Mail.MailAddress(email);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}