namespace EBook.Reposatory
{
    public interface ICRUD<T>
    {
        List<T> GetAll();
        void Insert(T item);
        T Update(int id);
        void Delete(int id);
        void Save();
        T GetById(int id);
    }
}
