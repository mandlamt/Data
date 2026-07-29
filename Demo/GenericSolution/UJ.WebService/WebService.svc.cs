using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace UJ.WebService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class WebService : IWebService
    {
        //UJ.BusinessLogic.Validator valid;
        #region log
        public List<UJ.BusinessLogic.UserLogObject> UserLogList(out  UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UserLogList(out valid);
        }

        public UJ.BusinessLogic.UserLogObject UserLogGetSingleByID(UJ.BusinessLogic.UserLogObject userLogObject, out  UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UserLogGetSingleByID(userLogObject, out valid);
        }

        public List<UJ.BusinessLogic.UserLogObject> UserLogGetListeByName(UJ.BusinessLogic.UserLogObject userLogObject, out  UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UserLogGetListeByName(userLogObject, out valid);
        }

        public List<UJ.BusinessLogic.UserLogObject> UserLogGetListeByUserLogin(UJ.BusinessLogic.UserLoginObject userLoginObject, out  UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UserLogGetListeByUserLogin(userLoginObject, out valid);
        }

        public UJ.BusinessLogic.Validator UserLogDeleteByID(UJ.BusinessLogic.UserLogObject userLogObject)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UserLogDeleteByID(userLogObject);
        }

        public UJ.BusinessLogic.Validator UserLogDeleteByUserLogin(UJ.BusinessLogic.UserLoginObject userLoginObject)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UserLogDeleteByUserLogin(userLoginObject);
        }

        public UJ.BusinessLogic.Validator UserLogCreate(UJ.BusinessLogic.UserLogObject userLogObject)
        {
            UJ.BusinessLogic.UserLog userLog = new UJ.BusinessLogic.UserLog();
            return userLog.UseLogCreate(userLogObject);
        }
        #endregion log

        #region  userlogin
        public List<UJ.BusinessLogic.UserLoginObject> UserLogininList(out UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLogin userLogin = new UJ.BusinessLogic.UserLogin();
            return userLogin.UserLogininList(out valid);
        }

        public List<UJ.BusinessLogic.UserLoginObject> UserLoginGetSingleByID(UJ.BusinessLogic.UserLoginObject userLoginObject, out UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLogin userLogin = new UJ.BusinessLogic.UserLogin();
            return userLogin.UserLoginGetSingleByID(userLoginObject, out valid);
        }

        public List<UJ.BusinessLogic.UserLoginObject> UserLoginGetListeByName(UJ.BusinessLogic.UserLoginObject userLoginObject, out UJ.BusinessLogic.Validator valid)
        {
            UJ.BusinessLogic.UserLogin userLogin = new UJ.BusinessLogic.UserLogin();
            return userLogin.UserLoginGetListeByName(userLoginObject, out valid);
        }

        public UJ.BusinessLogic.Validator UserLoginDeleteByID(UJ.BusinessLogic.UserLoginObject userLoginObject)
        {
            UJ.BusinessLogic.UserLogin userLogin = new UJ.BusinessLogic.UserLogin();
            return userLogin.UserLoginDeleteByID(userLoginObject);
        }

        public UJ.BusinessLogic.Validator UserLoginCreate(UJ.BusinessLogic.UserLoginObject userLoginObject)
        {
            UJ.BusinessLogic.UserLogin userLogin = new UJ.BusinessLogic.UserLogin();
            return userLogin.UserLoginCreate(userLoginObject);
        }

        public UJ.BusinessLogic.Validator UserLoginUpdate(UJ.BusinessLogic.UserLoginObject userLoginObject)
        {
            UJ.BusinessLogic.UserLogin userLogin = new UJ.BusinessLogic.UserLogin();
            return userLogin.UserLoginUpdate(userLoginObject);
        }

        #endregion
    }
}
