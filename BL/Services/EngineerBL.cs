using AutoMapper;
using DAL.Repositories;
using DTO;
using Entities;

namespace BL.Services
{
    // שכבת הלוגיקה העסקית לניהול מהנדסים
    public class EngineerBL
    {
        // הגדרת ההמרות בין Engineer ל-EngineerDTO ולהפך
        private static readonly IMapper _mapper = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Engineer, EngineerDTO>()
                // שדה ששמו שונה
                .ForMember(dest => dest.SlackName, opt => opt.MapFrom(src => src.SlackHandle))
                // שדה שמגיע מטבלה קשורה
                .ForMember(dest => dest.PreferredChannelName, opt => opt.MapFrom(src => src.PreferredChannel!.Name))
                // שדה מחושב
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName))
                .ReverseMap()
                .ForMember(dest => dest.SlackHandle, opt => opt.MapFrom(src => src.SlackName))
                // לא יוצרים ערוץ חדש מתוך ה-DTO, מספיק המזהה שלו
                .ForMember(dest => dest.PreferredChannel, opt => opt.Ignore())
                .ForPath(dest => dest.PreferredChannel!.Name, opt => opt.Ignore());
        }).CreateMapper();

        private readonly EngineerDAL _engineerDAL;

        // קבלת שכבת הגישה לנתונים
        public EngineerBL(EngineerDAL engineerDAL)
        {
            _engineerDAL = engineerDAL;
        }

        // שליפת כל המהנדסים
        public async Task<List<EngineerDTO>> GetAll()
        {
            List<Engineer> engineers = await _engineerDAL.GetAll();

            return engineers.Select(e => _mapper.Map<EngineerDTO>(e)).ToList();
        }

        // שליפת מהנדס לפי מזהה
        public async Task<EngineerDTO?> GetById(int id)
        {
            Engineer? engineer = await _engineerDAL.GetById(id);

            return engineer == null ? null : _mapper.Map<EngineerDTO>(engineer);
        }

        // שליפת מהנדסים שנמצאים בכוננות
        public async Task<List<EngineerDTO>> GetOnCall()
        {
            List<Engineer> engineers = await _engineerDAL.GetOnCall();

            return engineers.Select(e => _mapper.Map<EngineerDTO>(e)).ToList();
        }

        // בדיקה שערוץ ההתראות קיים (אפשר גם בלי ערוץ)
        public async Task<bool> IsChannelValid(EngineerDTO dto)
        {
            return dto.PreferredChannelId == null
                || await _engineerDAL.ChannelExists(dto.PreferredChannelId.Value);
        }

        // בדיקה אם המייל כבר שייך למהנדס אחר
        public async Task<bool> IsEmailTaken(string email, int exceptId = 0)
        {
            return await _engineerDAL.EmailExists(email, exceptId);
        }

        // בדיקה אם המהנדס משויך לתקלות או לעדכונים
        public async Task<bool> IsInUse(int id)
        {
            return await _engineerDAL.IsInUse(id);
        }

        // הוספת מהנדס חדש
        public async Task<EngineerDTO> Add(EngineerDTO dto)
        {
            Engineer engineer = _mapper.Map<Engineer>(dto);

            engineer.Id = 0; // המזהה נקבע במסד הנתונים

            Engineer created = await _engineerDAL.Add(engineer);

            // שליפה מחדש כדי לקבל גם את שם הערוץ
            return (await GetById(created.Id))!;
        }

        // עדכון מהנדס קיים
        public async Task<bool> Update(int id, EngineerDTO dto)
        {
            Engineer engineer = _mapper.Map<Engineer>(dto);

            engineer.Id = id;

            return await _engineerDAL.Update(id, engineer) != null;
        }

        // מחיקת מהנדס
        public async Task<bool> Delete(int id)
        {
            return await _engineerDAL.Delete(id);
        }

        // שלב א': המרה ידנית, לפני המעבר ל-AutoMapper
        //private EngineerDTO Convert(Engineer engineer)
        //{
        //    return new EngineerDTO()
        //    {
        //        Id = engineer.Id,
        //        FirstName = engineer.FirstName,
        //        LastName = engineer.LastName,
        //        Email = engineer.Email,
        //        IsOnCall = engineer.IsOnCall,
        //        SlackName = engineer.SlackHandle,
        //        PreferredChannelId = engineer.PreferredChannelId,
        //        PreferredChannelName = engineer.PreferredChannel?.Name,
        //        FullName = engineer.FirstName + " " + engineer.LastName
        //    };
        //}

        //private Engineer Convert(EngineerDTO dto)
        //{
        //    return new Engineer()
        //    {
        //        Id = dto.Id,
        //        FirstName = dto.FirstName,
        //        LastName = dto.LastName,
        //        Email = dto.Email,
        //        IsOnCall = dto.IsOnCall,
        //        SlackHandle = dto.SlackName,
        //        PreferredChannelId = dto.PreferredChannelId
        //    };
        //}
    }
}