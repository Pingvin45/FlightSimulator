using FlightSimulator;

namespace Test
{
    [TestClass]
    public class InstrumentPanelTest
    {
        // Проверка конструктора
        [TestMethod]
        public void TestPanelConstructor()
        {
            Aircraft aircraft = new Aircraft(40, 1500, 70, 5, 10, 90, 20);

            InstrumentPanel panel = new InstrumentPanel(aircraft);

            StringAssert.Contains(panel.ToString(), "Тяга двигателя: 70 %");
        }

        // Проверка метода ToString
        [TestMethod]
        public void TestToString()
        {
            Aircraft aircraft = new Aircraft();
            InstrumentPanel panel = new InstrumentPanel(aircraft);

            string result = panel.ToString();

            StringAssert.Contains(result, "Показания приборной панели:");
            StringAssert.Contains(result, $"Скорость: {129.6:F2} км/ч");
            StringAssert.Contains(result, $"Высота: {1000.0:F2} м");
            StringAssert.Contains(result, "Тяга двигателя: 60 %");
            StringAssert.Contains(result, $"Тангаж: {0.0:F2} град.");
            StringAssert.Contains(result, $"Крен: {0.0:F2} град.");
            StringAssert.Contains(result, $"Курс: {0.0:F2} град.");
            StringAssert.Contains(result, $"Вертикальная скорость: {0.0:F2} м/с");
            StringAssert.Contains(result, "Время полета: 0 с");
            StringAssert.Contains(result, "Состояние: В полете");
        }
    }
}