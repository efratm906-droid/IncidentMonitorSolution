using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית של בדיקות התקינות
    public class HealthCheckBL
    {
        // הגדרת ההמרות בין HealthCheck ל-HealthCheckDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<HealthCheck, HealthCheckDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.DurationMs, opt => opt.MapFrom(src => src.ResponseTimeMs))
                // שדה שמגיע מטבלה קשורה
                .ForMember(dest => dest.EndpointName, opt => opt.MapFrom(src =>
                    src.Endpoint.HttpMethod + " " + src.Endpoint.Path))
                // שדה מחושב
                .ForMember(dest => dest.SpeedLevel, opt => opt.MapFrom(src =>
                    src.ResponseTimeMs <= 500 ? "Fast" : src.ResponseTimeMs <= 1500 ? "Medium" : "Slow"))
                .ReverseMap()
                .ForMember(dest => dest.ResponseTimeMs, opt => opt.MapFrom(src => src.DurationMs))
                // לא יוצרים נקודת קצה חדשה מתוך ה-DTO, מספיק המזהה שלה
                .ForMember(dest => dest.Endpoint, opt => opt.Ignore());
        }).CreateMapper();

        private readonly HealthCheckDAL _dal;

        public HealthCheckBL(HealthCheckDAL dal)
        {
            _dal = dal;
        }

        // שליפת הכול
        public async Task<List<HealthCheckDTO>> GetAll()
        {
            List<HealthCheck> items = await _dal.GetAll();

            return items.Select(x => _mapper.Map<HealthCheckDTO>(x)).ToList();
        }

        // שליפה לפי מזהה
        public async Task<HealthCheckDTO?> GetById(int id)
        {
            HealthCheck? item = await _dal.GetById(id);

            return item == null ? null : _mapper.Map<HealthCheckDTO>(item);
        }

        // שליפת בדיקות תקינות לפי נקודת קצה
        public async Task<List<HealthCheckDTO>> GetByEndpoint(int endpointId)
        {
            List<HealthCheck> items = await _dal.GetByEndpoint(endpointId);

            return items.Select(x => _mapper.Map<HealthCheckDTO>(x)).ToList();
        }

        // בדיקה אם נקודת הקצה קיימת
        public async Task<bool> EndpointExists(int endpointId)
        {
            return await _dal.EndpointExists(endpointId);
        }

        // הוספה
        public async Task<HealthCheckDTO> Add(HealthCheckDTO dto)
        {
            HealthCheck item = _mapper.Map<HealthCheck>(dto);

            item.Id = 0; // המזהה נקבע במסד הנתונים

            if (item.CheckedAt == default)
                item.CheckedAt = DateTime.Now;

            HealthCheck created = await _dal.Add(item);

            // שליפה מחדש כדי לקבל גם את השדות הנוספים
            return (await GetById(created.Id))!;
        }

        // עדכון
        public async Task<bool> Update(int id, HealthCheckDTO dto)
        {
            HealthCheck item = _mapper.Map<HealthCheck>(dto);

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