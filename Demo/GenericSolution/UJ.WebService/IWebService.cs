using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace UJ.WebService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IWebService
    {

        #region log

        [OperationContract]
        List<UJ.BusinessLogic.UserLogObject> UserLogList(out  UJ.BusinessLogic.Validator valid);

        [OperationContract]
        UJ.BusinessLogic.UserLogObject UserLogGetSingleByID(UJ.BusinessLogic.UserLogObject userLogObject, out  UJ.BusinessLogic.Validator valid);

        [OperationContract]
        List<UJ.BusinessLogic.UserLogObject> UserLogGetListeByName(UJ.BusinessLogic.UserLogObject userLogObject, out  UJ.BusinessLogic.Validator valid);

        [OperationContract]
        List<UJ.BusinessLogic.UserLogObject> UserLogGetListeByUserLogin(UJ.BusinessLogic.UserLoginObject userLoginObject, out  UJ.BusinessLogic.Validator valid);

        [OperationContract]
        UJ.BusinessLogic.Validator UserLogDeleteByID(UJ.BusinessLogic.UserLogObject userLogObject);

        [OperationContract]
        UJ.BusinessLogic.Validator UserLogDeleteByUserLogin(UJ.BusinessLogic.UserLoginObject userLoginObject);

        [OperationContract]
        UJ.BusinessLogic.Validator UserLogCreate(UJ.BusinessLogic.UserLogObject userLogObject);

       

        #endregion log

        #region Userlogin

        [OperationContract]
        List<UJ.BusinessLogic.UserLoginObject> UserLogininList(out  UJ.BusinessLogic.Validator valid);

        [OperationContract]
        List<UJ.BusinessLogic.UserLoginObject> UserLoginGetSingleByID(UJ.BusinessLogic.UserLoginObject userLoginObject, out UJ.BusinessLogic.Validator valid);

        [OperationContract]
        List<UJ.BusinessLogic.UserLoginObject> UserLoginGetListeByName(UJ.BusinessLogic.UserLoginObject userLoginObject, out UJ.BusinessLogic.Validator valid);

            [OperationContract]
        UJ.BusinessLogic.Validator UserLoginDeleteByID(UJ.BusinessLogic.UserLoginObject userLoginObject);

            [OperationContract]
            UJ.BusinessLogic.Validator UserLoginCreate(UJ.BusinessLogic.UserLoginObject NewUser);

        [OperationContract]
            UJ.BusinessLogic.Validator UserLoginUpdate(UJ.BusinessLogic.UserLoginObject ExistingUser);

        #endregion Userlogin
    }

}
