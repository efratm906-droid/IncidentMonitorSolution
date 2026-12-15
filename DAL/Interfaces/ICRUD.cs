
namespace DAL.Interfaces
{
    // ממשק CRUD גנרי להגדרת פעולות בסיסיות מול מסד הנתונים
    public interface ICRUD<T> where T : class
    {
        // שליפת כל הרשומות
        Task<List<T>> GetAll();

        // שליפת רשומה לפי מזהה
        Task<T?> GetById(int id);

        // הוספת רשומה
        Task<T> Add(T entity);

        // עדכון רשומה
        Task<T?> Update(int id, T entity);

        // מחיקת רשומה
        Task<bool> Delete(int id);
    }
}
