using cantinaPadel.BLL;

namespace cantinaPadel.Tests;

[TestClass]
public class CoincidenciaBusquedaTests
{
    [TestMethod]
    public void Prioridad_CoincidenciaExactaEsLaMasAlta()
    {
        Assert.AreEqual(0, CoincidenciaBusqueda.Prioridad("coca cola", "Coca Cola", "7790001001"));
    }

    [TestMethod]
    public void Prioridad_PrefijoVaAntesQueCoincidenciaParcial()
    {
        Assert.AreEqual(1, CoincidenciaBusqueda.Prioridad("coca", "Coca Cola"));
        Assert.AreEqual(2, CoincidenciaBusqueda.Prioridad("coca", "Gaseosa Coca Cola"));
    }

    [TestMethod]
    public void Prioridad_SinCoincidenciaQuedaAlFinal()
    {
        Assert.AreEqual(3, CoincidenciaBusqueda.Prioridad("coca", "Pepsi"));
    }
}