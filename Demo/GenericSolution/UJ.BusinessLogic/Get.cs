using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UJ.BusinessLogic
{
    public class Get
    {
        UJ.MSDataService.UserAdminEntities entity = new UJ.MSDataService.UserAdminEntities();

        public class userLogAction
        {
            public string Name { get; set; }
            public string Surname { get; set; }
            public DateTime DateCreated { get; set; }
            public DateTime DateUpdated { get; set; }

        }
        public class user
        {
            public string Name { get; set; }
            public string Surname { get; set; }
            public string Username { get; set; }
            public DateTime DateCreated { get; set; }
            public DateTime DateUpdated { get; set; }
            public int ID { get; set; }
            public int Status { get; set; }

        }
        public List<user> UserList(out Validator valid)
        {
            List<user> UserLoginList = null;
            try
            {
                UserLoginList = (from i in entity.UserLogins
                                 select new user()
                                 {
                                     DateCreated = i.DateCreated.Value,
                                     DateUpdated = i.DateUpdate.Value,
                                     ID = i.ID,
                                     Username = i.Username,
                                     Name = i.Name,
                                     Surname = i.Surname,
                                     Status = i.Status.Value
                                 }).ToList();

                valid = new Validator { ID = "1", Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID = "", Status = Constants.Error, Reason = e.ToString() };

            }
            return UserLoginList;
        }

        public user UserByID(int UserID, out Validator valid)
        {
            user UserLogin = null;
            try
            {
                UserLogin = (from i in entity.UserLogins
                             where i.ID == UserID
                             select new user()
                             {
                                 DateCreated = i.DateCreated.Value,
                                 DateUpdated = i.DateUpdate.Value,
                                 ID = i.ID,
                                 Username = i.Username,
                                 Name = i.Name,
                                 Surname = i.Surname,
                                 Status = i.Status.Value
                             }).FirstOrDefault();

                valid = new Validator { ID = UserID.ToString(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID = "", Status = Constants.Error, Reason = e.ToString() };

            }
            return UserLogin;
        }


        public List<userLogAction> UserLogAction(out Validator valid)
        {
            List<userLogAction> userLogList = null;
            try
            {
                userLogList = (from i in entity.UserLogins
                               join b in entity.UserLogs on i.ID equals b.UserLoginID
                               select new userLogAction()
                               {
                                   Name = i.Name,
                                   Surname = i.Surname,
                                   DateCreated = b.DateCreated.Value,
                                   DateUpdated = b.DateUpdate.Value
                               }).ToList();

                valid = new Validator { ID = "1", Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID = "", Status = Constants.Error, Reason = e.ToString() };

            }
            return userLogList;
        }

        public List<userLogAction> UserLogActionByID(int UserID, out Validator valid)
        {
            List<userLogAction> userLogList = null;
            try
            {
                userLogList = (from i in entity.UserLogins
                               join b in entity.UserLogs on i.ID equals b.UserLoginID
                               where i.ID == UserID
                               select new userLogAction()
                               {
                                   Name = i.Name,
                                   Surname = i.Surname,
                                   DateCreated = b.DateCreated.Value,
                                   DateUpdated = b.DateUpdate.Value
                               }).ToList();

                valid = new Validator { ID = "1", Status = Constants.Success };
            }
            catch (Exception e)
            {
                valid = new Validator { ID = "", Status = Constants.Error, Reason = e.ToString() };

            }
            return userLogList;
        }

    }
}
