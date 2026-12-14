using cantinaPadel.BLL;
using cantinaPadel.Models;

namespace cantinaPadel.Tests;

[TestClass]
public class LogicaPersonaRolesTests
{
    [TestMethod]
    public void GuardarOtroRol_EmpleadoExistenteSinIdEnFormulario_NoEsDuplicado()
    {
        var empleadoGuardado = new Empleado { IdEmpleado = 17 };
        var empleadoDesdeOtroFormulario = new Empleado { IdEmpleado = 0 };

        LogicaPersonaRoles.ValidarEmpleadoExistente(empleadoGuardado, empleadoDesdeOtroFormulario);
    }

    [TestMethod]
    public void GuardarEmpleadoConIdDeOtraPersona_LanzaErrorDeDniDuplicado()
    {
        var empleadoGuardado = new Empleado { IdEmpleado = 17 };
        var empleadoDeOtraPersona = new Empleado { IdEmpleado = 23 };

        var ex = Assert.ThrowsExactly<ArgumentException>(() =>
            LogicaPersonaRoles.ValidarEmpleadoExistente(empleadoGuardado, empleadoDeOtraPersona));

        Assert.AreEqual("El DNI ingresado ya pertenece a otra persona registrada.", ex.Message);
    }

    [TestMethod]
    public void GuardarPersonaConDniDeOtraPersona_LanzaErrorDeDniDuplicado()
    {
        var persona = new Persona { IdPersona = 0, Dni = "4422191" };
        var existente = new Persona { IdPersona = 8, Dni = "4422191" };

        var ex = Assert.ThrowsExactly<ArgumentException>(() =>
            LogicaPersonaRoles.ValidarDocumentosUnicos(persona, new[] { existente }));

        Assert.AreEqual("El DNI ingresado ya pertenece a otra persona registrada.", ex.Message);
    }

    [TestMethod]
    public void GuardarPersonaConCuitDeOtraPersona_LanzaErrorDeCuitDuplicado()
    {
        var persona = new Persona { IdPersona = 0, Cuit = "20-44221919-3" };
        var existente = new Persona { IdPersona = 8, Cuit = "20-44221919-3" };

        var ex = Assert.ThrowsExactly<ArgumentException>(() =>
            LogicaPersonaRoles.ValidarDocumentosUnicos(persona, new[] { existente }));

        Assert.AreEqual("El CUIT ingresado ya pertenece a otra persona registrada.", ex.Message);
    }

    [TestMethod]
    public void GuardarPersonaConCuitDuplicadoEnOtroFormato_LanzaErrorDeCuitDuplicado()
    {
        var persona = new Persona { IdPersona = 0, Cuit = "20442219193" };
        var existente = new Persona { IdPersona = 8, Cuit = "20-44221919-3" };

        var ex = Assert.ThrowsExactly<ArgumentException>(() =>
            LogicaPersonaRoles.ValidarDocumentosUnicos(persona, new[] { existente }));

        Assert.AreEqual("El CUIT ingresado ya pertenece a otra persona registrada.", ex.Message);
    }

    [TestMethod]
    public void EditarPersona_ConSusMismosDocumentos_NoEsDuplicado()
    {
        var persona = new Persona { IdPersona = 8, Dni = "4422191", Cuit = "20-44221919-3" };
        var existente = new Persona { IdPersona = 8, Dni = "4422191", Cuit = "20-44221919-3" };

        LogicaPersonaRoles.ValidarDocumentosUnicos(persona, new[] { existente });
    }
}
