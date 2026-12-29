using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית של ערוצי ההתראות
    public class NotificationChannelBL
    {
        // הגדרת ההמרות בין NotificationChannel ל-NotificationChannelDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<NotificationChannel, NotificationChannelDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsEnabled))
                // שדה מחושב (עם src, dest כדי ש-ReverseMap לא ינסה להפוך את החישוב)
                .ForMember(dest => dest.EngineersCount, opt => opt.MapFrom((src, dest) => src.Engineers.Count))
                .ReverseMap()
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsActive))
                // רשימת המהנדסים לא מגיעה מה-DTO
                .ForMember(dest => dest.Engineers, opt => opt.Ignore());
        }).CreateMapper();

        private readonly NotificationChannelDAL _dal;

        public NotificationChannelBL(NotificationChannelDAL dal)
        {
            _dal = dal;
        }

        // שליפת הכול
        public async Task<List<NotificationChannelDTO>> GetAll()
        {
            List<NotificationChannel> items = await _dal.GetAll();

            return items.Select(x => _mapper.Map<NotificationChannelDTO>(x)).ToList();
        }

        // שליפה לפי מזהה
        public async Task<NotificationChannelDTO?> GetById(int id)
        {
            NotificationChannel? item = await _dal.GetById(id);

            return item == null ? null : _mapper.Map<NotificationChannelDTO>(item);
        }

        // בדיקה אם השם כבר שייך לערוץ אחר
        public async Task<bool> IsNameTaken(string name, int exceptId = 0)
        {
            return await _dal.NameExists(name, exceptId);
        }

        // הוספה
        public async Task<NotificationChannelDTO> Add(NotificationChannelDTO dto)
        {
            NotificationChannel item = _mapper.Map<NotificationChannel>(dto);

            item.Id = 0; // המזהה נקבע במסד הנתונים

            NotificationChannel created = await _dal.Add(item);

            // שליפה מחדש כדי לקבל גם את השדות הנוספים
            return (await GetById(created.Id))!;
        }

        // עדכון
        public async Task<bool> Update(int id, NotificationChannelDTO dto)
        {
            NotificationChannel item = _mapper.Map<NotificationChannel>(dto);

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