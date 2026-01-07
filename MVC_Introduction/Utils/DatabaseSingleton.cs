using MVC_Introduction.Models.Context;

namespace MVC_Introduction.Utils
{
    public class DatabaseSingleton
    {
        //Singleton pattern
        private DatabaseSingleton()
        {
            
        }

        private static ProjectContext _context;

        public static ProjectContext Context
        {
            get
            {
                //_context içerisinde herhangi bir instance mevcut mu? Eğer instance tanımlanmadıysa bir adet instance tanımlanacak.
                if (_context == null)
                {
                    _context = new ProjectContext();
                }
                return _context;
            }
        }




     

    }
}
