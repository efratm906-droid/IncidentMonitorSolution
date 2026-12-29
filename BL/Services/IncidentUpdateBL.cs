using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית של עדכוני התקלות
    public class IncidentUpdateBL
    {
        // הגדרת ההמרות בין IncidentUpdate ל-IncidentUpdateDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<IncidentUpdate, IncidentUpdateDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Message))
                // שדות שמגיעים מטבלאות קשורות
                .ForMember(dest => dest.IncidentTitle, opt => opt.MapFrom(src => src.Incident.Title))
                .ForMember(dest => dest.EngineerName, opt => opt.MapFrom(src =>
                    src.Engineer.FirstName + " " + src.Engineer.LastName))
                // שדה מחושב (עם src, dest כדי ש-ReverseMap לא ינסה להפוך את החישוב)
                .ForMember(dest => dest.DaysAgo, opt => opt.MapFrom((src, dest) =>
                    (DateTime.Today - src.CreatedAt.Date).Days))
                .ReverseMap()
                .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.Content))
                // לא יוצרים תקלה או מהנדס חדשים מתוך ה-DTO, מספיק המזהה שלהם
                .ForMember(dest => dest.Incident, opt => opt.Ignore())
                .ForMember(dest => dest.Engineer, opt => opt.Ignore())
                .ForPath(dest => dest.Incident.Title, opt => opt.Ignore());
        }).CreateMapper();

        private readonly IncidentUpdateDAL _dal;

        public IncidentUpdateBL(IncidentUpdateDAL dal)
        {
            _dal = dal;
        }

        // שליפת הכול
        public async Task<List<IncidentUpdateDTO>> GetAll()
        {
            List<IncidentUpdate> items = await _dal.GetAll();

            return items.Select(x => _mapper.Map<IncidentUpdateDTO>(x)).ToList();
        }

        // שליפה לפי מזהה
        public async Task<IncidentUpdateDTO?> GetById(int id)
        {
            IncidentUpdate? item = await _dal.GetById(id);

            return item == null ? null : _mapper.Map<IncidentUpdateDTO>(item);
        }

        // שליפת עדכונים לפי תקלה
        public async Task<List<IncidentUpdateDTO>> GetByIncident(int incidentId)
        {
            List<IncidentUpdate> items = await _dal.GetByIncident(incidentId);

            return items.Select(x => _mapper.Map<IncidentUpdateDTO>(x)).ToList();
        }

        // בדיקה אם התקלה קיימת
        public async Task<bool> IncidentExists(int incidentId)
        {
            return await _dal.IncidentExists(incidentId);
        }

        // בדיקת תקינות: מחזירה הודעת שגיאה, או null אם הכול תקין
        public async Task<string?> Validate(IncidentUpdateDTO dto)
        {
            if (!await _dal.IncidentExists(dto.IncidentId))
                return "Incident not found.";

            if (!await _dal.EngineerExists(dto.EngineerId))
                return "Engineer not found.";

            return null;
        }

        // הוספה
        public async Task<IncidentUpdateDTO> Add(IncidentUpdateDTO dto)
        {
            IncidentUpdate item = _mapper.Map<IncidentUpdate>(dto);

            item.Id = 0; // המזהה נקבע במסד הנתונים

            if (item.CreatedAt == default)
                item.CreatedAt = DateTime.Now;

            IncidentUpdate created = await _dal.Add(item);

            // שליפה מחדש כדי לקבל גם את השדות הנוספים
            return (await GetById(created.Id))!;
        }

        // עדכון
        public async Task<bool> Update(int id, IncidentUpdateDTO dto)
        {
            IncidentUpdate item = _mapper.Map<IncidentUpdate>(dto);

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