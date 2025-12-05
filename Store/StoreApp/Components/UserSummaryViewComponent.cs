using Microsoft.AspNetCore.Mvc;
using Services.Concrete;

namespace StoreApp.Components
{
    public class UserSummaryViewComponent :ViewComponent
    {

        readonly IServiceManager _serviceManager;

        public UserSummaryViewComponent(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public string Invoke()
        {
            return _serviceManager
                .AuthService
                .Users
                .Count()
                .ToString();
        }
    }
}
