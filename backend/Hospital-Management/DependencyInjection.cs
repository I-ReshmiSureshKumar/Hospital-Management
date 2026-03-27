using HospitalManagement.Context.Database;
using HospitalManagement.Repository;

namespace Hospital_Management
{
    public class DependencyInjection
    {
        /// <summary>
        /// Setup the injections
        /// </summary>
        /// <param name="pServices"></param>
        /// 

        public static void Setup(IServiceCollection pServices)
        {
            pServices.AddTransient<IDatabaseManager, DatabaseManagerImpl>();

        }
    }
}
