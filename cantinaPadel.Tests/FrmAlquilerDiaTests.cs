using cantinaPadel.UI;

namespace cantinaPadel.Tests;

[TestClass]
public class FrmAlquilerDiaTests
{
    [TestMethod]
    public void ObtenerMensajeHorarioOcupado_CuandoLaFranjaEstaOcupada_RetornaAviso()
    {
        string? mensaje = FrmAlquilerDia.ObtenerMensajeHorarioOcupado("Ocupado");

        Assert.AreEqual("Horario ocupado. Seleccione una banda horaria libre", mensaje);
    }

    [TestMethod]
    public void ObtenerMensajeHorarioOcupado_CuandoLaFranjaNoEstaOcupada_NoRetornaAviso()
    {
        Assert.IsNull(FrmAlquilerDia.ObtenerMensajeHorarioOcupado("Libre"));
        Assert.IsNull(FrmAlquilerDia.ObtenerMensajeHorarioOcupado("Iniciado"));
    }
}