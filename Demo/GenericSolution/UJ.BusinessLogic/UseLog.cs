using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UJ.BusinessLogic
{

    public class UserLogObject
    {
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public Guid ID { get; set; }
        public Guid UserLoginID { get; set; }

    }

    public class UserLog
    {
        UJ.MSDataService.UserAdminEntities entity = new UJ.MSDataService.UserAdminEntities();
        Validator valid;

        #region get Log
        public List<UserLogObject> UserLogList(out Validator valid)
        {

            valid = new Validator();
            List<UserLogObject> userLogList = null;
            try
            {
                userLogList = (from i in entity.UserLogs
                               select new UserLogObject()
                          {
                              ID = i.ID,
                              DateCreated = i.DateCreated.Value,
                              DateUpdated = i.DateUpdated.Value,
                              UserLoginID = i.UserLoginID.Value,

                          }).ToList();

                valid = new Validator { ID = Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID = Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return userLogList;
        }


        public UserLogObject UserLogGetSingleByID(UserLogObject userLogObject, out  UJ.BusinessLogic.Validator valid)
        {
            valid = new Validator();
            UserLogObject userLog = null;
            try
            {
                userLog = (from i in entity.UserLogs
                           where i.ID == userLogObject.ID
                           select new UserLogObject()
                           {
                               ID = i.ID,
                               DateCreated = i.DateCreated.Value,
                               DateUpdated = i.DateUpdated.Value,
                               UserLoginID = i.UserLoginID.Value,

                           }).FirstOrDefault();

                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }

            return userLog;
        }


        public List<UserLogObject> UserLogGetListeByName(UserLogObject userLogObject, out Validator valid)
        {
            valid = new Validator();
            List<UserLogObject> userLogList = null;
            try
            {
                userLogList = (from i in entity.UserLogs
                               where i.ID == userLogObject.ID
                               select new UserLogObject()
                               {
                                   ID = i.ID,
                                   DateCreated = i.DateCreated.Value,
                                   DateUpdated = i.DateUpdated.Value,
                                   UserLoginID = i.UserLoginID.Value,

                               }).ToList();

                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return userLogList;
        }


        public List<UserLogObject> UserLogGetListeByUserLogin(UserLoginObject userLoginObject, out  Validator valid)
        {
            valid = new Validator();
            List<UserLogObject> userLogList = null;
            try
            {
                userLogList = (from i in entity.UserLogs
                               where i.ID == userLoginObject.ID
                               select new UserLogObject()
                               {
                                   ID = i.ID,
                                   DateCreated = i.DateCreated.Value,
                                   DateUpdated = i.DateUpdated.Value,
                                   UserLoginID = i.UserLoginID.Value,

                               }).ToList();

                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return userLogList;
        }

        #endregion get Log

        #region Delete Log
        public Validator UserLogDeleteByID(UserLogObject userLogObject)
        {
            Validator valid;
            try
            {
                var userLog = (from i in entity.UserLogs
                               where i.ID == userLogObject.ID && i.DateDeleted == null
                               select i).FirstOrDefault();

                if (userLog != null)
                {
                    userLog.UserLoginID = userLogObject.UserLoginID;
                    userLog.DateCreated = userLogObject.DateCreated;
                    userLog.DateUpdated = userLogObject.DateUpdated;
                    userLog.DateDeleted = DateTime.Now;

                    entity.SaveChanges();
                }

                valid = new Validator { ID = userLogObject.ID, Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return valid;
        }


        public Validator UserLogDeleteByUserLogin(UserLoginObject userLoginObject)
        {

            try
            {
                var userLogList = (from i in entity.UserLogs
                                   where i.UserLoginID == userLoginObject.ID && i.DateDeleted == null
                                   select i);


                userLogList.ToList().ForEach(o =>
                {

                    var userLog = (from i in entity.UserLogs
                                   where i.UserLoginID == o.UserLoginID && i.DateDeleted == null
                                   select i).FirstOrDefault();

                    if (userLog != null)
                    {
                        userLog.UserLoginID = userLog.UserLoginID;
                        userLog.DateCreated = userLog.DateCreated;
                        userLog.DateUpdated = userLog.DateUpdated;
                        userLog.DateDeleted = DateTime.Now;

                        entity.SaveChanges();
                    }
                });

                valid = new Validator { ID = userLoginObject.ID, Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID = userLoginObject.ID, Status = Constants.Error, Reason = e.ToString() };

            }
            return valid;
        }

        #endregion Delete Log

        #region add Log
        public Validator UseLogCreate(UserLogObject userLogObject)
        {

            try
            {

                UJ.MSDataService.UserLog Newlog = new MSDataService.UserLog();
                var results = (from i in entity.UserLogs
                               where i.UserLoginID == userLogObject.UserLoginID
                               select i).FirstOrDefault();
                Newlog.ID = Guid.NewGuid();
                Newlog.UserLoginID = userLogObject.UserLoginID;
                Newlog.DateCreated = results == null ? DateTime.Now : results.DateCreated;
                Newlog.DateUpdated = DateTime.Now;

                entity.UserLogs.Add(Newlog);
                entity.SaveChanges();

                valid = new Validator { ID = Newlog.ID, Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };
            }
            return valid;
        }
        #endregion add Log
    }
}
