using Main.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Main.Services.IServices
{
    public interface IUsersService
    {
        List<UsersModel> Get();
        public UsersModel GetUserDate(string Id);
        UsersModel SaveUserProfile(UsersModel usersModel);
        public UsersModel UpdateUserProfile(string SettingName, string OptionId, string UserID);
        UsersModel GetUserByUserName(string UserName);
        bool ActiveUser(string UserId);
    }
}
