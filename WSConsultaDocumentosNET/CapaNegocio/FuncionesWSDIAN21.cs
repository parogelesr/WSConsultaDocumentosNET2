using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Configuration;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Text;
using CD_CapaNegocio;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.ServiceModel.Security;
using WSDIAN21;

namespace CD_CapaNegocio
{
    public class FuncionesWSDIAN21
    {
        private readonly IWcfDianService _wcfDianService;


        public FuncionesWSDIAN21(IWcfDianService wcfDianService)
        {
            _wcfDianService = wcfDianService;

        }
        public async Task<WSDIAN21.DianResponse> GetStatus(string AStrUUID)
        {

            try
            {
                var clienteDian = _wcfDianService.GetClienteDian(); 
                var respuestaDIAN = await clienteDian.GetStatusAsync(AStrUUID);
                //clienteDian.Close();
                return respuestaDIAN;
            }
            catch (Exception fe)
            {
                Console.WriteLine(fe);
                return null;
            }

        }
        public async Task<WSDIAN21.EventResponse> GetXmlByUUIDAsync(string AStrUUID)
        {

            try
            {
                var clienteDian = _wcfDianService.GetClienteDian();
                var respuestaDIAN = await clienteDian.GetXmlByDocumentKeyAsync(AStrUUID);
                //clienteDian.Close();
                return respuestaDIAN;
            }
            catch (Exception fe)
            {
                Console.WriteLine(fe);
                return null;
            }

        }

        public async Task<WSDIAN21.DianResponse> GetStatusEventsAsync(string AStrUUID)
        {
            var clienteDian = _wcfDianService.GetClienteDian();

            var respuestaDIAN = await clienteDian.GetStatusEventAsync(AStrUUID);
            //clienteDian.Close();
            return respuestaDIAN;

        }
    }

}