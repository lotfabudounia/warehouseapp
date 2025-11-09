using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using RiCHClientServicRef;

namespace PgdPlatformSystems.Services
{




    /// <summary>
    /// Summary description for RICHSMS
    /// </summary>
    public class RICHSMS
    {
        //public RICHSMS()
        //{
        //    //
        //    // TODO: Add constructor logic here
        //    //
        //}

        public async Task<string> SendSMSToList(string sender, string[] numbers, string text)
        {

            //string username = "fsf@fsf.gov.sa"; // User name 
            //string password = "Nm@5040302010"; // User password
            string username = "salman.ns@fsf.gov.sa"; // User name 
            string password = "Sal@140742"; // User password
            using (RiCHClientServiceClient proxy = new RiCHClientServiceClient())
            {
                var response = await proxy.SendSmsToListAsync(
                  new ContextInformation()
                  {
                      Language = CultureLanguage.English
                  },
                      new Credential()
                      {
                          UserName = username,
                          Password = Encoding.UTF8.GetBytes(password),
                          PasswordType = PasswordType.HashedMD5
                      },



                    new SmsListRequestMessage()
                    {
                        Sender = sender,
                        Numbers = numbers,
                        Text = text
                    }
                );

                if (response == null)
                    ThrowApplicationError();
                else if (response.HasError || response.SmsListResponseMessage == null)
                    ThrowApplicationError(response.Code, response.Description);
                return response.SmsListResponseMessage.Sms.Status.ToString();

                //if (response.HasError || response.SmsListResponseMessage == null)
                //{
                //    return false;
                //}
                //else
                //    return true;
            }
        }

        private void ThrowApplicationError()
        {
            throw new NotImplementedException();
        }

        private void ThrowApplicationError(int code, string description)
        {
            throw new NotImplementedException();
        }
        public async Task<string> getblance()
        {

            //string username = "fsf@fsf.gov.sa"; // User name 
            //string password = "Nm@5040302010"; // User password
            string username = "salman.ns@fsf.gov.sa"; // User name 
            string password = "Sal@140742"; // User password
            using (RiCHClientServiceClient proxy = new RiCHClientServiceClient())
            {
                var response = await proxy.GetBalanceAsync(
               new ContextInformation()
               {
                   Language = CultureLanguage.English
               },

                  new Credential()
                  {
                      UserName = username,
                      Password = Encoding.UTF8.GetBytes(password),
                      PasswordType = PasswordType.HashedMD5
                  },

                    new GetBalanceRequestMessage()
                    {
                    }
                );

                if (response == null)
                    ThrowApplicationError();
                else if (response.HasError)
                    ThrowApplicationError(response.Code, response.Description);
                return response.GetBalanceResponseMessage.Balance.Balance.ToString();

                //if (response.HasError || response.SmsListResponseMessage == null)
                //{
                //    return false;
                //}
                //else
                //    return true;
            }
        }
    }

}
