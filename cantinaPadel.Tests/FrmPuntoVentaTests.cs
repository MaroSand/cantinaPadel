using cantinaPadel.UI;

namespace cantinaPadel.Tests;

[TestClass]
public class FrmPuntoVentaTests
{
    [TestMethod]
    public void TieneTextoBusquedaProducto_SinTextoONombreDespuesDelPrefijo_RetornaFalse()
    {
        Assert.IsFalse(FrmPuntoVenta.TieneTextoBusquedaProducto(string.Empty));
        Assert.IsFalse(FrmPuntoVenta.TieneTextoBusquedaProducto("   "));
        Assert.IsFalse(FrmPuntoVenta.TieneTextoBusquedaProducto("2*"));
    }

    [TestMethod]
    public void TieneTextoBusquedaProducto_ConNombreDespuesDelPrefijo_RetornaTrue()
    {
        Assert.IsTrue(FrmPuntoVenta.TieneTextoBusquedaProducto("agua"));
        Assert.IsTrue(FrmPuntoVenta.TieneTextoBusquedaProducto("2*agua"));
    }
}