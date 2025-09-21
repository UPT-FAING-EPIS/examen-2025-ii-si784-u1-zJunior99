using System.Collections.Generic;
using System.Threading.Tasks;
using apuestas_deportivas_app.Models;
using apuestas_deportivas_app.Repositories;

namespace apuestas_deportivas_app.Services
{
    public class EventService
    {
        private readonly EventRepository _eventRepository;

        public EventService(EventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<List<Event>> GetAllEvents()
        {
            return await _eventRepository.GetAll();
        }

        public async Task<Event> GetEventDetails(int id)
        {
            return await _eventRepository.GetById(id);
        }
    }
}