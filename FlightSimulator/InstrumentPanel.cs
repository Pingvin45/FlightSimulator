using System;

namespace FlightSimulator
{
    /// <summary>
    /// Представляет приборную панель самолета.
    /// Обеспечивает формирование текстового представления текущих характеристик полета.
    /// </summary>
    public class InstrumentPanel
    {
        // Ссылка на объект самолета
        private readonly IAircraft aircraft;

        /// <summary>
        /// Создает приборную панель для заданного самолета.
        /// </summary>
        /// <param name="aircraft">
        /// Объект самолета, характеристики которого отображаются на приборной панели.
        /// </param>
        /// <exception cref="ArgumentNullException">
        /// Передана пустая ссылка на объект самолета.
        /// </exception>
        public InstrumentPanel(IAircraft aircraft)
        {
            if (aircraft == null)
            {
                throw new ArgumentNullException(nameof(aircraft));
            }

            this.aircraft = aircraft;
        }

        /// <summary>
        /// Формирует текстовое представление показаний приборной панели самолета.
        /// </summary>
        /// <returns>
        /// Строка, содержащая текущие характеристики полета.
        /// </returns>
        public override string ToString()
        {
            return "Показания приборной панели:\n" +
                $"Скорость: {aircraft.Speed * 3.6:F2} км/ч\n" +
                $"Высота: {aircraft.Altitude:F2} м\n" +
                $"Тяга двигателя: {aircraft.Thrust} %\n" +
                $"Тангаж: {aircraft.Pitch:F2} град.\n" +
                $"Крен: {aircraft.Roll:F2} град.\n" +
                $"Курс: {aircraft.Course:F2} град.\n" +
                $"Вертикальная скорость: {aircraft.VerticalSpeed:F2} м/с\n" +
                $"Время полета: {aircraft.Time} с\n" +
                $"Состояние: {(aircraft.IsFlightOver ? "Полет завершен" : "В полете")}";
        }
    }
}