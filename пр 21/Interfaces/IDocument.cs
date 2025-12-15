using System.Collections.Generic;

namespace пр_21.Interfaces
{
    public interface IDocument
    {
        void Save(bool Update = false);
        List<пр_21.Classes.DocumentContext> AllDocuments();
        void Delete();
    }
}
