using GastonCalendarApi.Models;

namespace GastonCalendarApi.Services;

public class StatusService
{
    private readonly GoogleCalendarService _calendarService;
    private readonly ILogger<StatusService> _logger;

    public StatusService(GoogleCalendarService calendarService, ILogger<StatusService> logger)
    {
        _calendarService = calendarService;
        _logger = logger;
    }

    public async Task<StatusResponse> GetCurrentStatusAsync()
    {
        var (events, isAvailable) = await _calendarService.GetTodayEventsAsync();
        
        if (!isAvailable)
        {
            _logger.LogWarning("Calendar is not available. Returning unavailable status.");
            return new StatusResponse
            {
                Status = "calendario_no_disponible",
                Message = "No se puede conectar al calendario de Gaston en este momento.",
                WorkSchedule = "",
                ColorIndicator = "gray",
                CalendarAvailable = false
            };
        }

        var now = DateTime.Now;

        var trabajoEvent = events.FirstOrDefault(e => e.EventType == "Trabajo");
        var estudioEvent = events.FirstOrDefault(e => e.EventType == "Estudio");

        var currentTrabajoEvent = events.FirstOrDefault(e => 
            e.EventType == "Trabajo" && 
            e.Start <= now && 
            e.End >= now);

        var currentEstudioEvent = events.FirstOrDefault(e => 
            e.EventType == "Estudio" && 
            e.Start <= now && 
            e.End >= now);

        if (currentTrabajoEvent != null)
        {
            return new StatusResponse
            {
                Status = "trabajando",
                Message = "Gaston debería estar trabajando ahora mismo.",
                WorkSchedule = $"Horario de trabajo hoy: {currentTrabajoEvent.Start:HH:mm} - {currentTrabajoEvent.End:HH:mm}",
                ColorIndicator = "green",
                CalendarAvailable = true
            };
        }

        if (currentEstudioEvent != null)
        {
            var workScheduleMessage = trabajoEvent != null 
                ? $"Horario de trabajo hoy: {trabajoEvent.Start:HH:mm} - {trabajoEvent.End:HH:mm}"
                : "";

            return new StatusResponse
            {
                Status = "estudiando",
                Message = "Gaston no está trabajando ahora mismo, pero debería estar en la universidad.",
                WorkSchedule = workScheduleMessage,
                ColorIndicator = "yellow",
                CalendarAvailable = true
            };
        }

        if (trabajoEvent != null)
        {
            return new StatusResponse
            {
                Status = "libre",
                Message = "Gaston no está trabajando ahora mismo.",
                WorkSchedule = $"Horario de trabajo hoy: {trabajoEvent.Start:HH:mm} - {trabajoEvent.End:HH:mm}",
                ColorIndicator = "gray",
                CalendarAvailable = true
            };
        }

        return new StatusResponse
        {
            Status = "libre",
            Message = "Gaston no trabaja hoy.",
            WorkSchedule = "",
            ColorIndicator = "gray",
            CalendarAvailable = true
        };
    }
}
