using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית לניהול תקלות
    public class IncidentBL
    {
        private static readonly string[] ValidStatuses =
        {
            "Open", "Investigating", "Resolved"
        };

        // הגדרת ההמרות בין Incident ל-IncidentDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Incident, IncidentDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.ClosedAt, opt => opt.MapFrom(src => src.ResolvedAt))
                // שדות שמגיעים מטבלאות קשורות
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service.ServiceName))
                .ForMember(dest => dest.EngineerName, opt => opt.MapFrom(src =>
                    src.AssignedEngineer.FirstName + " " + src.AssignedEngineer.LastName))
                // שדה מחושב (עם src, dest כדי ש-ReverseMap לא ינסה להפוך את החישוב)
                .ForMember(dest => dest.DaysOpen, opt => opt.MapFrom((src, dest) =>
                    ((src.ResolvedAt ?? DateTime.Now) - src.OpenedAt).Days))
                .ReverseMap()
                .ForMember(dest => dest.ResolvedAt, opt => opt.MapFrom(src => src.ClosedAt))
                // לא יוצרים שירות או מהנדס חדשים מתוך ה-DTO, מספיק המזהה שלהם
                .ForMember(dest => dest.Service, opt => opt.Ignore())
                .ForMember(dest => dest.AssignedEngineer, opt => opt.Ignore())
                .ForPath(dest => dest.Service.ServiceName, opt => opt.Ignore());
        }).CreateMapper();

        private readonly IncidentDAL _incidentDAL;

        // קבלת שכבת הגישה לנתונים
        public IncidentBL(IncidentDAL incidentDAL)
        {
            _incidentDAL = incidentDAL;
        }

        // שליפת כל התקלות
        public async Task<List<IncidentDTO>> GetAll()
        {
            List<Incident> incidents = await _incidentDAL.GetAll();

            return incidents.Select(i => _mapper.Map<IncidentDTO>(i)).ToList();
        }

        // שליפת תקלה לפי מזהה
        public async Task<IncidentDTO?> GetById(int id)
        {
            Incident? incident = await _incidentDAL.GetById(id);

            return incident == null ? null : _mapper.Map<IncidentDTO>(incident);
        }

        // שליפת תקלות לפי סטטוס
        public async Task<List<IncidentDTO>> GetByStatus(string status)
        {
            List<Incident> incidents = await _incidentDAL.GetByStatus(status);

            return incidents.Select(i => _mapper.Map<IncidentDTO>(i)).ToList();
        }

        // שליפת תקלות לפי חומרה
        public async Task<List<IncidentDTO>> GetBySeverity(int severity)
        {
            List<Incident> incidents = await _incidentDAL.GetBySeverity(severity);

            return incidents.Select(i => _mapper.Map<IncidentDTO>(i)).ToList();
        }

        // בדיקת תקינות: מחזירה הודעת שגיאה, או null אם הכול תקין
        public async Task<string?> Validate(IncidentDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return "Incident title is required.";

            if (dto.Severity < 1 || dto.Severity > 3)
                return "Severity must be between 1 and 3.";

            if (!ValidStatuses.Contains(dto.Status))
                return "Invalid status";

            if (!await _incidentDAL.ServiceExists(dto.ServiceId))
                return "Service not found";

            if (!await _incidentDAL.EngineerExists(dto.AssignedEngineerId))
                return "Engineer not found";

            return null;
        }

        // הוספת תקלה חדשה
        public async Task<IncidentDTO> Add(IncidentDTO dto)
        {
            Incident incident = _mapper.Map<Incident>(dto);

            // המזהה והתאריכים נקבעים בשרת ולא לפי מה שהלקוח שלח
            incident.Id = 0;
            incident.OpenedAt = DateTime.Now;
            incident.ResolvedAt = dto.Status == "Resolved" ? incident.OpenedAt : null;

            Incident created = await _incidentDAL.Add(incident);

            // שליפה מחדש כדי לקבל גם את שם השירות והמהנדס
            return (await GetById(created.Id))!;
        }

        // עדכון תקלה קיימת
        public async Task<bool> Update(int id, IncidentDTO dto)
        {
            Incident? existing = await _incidentDAL.GetById(id);

            if (existing == null)
                return false;

            Incident incident = _mapper.Map<Incident>(dto);

            incident.Id = id;
            incident.OpenedAt = existing.OpenedAt;
            incident.ResolvedAt = dto.Status == "Resolved"
                ? existing.ResolvedAt ?? DateTime.Now
                : null;

            return await _incidentDAL.Update(id, incident) != null;
        }

        // מחיקת תקלה
        public async Task<bool> Delete(int id)
        {
            return await _incidentDAL.Delete(id);
        }

        // שלב א': המרה ידנית, לפני המעבר ל-AutoMapper
        //private IncidentDTO Convert(Incident incident)
        //{
        //    return new IncidentDTO()
        //    {
        //        Id = incident.Id,
        //        Title = incident.Title,
        //        Severity = incident.Severity,
        //        Status = incident.Status,
        //        OpenedAt = incident.OpenedAt,
        //        ClosedAt = incident.ResolvedAt,
        //        ServiceId = incident.ServiceId,
        //        AssignedEngineerId = incident.AssignedEngineerId,
        //        ServiceName = incident.Service?.ServiceName,
        //        EngineerName = incident.AssignedEngineer?.FirstName + " " + incident.AssignedEngineer?.LastName,
        //        DaysOpen = ((incident.ResolvedAt ?? DateTime.Now) - incident.OpenedAt).Days
        //    };
        //}

        //private Incident Convert(IncidentDTO dto)
        //{
        //    return new Incident()
        //    {
        //        Id = dto.Id,
        //        Title = dto.Title,
        //        Severity = dto.Severity,
        //        Status = dto.Status,
        //        OpenedAt = dto.OpenedAt,
        //        ResolvedAt = dto.ClosedAt,
        //        ServiceId = dto.ServiceId,
        //        AssignedEngineerId = dto.AssignedEngineerId
        //    };
        //}
    }
}