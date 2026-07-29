using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UJ.BusinessLogic
{
    public class UserLoginObject
    {
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public int Status { get; set; }
        public string Surname { get; set; }
        public string Username { get; set; }

    }
    public class UserLogin
    {
        UJ.MSDataService.UserAdminEntities entity = new UJ.MSDataService.UserAdminEntities();
        Validator valid;

        public List<UserLoginObject> UserLogininList(out  Validator valid)
        {
            List<UserLoginObject> UserLogininList = null;
            try
            {
                UserLogininList = (from i in entity.UserLogins
                                   select new UserLoginObject()
                             {
                                 DateCreated = i.DateCreated.Value,
                                 DateUpdated = i.DateUpdated.Value,
                                 ID = i.ID,
                                 Username = i.Username,
                                 Name = i.Name,
                                 Surname = i.Surname,
                                 Status = i.Status.Value
                             }).ToList();

                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return UserLogininList;
        }


        public List<UserLoginObject> UserLoginGetSingleByID(UserLoginObject userLoginObject, out Validator valid)
        {
            List<UserLoginObject> UserLogininList = null;
            try
            {
                UserLogininList = (from i in entity.UserLogins
                                   where i.ID == userLoginObject.ID
                                   select new UserLoginObject()
                                   {
                                       DateCreated = i.DateCreated.Value,
                                       DateUpdated = i.DateUpdated.Value,
                                       ID = i.ID,
                                       Username = i.Username,
                                       Name = i.Name,
                                       Surname = i.Surname,
                                       Status = i.Status.Value
                                   }).ToList();

                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return UserLogininList;
        }


        public List<UserLoginObject> UserLoginGetListeByName(UserLoginObject userLoginObject, out Validator valid)
        {
            List<UserLoginObject> UserLogininList = null;
            try
            {
                UserLogininList = (from i in entity.UserLogins
                                   where i.Name == userLoginObject.Name
                                   select new UserLoginObject()
                                   {
                                       DateCreated = i.DateCreated.Value,
                                       DateUpdated = i.DateUpdated.Value,
                                       ID = i.ID,
                                       Username = i.Username,
                                       Name = i.Name,
                                       Surname = i.Surname,
                                       Status = i.Status.Value
                                   }).ToList();

                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }
            return UserLogininList;
        }


        public Validator UserLoginDeleteByID(UserLoginObject userLoginObject)
        {
            try
            {
                var user = (from i in entity.UserLogins
                            where i.ID == userLoginObject.ID
                            select i).FirstOrDefault();

                if (user != null)
                {
                    user.Name = userLoginObject.Name;
                    user.Password = userLoginObject.Password;
                    user.Surname = userLoginObject.Surname;
                    user.Username = userLoginObject.Username;
                    user.Status = userLoginObject.Status;
                    user.DateCreated = user.DateCreated;
                    user.DateUpdated = user.DateUpdated;
                    user.DateDeleted = DateTime.Now;

                    entity.SaveChanges();
                }

                valid = new Validator { ID = userLoginObject.ID, Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }

            return valid;
        }


        public Validator UserLoginCreate(UserLoginObject NewUser)
        {
            try
            {
                UJ.MSDataService.UserLogin user = new MSDataService.UserLogin();

                user.ID = Guid.NewGuid();
                user.Name = NewUser.Name;
                user.Password = NewUser.Password;
                user.Surname = NewUser.Surname;
                user.Username = NewUser.Username;
                user.Status = NewUser.Status;
                user.DateCreated = DateTime.Now;
                user.DateUpdated = DateTime.Now;

                entity.UserLogins.Add(user);
                entity.SaveChanges();

                valid = new Validator { ID = user.ID, Status = Constants.Success };
            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };
            }
            return valid;
        }


        public Validator UserLoginUpdate(UserLoginObject ExistingUser)
        {
            try
            {
                var user = (from i in entity.UserLogins
                            where i.ID == ExistingUser.ID
                            select i).FirstOrDefault();

                if (user != null)
                {
                    user.Name = ExistingUser.Name;
                    user.Password = ExistingUser.Password;
                    user.Surname = ExistingUser.Surname;
                    user.Username = ExistingUser.Username;
                    user.Status = ExistingUser.Status;
                    user.DateCreated = user.DateCreated;
                    user.DateUpdated = DateTime.Now;

                    entity.SaveChanges();
                }

                valid = new Validator { ID = ExistingUser.ID, Status = Constants.Success };

            }
            catch (Exception e)
            {
                valid = new Validator { ID =Guid.NewGuid(), Status = Constants.Error, Reason = e.ToString() };

            }

            return valid;
        }
    }
}
