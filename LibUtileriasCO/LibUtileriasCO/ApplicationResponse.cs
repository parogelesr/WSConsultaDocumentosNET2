using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using LibUtileriasCO.XSD;

namespace LibUtileriasCO
{
    /*!
    *  \brief   ApplicationResponse
    *  \details Representa un documento ApplicactionResponse de la DIAN.
    */
    /// <summary>
    /// Representa un documento ApplicactionResponse de la DIAN.
    /// </summary>
    public class ApplicationResponse
    {
        private ApplicationResponseType _applicationResponse;
        private string _strXmlApplicationResponse;

        /*!
         *  \brief   ApplicationResponseType
         *  \details Representación del ApplicationResponse como una instancia de ApplicationResponseType.
         */
        /// <summary>
        /// Representación del ApplicationResponse como una instancia de ApplicationResponseType.
        /// </summary>
        public ApplicationResponseType ApplicationResponseDocument
        {
            get
            {
                return _applicationResponse;
            }
        }

        /*!
         *  \brief   XmlApplicationResponse
         *  \details XML del ApplicationResponse.
         */
        /// <summary>
        /// XML del ApplicationResponse.
        /// </summary>
        public string XmlApplicationResponse
        {
            get
            {
                return _strXmlApplicationResponse;
            }

            set
            {
                _strXmlApplicationResponse = value;
            }
        }


        /*!
         * \brief GetCUFE
         * Value
         * \datails Inicializa una nueva instancia de ApplicationResponse con el XML del ApplicationResponse especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019         
         */
        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ApplicationResponse"/> con el XML del ApplicationResponse especificado.
        /// </summary>
        /// <param name="strXmlApplicationResponse"></param>
        public ApplicationResponse(string strXmlApplicationResponse)
        {
            _strXmlApplicationResponse = strXmlApplicationResponse;
            DeserializarXmlApplicationResponse(strXmlApplicationResponse);
        }

        /*!
         * \brief DeserializarXmlApplicationResponse
         * \datails Deserializa un XML en el objeto ApplicationResponseType del Documento Electrónico de tipo especificado.
         * \author Ricardo Raymundo Pacab Canul.
         * \version 1.00.0
         * \date 18/07/2019         
         */
        private void DeserializarXmlApplicationResponse(string strXmlApplicationResponse)
        {
            XmlSerializer xmlSerializer = null;

            using (StringReader reader = new StringReader(strXmlApplicationResponse))
            {
                xmlSerializer = new XmlSerializer(typeof(ApplicationResponseType));
                try
                {
                    _applicationResponse = (ApplicationResponseType)xmlSerializer.Deserialize(reader);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }
    }
}
