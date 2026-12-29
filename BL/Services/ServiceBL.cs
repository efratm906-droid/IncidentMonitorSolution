using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית של השירותים
    public class ServiceBL
    {
        // הגדרת ההמרות בין Service ל-ServiceDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Service, ServiceDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Description))
                // שדה מחושב, מתמלא בהמשך לפי ספירת התקלות
                .ForMember(dest => dest.ActiveIncidentsCount, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Details));
        }).CreateMapper();

        private readonly ServiceDAL _dal;

        public ServiceBL(ServiceDAL dal)
        {
            _dal = dal;
        }

        // שליפת הכול, כולל מספר התקלות הפעילות של כל שירות
        public async Task<List<ServiceDTO>> GetAll()
        {
            List<Service> items = await _dal.GetAll();
            Dictionary<int, int> counts = await _dal.GetActiveIncidentCounts();

            List<ServiceDTO> result = items.Select(x => _mapper.Map<ServiceDTO>(x)).ToList();

            foreach (ServiceDTO dto in result)
                dto.ActiveIncidentsCount = counts.GetValueOrDefault(dto.Id);

            return result;
        }

        // שליפה לפי מזהה
        public async Task<ServiceDTO?> GetById(int id)
        {
            Service? item = await _dal.GetById(id);

            if (item == null)
                return null;

            Dictionary<int, int> counts = await _dal.GetActiveIncidentCounts();

            ServiceDTO dto = _mapper.Map<ServiceDTO>(item);
            dto.ActiveIncidentsCount = counts.GetValueOrDefault(id);

            return dto;
        }

        // בדיקה אם יש תקלות המשויכות לשירות
        public async Task<bool> HasIncidents(int id)
        {
            return await _dal.HasIncidents(id);
        }

        // הוספה
        public async Task<ServiceDTO> Add(ServiceDTO dto)
        {
            Service item = _mapper.Map<Service>(dto);

            item.Id = 0; // המזהה נקבע במסד הנתונים

            Service created = await _dal.Add(item);

            // שליפה מחדש כדי לקבל גם את השדות הנוספים
            return (await GetById(created.Id))!;
        }

        // עדכון
        public async Task<bool> Update(int id, ServiceDTO dto)
        {
            Service item = _mapper.Map<Service>(dto);

            item.Id = id;

            return await _dal.Update(id, item) != null;
        }

        // מחיקה
        public async Task<bool> Delete(int id)
        {
            return await _dal.Delete(id);
        }
    }
}