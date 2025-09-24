using Moq;
using Servicios.Interfaces;

namespace APITest;
[TestClass]
public class FechaHoraControllerTest
{
    private static Mock<IFechaHoraServicio> _fechaHoraMock = new Mock<IFechaHoraServicio>(MockBehavior.Strict);
    
}
