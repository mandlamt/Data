using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UJ.BusinessLogic
{
    public class Update
    {
        UJ.MSDataService.UserAdminEntities entity = new UJ.MSDataService.UserAdminEntities();
        Validator valid;

        public Validator UpdateUser(UJ.MSDataService.UserLogin ExistingUser)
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
                valid = new Validator { ID = new Guid(), Status = Constants.Error, Reason = e.ToString() };

            }

            return valid;
        }
    }
}
