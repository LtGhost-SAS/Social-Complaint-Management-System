namespace CCMS.DAL.Interfaces
{
    public interface IRepository<T> where T : class
    {
       
        T GetById(int id, params string[] includes);
        List<T> GetAll(params string[] includes);

        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void Save();
    }
}