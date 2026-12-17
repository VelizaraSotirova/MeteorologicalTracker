
namespace MeteoTracker.DTOs
{
    public class WeatherMeasurementDto
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal Temperature { get; set; }
        public decimal Humidity { get; set; }

        // Среднодневна температура за датата на измерването
        public decimal? DailyAverageTemperature { get; set; }

        public bool IsLastMeasurementOfDay { get; set; }
    }
}
