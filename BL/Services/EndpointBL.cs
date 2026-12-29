using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;
using System.Net;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית של נקודות הקצה
    public class EndpointBL
    {
        // הגדרת ההמרות בין Endpoint ל-EndpointDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Endpoint, EndpointDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.Method, opt => opt.MapFrom(src => src.HttpMethod))
                // שדה שמגיע מטבלה קשורה
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.ServiceName))
                // שדה מחושב
                .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.HttpMethod + " " + src.Path))
                .ReverseMap()
                .ForMember(dest => dest.HttpMethod, opt => opt.MapFrom(src => src.Method))
                // לא יוצרים שירות חדש מתוך ה-DTO, מספיק המזהה שלו
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForPath(dest => dest.Service.ServiceName, opt => opt.Ignore());
        }).CreateMapper();

        private readonly EndpointDAL _dal;

        public EndpointBL(EndpointDAL dal)
        {
            _dal = dal;
        }

        // שליפת הכול
        public async Task<List<EndpointDTO>> GetAll()
        {
            List<Endpoint> items = await _dal.GetAll();

            return items.Select(x => _mapper.Map<EndpointDTO>(x)).ToList();
        }

        // שליפה לפי מזהה
        public async Task<EndpointDTO?> GetById(int id)
        {
            Endpoint? item = await _dal.GetById(id);

            return item == null ? null : _mapper.Map<EndpointDTO>(item);
        }

        // שליפת נקודות קצה לפי שירות
        public async Task<List<EndpointDTO>> GetByService(int serviceId)
        {
            List<Endpoint> items = await _dal.GetByService(serviceId);

            return items.Select(x => _mapper.Map<EndpointDTO>(x)).ToList();
        }

        // בדיקה אם השירות קיים
        public async Task<bool> ServiceExists(int serviceId)
        {
            return await _dal.ServiceExists(serviceId);
        }

        // בדיקה אם יש בדיקות תקינות המשויכות לנקודת הקצה
        public async Task<bool> HasHealthChecks(int id)
        {
            return await _dal.HasHealthChecks(id);
        }

        // הוספה
        public async Task<EndpointDTO> Add(EndpointDTO dto)
        {
            Endpoint item = _mapper.Map<Endpoint>(dto);

            item.Id = 0; // המזהה נקבע במסד הנתונים

            Endpoint created = await _dal.Add(item);

            // שליפה מחדש כדי לקבל גם את השדות הנוספים
            return (await GetById(created.Id))!;
        }

        // עדכון
        public async Task<bool> Update(int id, EndpointDTO dto)
        {
            Endpoint item = _mapper.Map<Endpoint>(dto);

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