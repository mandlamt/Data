using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UJ.BusinessLogic
{
    public class Write
    {
        UJ.MSDataService.UserAdminEntities entity = new UJ.MSDataService.UserAdminEntities();
        Validator valid;
        public Validator WriteUser(UJ.MSDataService.UserLogin NewUser)
        {
            try
            {
                UJ.MSDataService.UserLogin user = new MSDataService.UserLogin();

                user.Name = NewUser.Name;
                user.Password = NewUser.Password;
                user.Surname = NewUser.Surname;
                user.Username = NewUser.Username;
                user.Status = NewUser.Status;
                user.DateCreated = DateTime.Now;
                user.DateUpdate = DateTime.Now;

                entity.UserLogins.Add(user);
                entity.SaveChanges();

                valid = new Validator { ID = user.ID.ToString(), Status = Constants.Success };
            }
            catch (Exception e)
            {
                valid = new Validator { ID = "", Status = Constants.Error, Reason = e.ToString() };
            }
            return valid;

        }


        public Validator WriteLog(UJ.MSDataService.UserLog log)
        {

            try
            {

                UJ.MSDataService.UserLog Newlog = new MSDataService.UserLog();
                var results = (from i in entity.UserLogs
                               where i.UserLoginID == log.UserLoginID
                               select i).FirstOrDefault();

                Newlog.UserLoginID = log.UserLoginID;
                Newlog.DateCreated = results == null ? DateTime.Now : results.DateCreated;
                Newlog.DateUpdate = DateTime.Now;

                entity.UserLogs.Add(Newlog);
                entity.SaveChanges();

                valid = new Validator { ID = Newlog.UserLoginID.ToString(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID = "", Status = Constants.Error, Reason = e.ToString() };
            }
            return valid;
        }
    }
}
